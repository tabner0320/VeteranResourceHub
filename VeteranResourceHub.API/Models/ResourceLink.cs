namespace VeteranResourceHub.API.Models;

public class ResourceLink
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public int VeteranResourceId { get; set; }
}