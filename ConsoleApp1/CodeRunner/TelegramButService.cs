using System.Net;
using System.Net.Http;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ConsoleApp1.CodeRunner;

public class TelegramBotService
{
    private readonly TelegramBotClient _botClient;
    private readonly AgentConsole _agent;
    private readonly long _authorizedUserId;
    
    public TelegramBotService(string botToken, long authorizedUserId)
    {
        // NekoRay proxy settings
        var proxy = new WebProxy("http://127.0.0.1:2080")
        {
            BypassProxyOnLocal = false
        };
        
        var handler = new HttpClientHandler
        {
            Proxy = proxy,
            UseProxy = true
        };
        
        var httpClient = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        
        _botClient = new TelegramBotClient(botToken, httpClient);
        _agent = new AgentConsole();
        _authorizedUserId = authorizedUserId;
    }
    
    public async Task StartAsync()
    {
        Console.WriteLine("Telegram bot starting...");
        Console.WriteLine("Using proxy: 127.0.0.1:2080");
        
        try
        {
            var me = await _botClient.GetMe();
            Console.WriteLine($"✅ Connected to Telegram! Bot: @{me.Username}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Connection failed: {ex.Message}");
            Console.WriteLine("Make sure NekoRay is running with an active profile!");
            return;
        }
        
        var offset = 0;
        
        while (true)
        {
            try
            {
                var updates = await _botClient.GetUpdates(
                    offset: offset,
                    timeout: 30
                );
                
                foreach (var update in updates)
                {
                    offset = update.Id + 1;
                    await HandleUpdateAsync(update);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting updates: {ex.Message}");
                await Task.Delay(5000);
            }
        }
    }
    
    private async Task HandleUpdateAsync(Update update)
    {
        // Only handle messages
        if (update.Message is not { } message)
            return;
            
        // Only handle text messages
        if (message.Text is not { } messageText)
            return;
            
        // Check if user is authorized
        if (message.From.Id != _authorizedUserId)
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "⛔ Unauthorized access denied!"
            );
            return;
        }
        
        Console.WriteLine($"Received command from {message.From.Username}: {messageText}");
        
        // Handle commands
        if (messageText.StartsWith("/"))
        {
            await HandleCommandAsync(message.Chat.Id, messageText);
        }
        else
        {
            // Treat as terminal command
            await ExecuteAndSendResult(message.Chat.Id, messageText);
        }
    }
    
    private async Task HandleCommandAsync(long chatId, string command)
    {
        switch (command.ToLower())
        {
            case "/start":
                await SendWelcomeMessage(chatId);
                break;
                
            case "/help":
                await SendHelpMessage(chatId);
                break;
                
            case "/status":
                await SendSystemStatus(chatId);
                break;
                
            case "/id":
                await _botClient.SendMessage(
                    chatId: chatId,
                    text: $"Your Agent UUID: `{_agent.AgentUUID}`",
                    parseMode: ParseMode.Markdown
                );
                break;
                
            default:
                await _botClient.SendMessage(
                    chatId: chatId,
                    text: "Unknown command. Type /help for available commands."
                );
                break;
        }
    }
    
    private async Task ExecuteAndSendResult(long chatId, string command)
    {
        // Send "running" indicator
        var statusMessage = await _botClient.SendMessage(
            chatId: chatId,
            text: $"⚡ Executing: `{command}`",
            parseMode: ParseMode.Markdown
        );
        
        try
        {
            // Execute command
            string result = _agent.ExecuteCommand(command);
            
            // Format result in monospace
            string formattedResult = $"```\n{result}\n```";
            
            // Send result
            await _botClient.SendMessage(
                chatId: chatId,
                text: formattedResult,
                parseMode: ParseMode.Markdown
            );
        }
        catch (Exception ex)
        {
            await _botClient.SendMessage(
                chatId: chatId,
                text: $"❌ Error: {ex.Message}"
            );
        }
        
        // Delete "running" indicator
        try
        {
            await _botClient.DeleteMessage(chatId, statusMessage.MessageId);
        }
        catch
        {
            // Ignore if can't delete
        }
    }
    
    private async Task SendWelcomeMessage(long chatId)
    {
        var welcomeText = $@"
🤖 **Remote Agent Bot**

Welcome! This bot controls your remote agent.

**Agent Info:**
- UUID: `{_agent.AgentUUID}`
- Machine: `{_agent.AgentName}`
- OS: `{_agent.OsName}`

Type /help to see available commands.
        ";
        
        await _botClient.SendMessage(
            chatId: chatId,
            text: welcomeText,
            parseMode: ParseMode.Markdown
        );
    }
    
    private async Task SendHelpMessage(long chatId)
    {
        var helpText = @"
📋 **Available Commands**

**Bot Commands:**
/start - Show welcome message
/help - Show this help
/status - Get system status
/id - Get agent UUID

**Terminal Commands:**
Just type any command to execute it:
- `ls -la` - List files
- `pwd` - Current directory
- `df -h` - Disk space
- `free -h` - Memory usage
- `ps aux` - Running processes

⚠️ **Warning:** Commands execute for real!
        ";
        
        await _botClient.SendMessage(
            chatId: chatId,
            text: helpText,
            parseMode: ParseMode.Markdown
        );
    }
    
    private async Task SendSystemStatus(long chatId)
    {
        var statusText = $@"
📊 **System Status**

🖥 **Machine:** {_agent.AgentName}
🆔 **UUID:** `{_agent.AgentUUID}`
💿 **OS:** {_agent.OsName} {_agent.OsVersion}
📅 **Created:** {_agent.ActivationDate:yyyy-MM-dd HH:mm:ss}

Time: {DateTime.Now:HH:mm:ss}
        ";
        
        await _botClient.SendMessage(
            chatId: chatId,
            text: statusText,
            parseMode: ParseMode.Markdown
        );
    }
}