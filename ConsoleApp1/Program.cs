using System;
using ConsoleApp1.CodeRunner;

class Program
{
    public static void Main(string[] args)
    {
        
        Console.Clear();
        
        Console.WriteLine("Agent's starting...");
        
        AgentConsole Agent = new AgentConsole();


        Console.WriteLine(Agent.ToString());
        
        Console.ReadKey();
    }
}