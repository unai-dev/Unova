using System.ComponentModel.DataAnnotations;
using Unova.Contracts.DTOs.Create;

namespace Unova.Web.Components.Pages.Admin;

//El alta pide email y contraseña; la edicion, no
public class UserForm : UserUpdateDto
{
    public bool IsNew { get; init; }

    [RequiredForNew]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string? Email { get; set; }

    [RequiredForNew]
    public string? Password { get; set; }

    public object ToBody() => IsNew
        ? new UserCreateDto { UserName = UserName, CIF = CIF, LanguageID = LanguageID, Email = Email!, Password = Password! }
        : new UserUpdateDto { UserName = UserName, CIF = CIF, LanguageID = LanguageID };

    private class RequiredForNewAttribute : ValidationAttribute
    {
        public override bool RequiresValidationContext => true;

        protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
            context.ObjectInstance is UserForm { IsNew: true } && string.IsNullOrWhiteSpace(value as string)
                ? new ValidationResult("Campo obligatorio", [context.MemberName!])
                : ValidationResult.Success;
    }
}
