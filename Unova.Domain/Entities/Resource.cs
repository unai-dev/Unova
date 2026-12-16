using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Resource : UnovaEntity
{
    public string Code { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string? Description { get; set; }

    public int LanguageID { get; set; }
    public Language? Language { get; set; }
}
