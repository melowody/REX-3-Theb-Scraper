using Discord;
using Discord.Interactions;
using GooberTracker.Core.Types.Event;
using GooberTracker.Core.Types.Ore;
using GooberTracker.Core.Types.Spawner;
using GooberTracker.Core.Types.Track;
using GooberTracker.Core.Types.Variant;

namespace GooberTracker.Discord.Bot.Command;

public class ManualCommand : InteractionModuleBase<SocketInteractionContext>
{

    [SlashCommand("manual", "Manually submit a track")]
    [CommandContextType(InteractionContextType.BotDm, InteractionContextType.Guild,
        InteractionContextType.PrivateChannel)]
    public async Task Manual(
        string username,
        [Summary("variant"), Autocomplete(typeof(VariantManager.VariantAutocompleteHandler))] int variantId,
        [Summary("ore"), Autocomplete(typeof(OreManager.OreAutocompleteHandler))] int oreId,
        [Summary("location"), Autocomplete(typeof(SpawnerManager.SpawnerAutocompleteHandler))] int spawnerId,
        string minedStr,
        string equipStr,
        [Summary("event"), Autocomplete(typeof(EventManager.EventAutocompleteHandler))] int? eventId = null
    )
    {
        await DeferAsync(ephemeral: true);
        
        if (!GooberBot.Owners.Contains(Context.Interaction.User.Id))
        {
            await ModifyOriginalResponseAsync(x => x.Content = "You must be an owner of the bot to do this!");
            return;
        }

        var track = new Track(HardCoded.ManualTrackId, username, variantId, oreId, spawnerId, eventId, minedStr.Replace(",", ""), equipStr, DateTimeOffset.UtcNow.ToString("O"));
        Scraper.Sender.Scraper.TrackStack?.Push(track);

        await ModifyOriginalResponseAsync(x => x.Content = "Tracked!");
    }
    
}