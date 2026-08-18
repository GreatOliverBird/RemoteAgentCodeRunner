using System.Diagnostics;

namespace ConsoleApp1.CodeRunner;

public class CodeRunner
{
    public string ExecuteCommand(string command)
    {
        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = GetShell(),
                Arguments = GetShellArguments(command),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (!string.IsNullOrEmpty(error))
            {
                return $"ERROR: {error}";
            }

            return string.IsNullOrEmpty(output) ? "(no output)" : output;
        }
        catch (Exception ex)
        {
            return $"Exception: {ex.Message}";
        }
    }

    
    private string GetShell()
    {
        if (OperatingSystem.IsWindows())
            return "cmd.exe";
        else
            return "/bin/bash";
    }
    
    private string GetShellArguments(string command)
    {
        if (OperatingSystem.IsWindows())
            return $"/C {command}";
        else
            return $"-c \"{command.Replace("\"", "\\\"")}\"";
    }
}
