using Discord;
using Discord.Interactions;
using GooberTracker.Core.Types.Ore;

namespace GooberTracker.Core.Types.Event;

public class EventManager : AbstractDirectusManager<Event>
{
    protected override string TableName => "Event";
    
    private static readonly Lazy<EventManager> InstanceImpl = new(() => new EventManager());
    public static EventManager Instance => InstanceImpl.Value;
    
    public async Task<Event?> Get(int id) => await GetImpl(
        x => x.Id == id,
        new {id}
    );
    
    public async Task<Event?> Get(Ore.Ore ore) => await GetImpl(
        x => x.OreId == ore.Id,
        new {ore = ore.Id}
    );
    
    public class EventAutocompleteHandler : AutocompleteHandler
    {
        public override async Task<AutocompletionResult> GenerateSuggestionsAsync(IInteractionContext context, IAutocompleteInteraction autocompleteInteraction,
            IParameterInfo parameter, IServiceProvider services)
        {
            var ores = await OreManager.Instance.GetAll(autocompleteInteraction.Data.Current.Value.ToString() ?? "", 25);
            var events = new List<(Event, Ore.Ore)>();
            foreach (var ore in ores)
            {
                var @event = await Instance.Get(ore);
                if (@event == null) continue;
                events.Add((@event, ore));
            }
            return AutocompletionResult.FromSuccess(events.Select(entry => Task.FromResult(new AutocompleteResult(entry.Item2.Name, entry.Item1.Id))).Select(t => t.Result).Take(25));
        }
    }
}