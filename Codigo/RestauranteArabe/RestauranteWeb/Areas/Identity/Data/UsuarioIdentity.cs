using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace RestauranteWeb.Areas.Identity.Data;

public class UsuarioIdentity : IdentityUser
{
    [Required]
    [StringLength(100, ErrorMessage = "O {0} deve ter no máximo {1} caracteres.")]
    [Display(Name = "Nome")]
    public string Name { get; set; }
}

