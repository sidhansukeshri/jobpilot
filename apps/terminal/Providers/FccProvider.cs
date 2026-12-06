using JobPilot.Terminal.Install;

namespace JobPilot.Terminal.Providers;

internal sealed class FccProvider : Provider
{
    public override string Id => "fcc";

    public override string DisplayName => "FCC Claude";

    public override string Executable => "fcc-claude";

    public override string[] BuildArgs(string pluginDir, ILogger logger)
    {
        // FCC manages its own proxy and provider config; no extra args needed.
        // The FCC launcher handles authentication and model routing internally.
        return [];
    }

    /// <summary>
    /// FCC requires DOTNET_EnableWriteXorExecute=0 on Linux to spawn PTY.
    /// This runs before the outgoing session stops, ensuring the env is set
    /// for the new process.
    /// </summary>
    public override void PrepareWorkspace(InstallPaths paths)
    {
        // Ensure the environment variable is set in the current process so
        // the child PTY inherits it. This addresses the Linux PTY issue.
        Environment.SetEnvironmentVariable("DOTNET_EnableWriteXorExecute", "0");
    }
}