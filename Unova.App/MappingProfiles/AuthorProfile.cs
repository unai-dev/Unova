using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class AuthorProfile : UnovaProfile<Author, AuthorReadDto, AuthorDetailDto, AuthorCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Author, T> map) => map
        .ForMember(x => x.BooksCount, opt => opt.MapFrom(x => x.Books.Count));
}
