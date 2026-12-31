using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class LoginForm
{
    [Required, StringLength(256), EmailAddress, Display(Name = "Adresse e-mail")]
    public string Email { get; set; } = "";

    [Required, StringLength(128), DataType(DataType.Password), Display(Name = "Mot de passe")]
    public string Password { get; set; } = "";
}

public class RegisterForm : LoginForm
{
    [Required, StringLength(80), Display(Name = "Prénom")]
    public string FirstName { get; set; } = "";

    [Required, StringLength(80), Display(Name = "Nom")]
    public string LastName { get; set; } = "";

    [Required, StringLength(128), Compare(nameof(Password)),DataType(DataType.Password), Display(Name = "Confirmation")]
    public string ConfirmPassword { get; set; } = "";
}
