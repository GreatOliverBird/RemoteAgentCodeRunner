using System.Text.Json;

namespace ConsoleApp1.CodeRunner;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Microsoft.VisualBasic;


public class AgentConsole
{
    
    public string AgentUUID { get; private set; }
    public string AgentName { get; private set; }
    public DateTime ActivationDate { get; private set; }
    public string OsName { get; private set; }
    public string OsVersion { get; private set; }
    
    private readonly CodeRunner _CodeRunner;
    
    
    public AgentConsole()
    {
        var config = GetOrCreateAgentConfig();
        
        
        AgentUUID = config.AgentUUID;
        AgentName = config.MachineName;
        ActivationDate = config.CreatedDate;
        OsName = Environment.OSVersion.ToString();
        OsVersion = Environment.OSVersion.VersionString;

        _CodeRunner = new CodeRunner();
    }
    public string ExecuteCommand(string command)
    {
        return _CodeRunner.ExecuteCommand(command);
    }

    public static readonly string ConfigDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RemoteAgent");
    public static readonly string ConfigFile = Path.Combine(ConfigDirectory, "config.json");


    public AgentConfig GetOrCreateAgentConfig()
    {
        if (!Directory.Exists(ConfigDirectory))
        {
            Directory.CreateDirectory(ConfigDirectory);
            Console.Write($"Created directory {ConfigDirectory}");
            
        }

        if (File.Exists(ConfigFile))
        {
            try
            {
                var json = File.ReadAllText(ConfigFile);
                var config = JsonSerializer.Deserialize<AgentConfig>(json);
                Console.Write($"Loaded agent config from {ConfigFile}");
                return config;
            }
            catch
            {
                Console.WriteLine("Failed loading agent config");
            }
        }

        var newConfig = new AgentConfig
        {
            AgentUUID = Guid.NewGuid().ToString(),
            CreatedDate = DateTime.Now,
            MachineName = Environment.MachineName,
        };

        try
        {
            var jsonString = JsonSerializer.Serialize(newConfig, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(ConfigFile, jsonString);
            Console.Write($"Created new agent config file {ConfigFile}");
        }
        catch
        {
            Console.WriteLine("Failed to write configuration");
        }

        return newConfig;
    }
    
    
    
    public override string ToString()
    {
        return $@"
═══════════════════════════════════
  AGENT INFORMATION
═══════════════════════════════════
  UUID:     {AgentUUID}
  Name:     {AgentName}
  Created:  {ActivationDate:yyyy-MM-dd HH:mm:ss}
  OS:       {OsName} {OsVersion}

═══════════════════════════════════";
    }
}