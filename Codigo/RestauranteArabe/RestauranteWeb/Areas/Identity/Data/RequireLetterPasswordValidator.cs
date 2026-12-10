using Microsoft.AspNetCore.Identity;

namespace RestauranteWeb.Areas.Identity.Data;

public class RequireLetterPasswordValidator : IPasswordValidator<UsuarioIdentity>
{
    public Task<IdentityResult> ValidateAsync(UserManager<UsuarioIdentity> manager, UsuarioIdentity user, string? password)
    {
        if (string.IsNullOrEmpty(password) || !password.Any(char.IsLetter))
        {
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordRequiresLetter",
                Description = "A senha deve conter pelo menos uma letra."
            }));
        }

        return Task.FromResult(IdentityResult.Success);
    }
}
