using System.Diagnostics;
using Noggog.Processes;
using Noggog.Processes.DI;

namespace Synthesis.Bethesda.CLI.Services.Common;

public class LinuxSafeProcessFactory : IProcessFactory
{
    public IProcessWrapper Create(
        ProcessStartInfo startInfo,
        CancellationToken cancel = default,
        bool hideWindow = true,
        bool hookOntoOutput = true,
        bool killWithParent = true)
    {
        return ProcessWrapper.Create(
            startInfo, cancel, hideWindow, hookOntoOutput,
            killWithParent && !OperatingSystem.IsLinux());
    }
}
