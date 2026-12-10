namespace Unova.App.DTOs.Detail;

public class BookingDetailDto : BookingReadDto
{
    #region Related Properties
    public int CopyID { get; set; }
    public CopyReadDto? Copy { get; set; }
    public int UserID { get; set; }
    public UserReadDto? User { get; set; }
    #endregion
}
