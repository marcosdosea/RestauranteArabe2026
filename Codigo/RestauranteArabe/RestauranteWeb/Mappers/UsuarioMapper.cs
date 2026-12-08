using RestauranteWeb.Areas.Identity.Data;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers;

public static class UsuarioMapper
{
    public static UsuarioViewModel ToViewModel(this UsuarioIdentity usuario, string? perfil, string? nomeRestaurante)
    {
        return new UsuarioViewModel
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email ?? string.Empty,
            Perfil = perfil ?? string.Empty,
            IdRestaurante = usuario.IdRestaurante,
            NomeRestaurante = nomeRestaurante
        };
    }
}
