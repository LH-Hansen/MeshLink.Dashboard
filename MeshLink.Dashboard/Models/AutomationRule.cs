namespace MeshLink.Dashboard.Models;

public class AutomationRule
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public bool Enabled { get; set; }

    public Guid TriggerDeviceId { get; set; }
    public string TriggerCapability { get; set; } = "";

    public string Operator { get; set; } = "eq";
    public string CompareValue { get; set; } = "";

    public Guid ActionDeviceId { get; set; }
    public string ActionCapability { get; set; } = "";
    public string ActionValue { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime? LastTriggeredAt { get; set; }
}