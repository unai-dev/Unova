using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface ICategoryService : IUnovaContract<CategoryReadDto, CategoryDetailDto, CategoryCreateDto>, IUnovaEditable<CategoryReadDto, CategoryCreateDto>
{
}
