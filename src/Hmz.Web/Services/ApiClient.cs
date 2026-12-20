using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Hmz.Web.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Hmz.Web.Services;

// Único ponto do front que fala com a API.
public class ApiClient(HttpClient http, IJSRuntime js, NavigationManager nav)
{
    private const string TokenKey = "hmz_token";

    public async Task<bool> IsLoggedInAsync() =>
        !string.IsNullOrEmpty(await js.InvokeAsync<string?>("sessionStorage.getItem", TokenKey));

    // Retorna null quando dá certo, ou a mensagem de erro.
    public async Task<string?> LoginAsync(LoginModel model)
    {
        var response = await http.PostAsJsonAsync("api/login", model);
        if (!response.IsSuccessStatusCode) return await ReadErrorAsync(response);

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        await js.InvokeVoidAsync("sessionStorage.setItem", TokenKey, body!.Token);
        return null;
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("sessionStorage.removeItem", TokenKey);
        nav.NavigateTo("");
    }

    public async Task<PagedUsers> GetUsersAsync(int page, int perPage, CancellationToken ct = default)
    {
        var response = await SendAsync(HttpMethod.Get, $"api/users?page={page}&per_page={perPage}", ct: ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PagedUsers>(ct))!;
    }

    public async Task<UserModel?> GetUserAsync(int id)
    {
        var response = await SendAsync(HttpMethod.Get, $"api/users/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return (await response.Content.ReadFromJsonAsync<SingleUser>())!.Data;
    }

    public async Task<string?> SaveUserAsync(UserModel user)
    {
        var response = user.Id == 0
            ? await SendAsync(HttpMethod.Post, "api/users", user)
            : await SendAsync(HttpMethod.Put, $"api/users/{user.Id}", user);
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
    }

    public async Task<string?> DeleteUserAsync(int id)
    {
        var response = await SendAsync(HttpMethod.Delete, $"api/users/{id}");
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, object? body = null, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(method, url);
        var token = await js.InvokeAsync<string?>("sessionStorage.getItem", TokenKey);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) request.Content = JsonContent.Create(body, body.GetType());

        var response = await http.SendAsync(request, ct);
        if (response.StatusCode == HttpStatusCode.Unauthorized) await LogoutAsync();
        return response;
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiError>();
            if (!string.IsNullOrEmpty(body?.Error)) return body.Error;
        }
        catch (System.Text.Json.JsonException) { }
        return $"Erro na requisição ({(int)response.StatusCode}).";
    }
}
