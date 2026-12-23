using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages;

public partial class Profile
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private UserDetailDto? me;
    private ProfileUpdateDto form = new();
    private Dictionary<int, string> languages = [];

    protected override async Task Load()
    {
        var user = Api.Get<UserDetailDto>("api/users/me");
        var list = Api.List<LanguageReadDto>("api/languages");
        await Task.WhenAll(user, list);

        me = user.Result;
        languages = list.Result.ToDictionary(x => x.ID, x => x.Name);
        form = new() { UserName = me.UserName, LanguageID = me.LanguageID };
    }

    private async Task Save()
    {
        //El nombre se guarda en la cookie de sesion, asi que hay que renovarla
        if (await Run(() => Api.Put("api/users/me", form), "Perfil guardado"))
            Navigation.NavigateTo("/account/refresh?returnUrl=/perfil", forceLoad: true);
    }
}
