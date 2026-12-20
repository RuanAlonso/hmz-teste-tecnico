using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Hmz.Web.Models;

public class LoginModel
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha.")]
    public string Password { get; set; } = "";
}

public class UserModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe o nome.")]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Informe o sobrenome.")]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = "";

    public string? Job { get; set; }
    public string? Avatar { get; set; }
    public string? Password { get; set; }
}

public record LoginResponse(string Token);
public record SingleUser(UserModel Data);
public record PagedUsers(int Total, List<UserModel> Data);
public record ApiError(string? Error);
