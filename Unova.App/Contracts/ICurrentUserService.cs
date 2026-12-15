namespace Unova.App.Contracts;

public interface ICurrentUserService
{
    int UserID { get; }
    bool IsAdmin { get; }
}
