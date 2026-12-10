using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models;

public class UsuarioViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "A senha deve ter no mínimo {2} e no máximo {1} caracteres.", MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "A senha deve ter no mínimo 8 caracteres e conter letras, números e símbolos especiais.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string? Senha { get; set; }

    [Required(ErrorMessage = "Selecione o perfil.")]
    [Display(Name = "Perfil")]
    public string Perfil { get; set; } = string.Empty;

    [Display(Name = "Restaurante")]
    public uint? IdRestaurante { get; set; }

    [Display(Name = "Restaurante")]
    public string? NomeRestaurante { get; set; }
}
