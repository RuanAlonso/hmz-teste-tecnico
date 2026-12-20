using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Hmz.Api.Models;

namespace Hmz.Api.Dtos;

public record LoginRequest([Required] string Email, [Required] string Password);

// Formato de saída igual ao da Fake API (snake_case). A senha nunca sai.
public record UserDto(
    int Id,
    string Email,
    [property: JsonPropertyName("first_name")] string FirstName,
    [property: JsonPropertyName("last_name")] string LastName,
    string? Job,
    string? Avatar)
{
    public static UserDto From(User u) => new(u.Id, u.Email, u.FirstName, u.LastName, u.Job, u.Avatar);
}

public class SaveUserRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(80)]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = "";

    [Required, StringLength(80)]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = "";

    [StringLength(80)]
    public string? Job { get; set; }

    [StringLength(300)]
    public string? Avatar { get; set; }

    // Obrigatória só na criação. Na edição, vazia mantém a atual.
    public string? Password { get; set; }
}

public record PagedUsers(
    int Page,
    [property: JsonPropertyName("per_page")] int PerPage,
    int Total,
    [property: JsonPropertyName("total_pages")] int TotalPages,
    IReadOnlyList<UserDto> Data);

public record SingleUser(UserDto Data);
