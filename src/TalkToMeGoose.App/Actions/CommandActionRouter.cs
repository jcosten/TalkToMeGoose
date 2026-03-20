using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TalkToMeGoose.App.Config;

namespace TalkToMeGoose.App.Actions;

public sealed class CommandActionRouter : ICommandActionRouter
{
    private readonly ActionMapOptions options;
    private readonly ILogger<CommandActionRouter> logger;

    public CommandActionRouter(IOptions<ActionMapOptions> options, ILogger<CommandActionRouter> logger)
    {
        this.options = options.Value;
        this.logger = logger;
    }

    public async Task ExecuteAsync(string recognizedText, CancellationToken cancellationToken)
    {
        var normalized = recognizedText.Trim().TrimEnd('.').ToLowerInvariant();

        if (!options.Map.TryGetValue(normalized, out var action))
        {
            logger.LogWarning("No action mapped for voice command: {Command}", normalized);
            return;
        }

        if (action.StartsWith("open-url:", StringComparison.OrdinalIgnoreCase))
        {
            var url = action["open-url:".Length..].Trim();
            await OpenUrlAsync(url, cancellationToken);
            return;
        }

        if (action.StartsWith("shell:", StringComparison.OrdinalIgnoreCase))
        {
            var command = action["shell:".Length..].Trim();
            await RunShellCommandAsync(command, cancellationToken);
            return;
        }

        logger.LogWarning("Unsupported action format: {Action}", action);
    }

    private Task OpenUrlAsync(string url, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            logger.LogWarning("Invalid URL in action map: {Url}", url);
            return Task.CompletedTask;
        }

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            }
        };

        process.Start();
        logger.LogInformation("Opened URL: {Url}", url);
        return Task.CompletedTask;
    }

    private async Task RunShellCommandAsync(string command, CancellationToken cancellationToken)
    {
        var startInfo = OperatingSystem.IsWindows()
            ? new ProcessStartInfo("cmd.exe", $"/C {command}")
            : new ProcessStartInfo("/bin/bash", $"-lc \"{command.Replace("\"", "\\\"")}\"");

        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.UseShellExecute = false;

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        var output = await outputTask;
        var error = await errorTask;

        if (!string.IsNullOrWhiteSpace(output))
        {
            logger.LogInformation("Command output: {Output}", output.Trim());
        }

        if (!string.IsNullOrWhiteSpace(error))
        {
            logger.LogWarning("Command error output: {Error}", error.Trim());
        }

        logger.LogInformation("Shell command finished with code {ExitCode}", process.ExitCode);
    }
}
