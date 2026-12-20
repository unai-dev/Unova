using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class BookingProfile : UnovaProfile<Booking, BookingReadDto, BookingDetailDto, BookingCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Booking, T> map) => map
        .ForMember(x => x.CopyCode, opt => opt.MapFrom(x => x.Copy!.Code))
        .ForMember(x => x.BookID, opt => opt.MapFrom(x => x.Copy!.BookID))
        .ForMember(x => x.BookTitle, opt => opt.MapFrom(x => x.Copy!.Book!.Title))
        .ForMember(x => x.UserName, opt => opt.MapFrom(x => x.User!.UserName));
}
