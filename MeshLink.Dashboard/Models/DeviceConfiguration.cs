namespace MeshLink.Dashboard.Models;

public class DeviceConfiguration
{
    public string Name { get; set; } = "";

    public int ReportInterval { get; set; }

    public int Revision { get; set; }

    public int? AppliedRevision { get; set; }

    public bool Synchronized { get; set; }
}