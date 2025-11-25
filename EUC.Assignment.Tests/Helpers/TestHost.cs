using System.Diagnostics;

namespace EUC.Assignment.Tests.Helpers;

internal static class TestHost
{
    public static Process StartDotnetProject(string projectPath, string environmentName, string runCommand, string? urls = null)
    {
        var startInfo = new ProcessStartInfo("dotnet", runCommand)
        {
            WorkingDirectory = projectPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = environmentName;

        if (!string.IsNullOrEmpty(urls))
        {
            startInfo.Environment["ASPNETCORE_URLS"] = urls;
        }

        var process = Process.Start(startInfo)
                      ?? throw new InvalidOperationException($"Failed to start {projectPath}");

        process.OutputDataReceived += (_, e) => Debug.WriteLine(e.Data);
        process.ErrorDataReceived += (_, e) => Debug.WriteLine(e.Data);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }

    public static async Task WaitForReadyAsync(string url, int timeoutMs = 30000)
    {
        using var client = new HttpClient();
        var currentDateTime = DateTime.UtcNow;

        while (true)
        {
            try
            {
                var resp = await client.GetAsync(url);
                if (resp.IsSuccessStatusCode)
                    return;
            }
            catch {}

            if ((DateTime.UtcNow - currentDateTime).TotalMilliseconds > timeoutMs)
                throw new TimeoutException($"App at {url} did not start in time.");

            await Task.Delay(2000);
        }
    }

    public static void StopProcess(Process? process)
    {
        if (process is null || process.HasExited) return;

        try
        {
            process.Kill(entireProcessTree: true);
        }
        catch {}
    }
}
