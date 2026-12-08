using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RestauranteWeb.Areas.Identity.Data;

public class UsuarioIdentity : IdentityUser
{
    [Required]
    [StringLength(100, ErrorMessage = "O {0} deve ter no máximo {1} caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; }

    public uint? IdRestaurante { get; set; }
}

