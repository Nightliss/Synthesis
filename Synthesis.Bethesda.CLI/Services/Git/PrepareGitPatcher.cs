using Noggog;
using Noggog.GitRepository;
using Synthesis.Bethesda.Execution.GitRepository;
using Synthesis.Bethesda.Execution.Patchers.Git.Services;
using Synthesis.Bethesda.Execution.Settings;

namespace Synthesis.Bethesda.CLI.Services.Git;

public class PrepareGitPatcher
{
    private readonly UpdateGitRunnerToSettings _updateGitRunnerToSettings;
    private readonly GithubPatcherSettings _settings;
    private readonly IRunnerRepoDirectoryProvider _runnerRepoDirectoryProvider;
    private readonly ICheckIfRepositoryDesirable _checkIfRepositoryDesirable;
    private readonly ICheckOrCloneRepo _checkOrClone;

    public PrepareGitPatcher(
        UpdateGitRunnerToSettings updateGitRunnerToSettings,
        GithubPatcherSettings settings,
        IRunnerRepoDirectoryProvider runnerRepoDirectoryProvider,
        ICheckIfRepositoryDesirable checkIfRepositoryDesirable,
        ICheckOrCloneRepo checkOrClone)
    {
        _updateGitRunnerToSettings = updateGitRunnerToSettings;
        _settings = settings;
        _runnerRepoDirectoryProvider = runnerRepoDirectoryProvider;
        _checkIfRepositoryDesirable = checkIfRepositoryDesirable;
        _checkOrClone = checkOrClone;
    }
    
    public async Task Prepare(CancellationToken cancel)
    {
        var cloneResult = _checkOrClone.Check(
            GetResponse<string>.Succeed(_settings.RemoteRepoPath),
            _runnerRepoDirectoryProvider.Path,
            isDesirable: _checkIfRepositoryDesirable.IsDesirable,
            cancel: cancel);
        if (cloneResult.Failed) throw new Exception(cloneResult.Reason);
        await _updateGitRunnerToSettings.Sync(cancel);
    }
}
