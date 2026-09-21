namespace VeteranResourceHub.API.Models;

public class VeteranResource
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;

    public List<ResourceLink> Links { get; set; } = new();
}