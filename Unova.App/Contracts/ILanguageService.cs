using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface ILanguageService : IUnovaContract<LanguageReadDto, LanguageDetailDto, LanguageCreateDto>, IUnovaEditable<LanguageReadDto, LanguageCreateDto>
{
}
