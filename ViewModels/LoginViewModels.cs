using System.ComponentModel.DataAnnotations;

namespace ProjetoBibliotecMVC.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage ="Informe o E-mail")]
    [EmailAddress(ErrorMessage ="Informe um E-mail válido")]
    public string? Email { get; set; }

    [Required(ErrorMessage ="Informe a senha")]
    public string? Senha {get; set; }
}