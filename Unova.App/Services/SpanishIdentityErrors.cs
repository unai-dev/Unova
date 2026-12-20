using Microsoft.AspNetCore.Identity;

namespace Unova.App.Services;

//Los mensajes de Identity llegan al usuario final, asi que los traducimos
public class SpanishIdentityErrors : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), $"el nombre de usuario {userName} ya está en uso");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), $"el nombre de usuario {userName} solo puede contener letras sin acentos, números y los símbolos - . _ @ +");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"la contraseña debe tener al menos {length} caracteres");

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "la contraseña debe incluir un número");

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "la contraseña debe incluir una minúscula");

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "la contraseña debe incluir una mayúscula");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "la contraseña debe incluir un símbolo");
}
