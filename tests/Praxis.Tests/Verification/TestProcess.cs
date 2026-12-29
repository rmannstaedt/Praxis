using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Praxis.Tests;

// The launcher waits for admission to the job before it starts the command.
// The job stays owned even if the command exits before one of its descendants.
internal sealed class TestProcess(Process host,SafeFileHandle job,EventWaitHandle startGate) : IDisposable
{
    internal const string LaunchArgument = "--test-child-process";
    private const int BasicAccountingInformation = 1;
    private const int BasicProcessIdList = 3;
    private const int ExtendedLimitInformation = 9;
    private const uint KillOnJobClose = 0x2000;
    private const uint SynchronizeAndQueryProcess = 0x101000;
    private const int MoreData = 234;
    private const int InvalidProcessId = 87;
    private static readonly TimeSpan ShutdownDeadline = TimeSpan.FromSeconds(10);
    internal Process Host => host;

    internal static TestProcess Start(ProcessStartInfo command)
    {
        if (command.UseShellExecute || command.Arguments.Length != 0)
            throw new ArgumentException("Use a direct trial command with an argument list.",nameof(command));
        string gateName = $@"Local\PraxisTrial-{Guid.NewGuid():N}";
        var gate = new EventWaitHandle(false,EventResetMode.AutoReset,gateName);
        var job = CreateJobObjectW(IntPtr.Zero,null);
        Process? launcher = null;
        try
        {
            if (job.IsInvalid) ThrowNativeError("Create trial job");
            var limits = new ExtendedLimits { Basic = new BasicLimits { Flags = KillOnJobClose } };
            if (!SetInformationJobObject(job,ExtendedLimitInformation,ref limits,Marshal.SizeOf<ExtendedLimits>()))
                ThrowNativeError("Configure trial job");
            string relay = (command.RedirectStandardInput ? "i" : "") + (command.RedirectStandardOutput ? "o" : "") +
                (command.RedirectStandardError ? "e" : "");
            var info = new ProcessStartInfo("dotnet")
            {
                UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = command.WorkingDirectory,
                RedirectStandardInput = command.RedirectStandardInput, RedirectStandardOutput = command.RedirectStandardOutput,
                RedirectStandardError = command.RedirectStandardError,
                ArgumentList = { typeof(TestProcess).Assembly.Location,LaunchArgument,gateName,relay,command.FileName }
            };
            foreach (var argument in command.ArgumentList) info.ArgumentList.Add(argument);
            info.Environment.Clear();
            foreach (var (name,value) in command.Environment) info.Environment[name] = value;
            launcher = Process.Start(info) ?? throw new IOException("Could not start the trial launcher.");
            if (!AssignProcessToJobObject(job,launcher.SafeHandle)) ThrowNativeError("Admit trial launcher to job");
            gate.Set();
            return new(launcher,job,gate);
        }
        catch
        {
            // Until the gate opens, the launcher cannot have started the command.
            gate.Dispose();
            job.Dispose();
            if (launcher != null)
            {
                using (launcher)
                {
                    if (!launcher.HasExited)
                    {
                        try { launcher.Kill(); }
                        catch (InvalidOperationException) when (launcher.HasExited) { }
                    }
                    if (!launcher.WaitForExit(ShutdownDeadline)) throw new TimeoutException("The trial launcher did not exit.");
                }
            }
            throw;
        }
    }

    internal static async Task<int> LaunchAsync(string gateName,string relay,string file,string[] arguments)
    {
        using (var gate = EventWaitHandle.OpenExisting(gateName))
            if (!gate.WaitOne(TimeSpan.FromSeconds(15))) throw new TimeoutException("The trial launcher was not admitted to its job.");

        var info = new ProcessStartInfo(file)
        {
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardInput = relay.Contains('i'), RedirectStandardOutput = relay.Contains('o'),
            RedirectStandardError = relay.Contains('e')
        };
        foreach (var argument in arguments) info.ArgumentList.Add(argument);
        using var child = Process.Start(info) ?? throw new IOException($"Could not start {file}.");
        if (info.RedirectStandardInput) _ = ForwardInputAsync(child.StandardInput);
        var output = info.RedirectStandardOutput ? child.StandardOutput.BaseStream.CopyToAsync(Console.OpenStandardOutput()) : Task.CompletedTask;
        var error = info.RedirectStandardError ? child.StandardError.BaseStream.CopyToAsync(Console.OpenStandardError()) : Task.CompletedTask;
        await Task.WhenAll(output,error,child.WaitForExitAsync());
        return child.ExitCode;
    }

    private static async Task ForwardInputAsync(StreamWriter input)
    {
        try
        {
            using (input) await Console.OpenStandardInput().CopyToAsync(input.BaseStream);
        }
        // The command can close its input or exit while the launcher is still reading.
        catch (Exception error) when (error is IOException or ObjectDisposedException) { }
    }

    internal void WaitForExit(TimeSpan timeout,string operation)
    {
        var elapsed = Stopwatch.StartNew();
        if (!host.WaitForExit(timeout) || !WaitForEmptyJob(timeout - elapsed.Elapsed)) throw StopAfterTimeout(operation);
    }

    internal (string Output,string Error) Capture(TimeSpan timeout,string operation)
    {
        using var deadline = new CancellationTokenSource(timeout);
        var elapsed = Stopwatch.StartNew();
        var output = host.StandardOutput.ReadToEndAsync(deadline.Token);
        var error = host.StandardError.ReadToEndAsync(deadline.Token);
        try { Task.WhenAll(output,error,host.WaitForExitAsync(deadline.Token)).WaitAsync(deadline.Token).GetAwaiter().GetResult(); }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested) { throw StopAfterTimeout(operation); }
        if (!WaitForEmptyJob(timeout - elapsed.Elapsed)) throw StopAfterTimeout(operation);
        return (output.GetAwaiter().GetResult(),error.GetAwaiter().GetResult());
    }

    private TimeoutException StopAfterTimeout(string operation)
    {
        Terminate(operation);
        return new TimeoutException($"{operation} exceeded its deadline. The trial process tree has exited.");
    }

    private void Terminate(string operation)
    {
        if (ActiveProcesses == 0) return;
        List<SafeProcessHandle> members = [];
        Exception? observationFailure = null;
        try
        {
            // Hold exit witnesses across termination. Job accounting and the launcher's exit
            // alone cannot tell the caller when a known descendant has released its handles.
            try
            {
                foreach (var id in ActiveProcessIds())
                {
                    var member = OpenProcess(SynchronizeAndQueryProcess,false,id);
                    if (member.IsInvalid)
                    {
                        int error = Marshal.GetLastWin32Error();
                        member.Dispose();
                        if (error != InvalidProcessId) throw new Win32Exception(error,$"Open trial process {id}");
                        continue;
                    }
                    if (!IsProcessInJob(member,job,out bool belongs))
                    {
                        int error = Marshal.GetLastWin32Error();
                        member.Dispose();
                        throw new Win32Exception(error,$"Check trial job membership of process {id}");
                    }
                    if (belongs) members.Add(member);
                    else member.Dispose();
                }
            }
            catch (Exception error) when (error is IOException or Win32Exception) { observationFailure = error; }
            if (!TerminateJobObject(job,1) && ActiveProcesses != 0) ThrowNativeError(operation);
            var elapsed = Stopwatch.StartNew();
            foreach (var member in members)
                if (WaitForSingleObject(member,(uint)Math.Max(0,(ShutdownDeadline - elapsed.Elapsed).TotalMilliseconds)) != 0)
                    throw UnconfirmedExit(operation);
            if (!WaitForEmptyJob(ShutdownDeadline - elapsed.Elapsed)) throw UnconfirmedExit(operation);
            if (observationFailure != null)
                throw new IOException($"{operation} could not check every process before termination. The fixture needs inspection.",observationFailure);
        }
        finally { foreach (var member in members) member.Dispose(); }
    }

    private uint[] ActiveProcessIds()
    {
        // The native list has two 32-bit counts followed by pointer-sized process IDs.
        int capacity = Math.Max(1,checked((int)ActiveProcesses));
        while (true)
        {
            int size = checked(8 + capacity * IntPtr.Size);
            var buffer = Marshal.AllocHGlobal(size);
            try
            {
                if (QueryProcessIdList(job,BasicProcessIdList,buffer,size,out _))
                {
                    int count = Marshal.ReadInt32(buffer,4);
                    if (count < 0 || count > capacity) throw new IOException("Invalid trial job process count.");
                    var ids = new uint[count];
                    for (int i=0;i<count;i++) ids[i] = checked((uint)Marshal.ReadIntPtr(buffer,8 + i * IntPtr.Size).ToInt64());
                    return ids;
                }
                if (Marshal.GetLastWin32Error() != MoreData) ThrowNativeError("Read trial job process IDs");
                capacity = checked(capacity * 2);
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }
    }

    private static TimeoutException UnconfirmedExit(string operation) =>
        new($"{operation} could not confirm exit of the trial process tree. The fixture needs inspection.");

    private bool WaitForEmptyJob(TimeSpan timeout) =>
        SpinWait.SpinUntil(() => ActiveProcesses == 0,timeout > TimeSpan.Zero ? timeout : TimeSpan.Zero);

    private uint ActiveProcesses
    {
        get
        {
            if (!QueryInformationJobObject(job,BasicAccountingInformation,out var accounting,Marshal.SizeOf<BasicAccounting>(),out _))
                ThrowNativeError("Inspect trial job");
            return accounting.ActiveProcesses;
        }
    }

    public void Dispose()
    {
        try { Terminate("Dispose trial job"); }
        finally
        {
            job.Dispose();
            startGate.Dispose();
            host.Dispose();
        }
    }

    private static void ThrowNativeError(string operation) => throw new Win32Exception(Marshal.GetLastWin32Error(),operation);

    // Mirrors Windows job accounting so cleanup can detect remaining processes.
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct BasicAccounting(long UserTime,long KernelTime,long PeriodUserTime,long PeriodKernelTime,
        uint PageFaults,uint TotalProcesses,uint ActiveProcesses,uint TerminatedProcesses);

    // Preserves the native job-limit layout for process cleanup on close.
    [StructLayout(LayoutKind.Sequential)]
    private struct BasicLimits
    {
        public long ProcessUserTime,JobUserTime;
        public uint Flags;
        public nuint MinimumWorkingSet,MaximumWorkingSet;
        public uint ActiveProcessLimit;
        public nuint Affinity;
        public uint PriorityClass,SchedulingClass;
    }

    // Carries the complete Windows limit structure needed to configure trial process lifetime.
    [StructLayout(LayoutKind.Sequential)]
    private struct ExtendedLimits
    {
        public BasicLimits Basic;
        public ulong ReadOperations,WriteOperations,OtherOperations,ReadBytes,WriteBytes,OtherBytes;
        public nuint ProcessMemory,JobMemory,PeakProcessMemory,PeakJobMemory;
    }

    [DllImport("kernel32.dll",CharSet = CharSet.Unicode,ExactSpelling = true,SetLastError = true)]
    private static extern SafeFileHandle CreateJobObjectW(IntPtr attributes,string? name);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern bool SetInformationJobObject(SafeFileHandle target,int infoClass,ref ExtendedLimits limits,int length);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern bool AssignProcessToJobObject(SafeFileHandle target,SafeProcessHandle process);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern bool QueryInformationJobObject(SafeFileHandle target,int infoClass,out BasicAccounting accounting,int length,out uint returned);
    [DllImport("kernel32.dll",EntryPoint = "QueryInformationJobObject",SetLastError = true)]
    private static extern bool QueryProcessIdList(SafeFileHandle target,int infoClass,IntPtr buffer,int length,out uint returned);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern bool TerminateJobObject(SafeFileHandle target,uint exitCode);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern SafeProcessHandle OpenProcess(uint access,bool inherit,uint processId);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern bool IsProcessInJob(SafeProcessHandle process,SafeFileHandle job,out bool result);
    [DllImport("kernel32.dll",SetLastError = true)]
    private static extern uint WaitForSingleObject(SafeProcessHandle process,uint milliseconds);
}
