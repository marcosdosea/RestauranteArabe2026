using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using RestauranteWeb.Areas.Identity.Data;

namespace RestauranteWeb.Helpers;

/// <summary>
/// Informa o perfil e o restaurante do usuário logado.
/// </summary>
public class UsuarioAtual
{
    public bool IsAdmin { get; }
    public uint? IdRestaurante { get; }

    public UsuarioAtual(IHttpContextAccessor httpContextAccessor, UserManager<UsuarioIdentity> userManager)
    {
        var usuario = httpContextAccessor.HttpContext?.User;
        IsAdmin = usuario?.IsInRole("admin") ?? false;

        var id = usuario?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!IsAdmin && id is not null)
        {
            IdRestaurante = userManager.Users
                .Where(u => u.Id == id)
                .Select(u => u.IdRestaurante)
                .FirstOrDefault();
        }
    }

    /// <summary>
    /// Admin acessa qualquer restaurante; user só o seu.
    /// </summary>
    public bool PodeAcessar(uint idRestaurante) => IsAdmin || IdRestaurante == idRestaurante;
}
