using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Language : UnovaEntity
{
    public string Iso639Code { get; set; } = null!;
    public string Name { get; set; } = null!;

    public List<User> Users { get; set; } = new List<User>();
    public List<Resource> Resources { get; set; } = new List<Resource>();
}
