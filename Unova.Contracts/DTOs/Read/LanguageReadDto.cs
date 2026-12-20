using Unova.Contracts.DTOs.Common;

namespace Unova.Contracts.DTOs.Read;

public class LanguageReadDto : UnovaDTO
{
    public required string Iso639Code { get; set; }
    public required string Name { get; set; }
}
