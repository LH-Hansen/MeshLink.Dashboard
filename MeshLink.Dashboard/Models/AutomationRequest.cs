using System.Text.Json;

namespace MeshLink.Dashboard.Models;

public class AutomationRequest
{
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;

    public Guid TriggerDeviceId { get; set; }
    public string TriggerCapability { get; set; } = "";

    public string Operator { get; set; } = "eq";
    public JsonElement CompareValue { get; set; }

    public Guid ActionDeviceId { get; set; }
    public string ActionCapability { get; set; } = "";
    public JsonElement ActionValue { get; set; }
}