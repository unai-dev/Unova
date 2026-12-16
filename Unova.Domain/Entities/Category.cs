using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Category : UnovaEntity
{
    public string Name { get; set; } = null!;

    public List<Book> Books { get; set; } = new List<Book>();
}
