namespace Unova.App.Contracts.Common;

public interface IUnovaEditable<TRead, TUpdate>
    where TRead : class
    where TUpdate : class
{
    Task<TRead> Update(int ID, TUpdate dto);
}
