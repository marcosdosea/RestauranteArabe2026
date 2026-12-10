using Microsoft.AspNetCore.Identity;

namespace RestauranteWeb.Areas.Identity.Data;

public class IdentityErrorDescriberPtBr : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length) =>
        new()
        {
            Code = nameof(PasswordTooShort),
            Description = $"A senha deve ter pelo menos {length} caracteres."
        };

    public override IdentityError PasswordRequiresDigit() =>
        new()
        {
            Code = nameof(PasswordRequiresDigit),
            Description = "A senha deve conter pelo menos um número."
        };

    public override IdentityError PasswordRequiresLower() =>
        new()
        {
            Code = nameof(PasswordRequiresLower),
            Description = "A senha deve conter pelo menos uma letra."
        };

    public override IdentityError PasswordRequiresUpper() =>
        new()
        {
            Code = nameof(PasswordRequiresUpper),
            Description = "A senha deve conter pelo menos uma letra maiúscula."
        };

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        new()
        {
            Code = nameof(PasswordRequiresNonAlphanumeric),
            Description = "A senha deve conter pelo menos um símbolo especial (ex.: ! @ # $ % & *)."
        };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        new()
        {
            Code = nameof(PasswordRequiresUniqueChars),
            Description = $"A senha deve conter pelo menos {uniqueChars} caracteres diferentes."
        };
}
