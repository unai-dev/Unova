using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Author : UnovaEntity
{
    // propiedad que se utilizara como identificador extra
    public string Code { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public List<Book> Books { get; set; } = new List<Book>();
}
