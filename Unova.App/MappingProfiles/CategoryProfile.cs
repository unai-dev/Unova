using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class CategoryProfile : UnovaProfile<Category, CategoryReadDto, CategoryDetailDto, CategoryCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Category, T> map) => map
        .ForMember(x => x.BooksCount, opt => opt.MapFrom(x => x.Books.Count));
}
