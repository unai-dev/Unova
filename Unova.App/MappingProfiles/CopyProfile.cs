using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class CopyProfile : UnovaProfile<Copy, CopyReadDto, CopyDetailDto, CopyCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Copy, T> map) => map
        .ForMember(x => x.BookTitle, opt => opt.MapFrom(x => x.Book!.Title))
        .ForMember(x => x.LocationCode, opt => opt.MapFrom(x => x.Location!.Code))
        .ForMember(x => x.LocationName, opt => opt.MapFrom(x => x.Location!.Aisle + "-" + x.Location.Column + "-" + x.Location.Shelf))
        .ForMember(x => x.IsReserved, opt => opt.MapFrom(x => x.Bookings.Any(b => b.Status == EBookingStatus.Active)));
}
