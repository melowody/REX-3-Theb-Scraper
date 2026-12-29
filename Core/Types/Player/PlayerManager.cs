using System.Text.Json;
using System.Text.Json.Nodes;

namespace GooberTracker.Core.Types.Player;

public class PlayerManager : AbstractDirectusManager<Player>
{
    protected override string TableName => "Player";
    
    private static readonly Lazy<PlayerManager> InstanceImpl = new(() => new PlayerManager());
    public static PlayerManager Instance => InstanceImpl.Value;
    
    public async Task<Player?> Get(int id) => await GetImpl(
        x => x.Id == id,
        new {id}
    );
    
    public async Task<Player?> Get(long robloxId) => await GetImpl(
        x => x.RobloxId == robloxId,
        new {roblox_id = new { _ieq = robloxId.ToString() } }
    );
    
    public async Task<List<Player>> ListAll() => await GetAllImpl(
        x => true,
        x => JsonNode.Parse(x)!,
        null,
        new { limit = -1 }
    );

    public async Task<Player?> Add(long robloxId) => await UpsertImpl(
        Get,
        robloxId,
        new { roblox_id = new { _ieq = robloxId.ToString() } },
        new { roblox_id = new { _ieq = robloxId.ToString() } }
    );

    public async Task Remove(int id) => await DeleteImpl(id);
}