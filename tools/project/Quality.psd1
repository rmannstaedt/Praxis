@{
    PowerShellComplexity = 25
    CloneTokens = 50
    # Each project admits these direct dependencies and the exact resolved closure.
    Projects = @{
        'Praxis.Engine' = @{
            Direct = @('YamlDotNet/18.1.2')
            References = @()
            Assemblies = @()
            Transitive = @()
        }
        'Praxis.Installer' = @{
            Direct = @()
            References = @('Praxis.Engine')
            Assemblies = @('Praxis.Engine')
            Transitive = @('YamlDotNet/18.1.2')
        }
        'Praxis.Tests' = @{
            Direct = @('Microsoft.NET.Test.Sdk/17.14.1','xunit/2.9.3','xunit.runner.visualstudio/3.1.5')
            References = @('Praxis.Installer')
            Assemblies = @('Praxis.Manager','Praxis.Engine')
            Transitive = @(
                'YamlDotNet/18.1.2','Microsoft.CodeCoverage/17.14.1',
                'Microsoft.TestPlatform.ObjectModel/17.14.1','Microsoft.TestPlatform.TestHost/17.14.1',
                'Newtonsoft.Json/13.0.3','xunit.abstractions/2.0.3','xunit.analyzers/1.18.0',
                'xunit.assert/2.9.3','xunit.core/2.9.3','xunit.extensibility.core/2.9.3',
                'xunit.extensibility.execution/2.9.3'
            )
        }
    }
}
