using System.Text.Json;

namespace MeshLink.Dashboard.Models;

public class DeviceState
{
    public Guid Uid { get; set; }
    public string Name { get; set; } = "";
    public bool? Online { get; set; }
    public DateTime? LastSeen { get; set; }

    public Dictionary<string, JsonElement> State { get; set; } = [];
}