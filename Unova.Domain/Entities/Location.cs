using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Location : UnovaEntity
{
    // propiedad que se utilizara como identificador extra
    public string Code { get; set; } = null!;
    public string Aisle { get; set; } = null!;
    public string Shelf { get; set; } = null!;
    public string Column { get; set; } = null!;
    public int Limit { get; set; } = 5;

    public List<Copy> Copies { get; set; } = new List<Copy>();
}