using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface IAuthorService : IUnovaContract<AuthorReadDto, AuthorDetailDto, AuthorCreateDto>, IUnovaEditable<AuthorReadDto, AuthorCreateDto>
{
}
