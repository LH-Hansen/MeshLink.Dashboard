namespace MeshLink.Dashboard.Models;

public class Device
{
    public Guid Id { get; set; }
    public string HardwareId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Model { get; set; } = "";
    public string Type { get; set; } = "";
    public string FirmwareVersion { get; set; } = "";

    public bool? IsOnline { get; set; }
    public DateTime? LastSeen { get; set; }

    public int ReportInterval { get; set; }

    public List<Capability> Capabilities { get; set; } = [];
}