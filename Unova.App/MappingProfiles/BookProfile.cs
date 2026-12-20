using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class BookProfile : UnovaProfile<Book, BookReadDto, BookDetailDto, BookCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Book, T> map) => map
        .ForMember(x => x.AuthorName, opt => opt.MapFrom(x => x.Author!.FirstName + " " + x.Author.LastName))
        .ForMember(x => x.CategoryName, opt => opt.MapFrom(x => x.Category!.Name))
        .ForMember(x => x.TotalCopies, opt => opt.MapFrom(x => x.Copies.Count))
        .ForMember(x => x.AvailableCopies, opt => opt.MapFrom(x => x.Copies.Count(c => c.IsActive && !c.Bookings.Any(b => b.Status == EBookingStatus.Active))));
}
