namespace Unova.App.MappingProfiles.Common;

public abstract class UnovaProfile<TBase, TRead, TDetail, TCreate> : Profile
    where TBase : class
    where TRead : class
    where TDetail : TRead
    where TCreate : class
{
    protected UnovaProfile()
    {
        ConfigureRead(CreateMap<TBase, TRead>());
        ConfigureRead(CreateMap<TBase, TDetail>());
        CreateMap<TCreate, TBase>();
    }

    //Campos calculados comunes al Read y al Detail. Se traducen a SQL con ProjectTo
    protected virtual void ConfigureRead<T>(IMappingExpression<TBase, T> map) where T : TRead { }
}
