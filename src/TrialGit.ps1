# A path argument to Git does not override inherited index, object or work tree locations.
function Assert-IsolatedTrialGit {
    foreach ($name in 'GIT_DIR','GIT_WORK_TREE','GIT_COMMON_DIR','GIT_INDEX_FILE','GIT_OBJECT_DIRECTORY',
            'GIT_ALTERNATE_OBJECT_DIRECTORIES','GIT_NAMESPACE','GIT_QUARANTINE_PATH') {
        if ($null -ne [Environment]::GetEnvironmentVariable($name)) {
            throw "Cannot isolate trial Git with $name set"
        }
    }
}
