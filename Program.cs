using System.Text.Json;
using System.Text.Json.Nodes;
using Discord;
using GooberTracker.Core;
using GooberTracker.Core.Types.Goober;
using GooberTracker.Core.Types.Player;
using GooberTracker.Core.Types.Tier;
using GooberTracker.Discord.Bot;
using GooberTracker.Discord.Scraper;
using GooberTracker.Discord.Scraper.Sender;

namespace GooberTracker;

public static class Program
{
    private static Task Log(LogMessage msg)
    {
        try
        {
            Console.WriteLine(msg.ToString());
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            return Task.FromException(exception);
        }
    }

    public static async Task Main(string[] _)
    { 
        /*var bot = new GooberBot();
        bot.Log += Log;
        await bot.StartAsync();

        await GooberScraper.Instance.Start();
        
        await Task.Delay(-1);*/
        
        var response = JsonSerializer.Deserialize<DirectusGetResponse<Goober>>(
            """
            {
                "data": [
                    {
                        "id": 1,
                        "discord_id": "190804082032640000",
                        "player_id": 1
                    }
                ]
            }
            """
        );
        
        Console.WriteLine(response?.Data[0].DiscordId);
    }
}