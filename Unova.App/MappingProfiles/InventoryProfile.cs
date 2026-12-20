using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class InventoryProfile : UnovaProfile<Inventory, InventoryReadDto, InventoryDetailDto, InventoryCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Inventory, T> map) => map
        .ForMember(x => x.BookTitle, opt => opt.MapFrom(x => x.Book!.Title))
        .ForMember(x => x.UserName, opt => opt.MapFrom(x => x.User!.UserName));
}
