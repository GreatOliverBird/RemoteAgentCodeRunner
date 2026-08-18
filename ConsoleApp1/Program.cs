using ConsoleApp1.CodeRunner;

class Program
{
    // Replace with your actual bot token from @BotFather

    // Replace with your actual Telegram user ID from @userinfobot
    private const string BOT_TOKEN = "8763906869:AAErh6X2UQuJ2QOGQx7Qhv5kHV0NRIp-cos";
    private const long YOUR_USER_ID = 7526176719;
    
    public static async Task Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Starting Remote Agent Bot...");
        
        var botService = new TelegramBotService(BOT_TOKEN, YOUR_USER_ID);
        
        await botService.StartAsync();
    }
}