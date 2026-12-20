using Hmz.Api.Data;
using Hmz.Api.Dtos;
using Hmz.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hmz.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(AppDbContext db, IPasswordHasher<User> hasher) : ControllerBase
{
    [HttpGet]
    public async Task<PagedUsers> List(int page = 1, [FromQuery(Name = "per_page")] int perPage = 5)
    {
        perPage = Math.Clamp(perPage, 1, 100);
        page = Math.Clamp(page, 1, 1_000_000);

        var total = await db.Users.CountAsync();
        var users = await db.Users.AsNoTracking()
            .OrderBy(u => u.Id)
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(total / (double)perPage);
        return new PagedUsers(page, perPage, total, totalPages, users.Select(UserDto.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var user = await db.Users.FindAsync(id);
        return user is null ? NotFound() : Ok(new SingleUser(UserDto.From(user)));
    }

    // Rota extra, usada pelo botão NOVO do protótipo.
    [HttpPost]
    public async Task<IActionResult> Create(SaveUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return BadRequest(new { error = "A senha precisa ter pelo menos 6 caracteres." });
        if (await EmailInUse(request.Email, ignoreId: 0))
            return Conflict(new { error = "E-mail já cadastrado." });

        var user = new User();
        Apply(user, request);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = user.Id }, new SingleUser(UserDto.From(user)));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveUserRequest request)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(request.Password) && request.Password.Length < 6)
            return BadRequest(new { error = "A senha precisa ter pelo menos 6 caracteres." });
        if (await EmailInUse(request.Email, ignoreId: id))
            return Conflict(new { error = "E-mail já cadastrado." });

        Apply(user, request);
        await db.SaveChangesAsync();
        return Ok(new SingleUser(UserDto.From(user)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (User.FindFirst("sub")?.Value == id.ToString())
            return BadRequest(new { error = "Você não pode excluir o próprio usuário." });

        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> EmailInUse(string email, int ignoreId)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return db.Users.AnyAsync(u => u.Email == normalized && u.Id != ignoreId);
    }

    private void Apply(User user, SaveUserRequest request)
    {
        user.Email = request.Email.Trim().ToLowerInvariant();
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Job = request.Job?.Trim();
        user.Avatar = request.Avatar?.Trim();
        if (!string.IsNullOrWhiteSpace(request.Password))
            user.PasswordHash = hasher.HashPassword(user, request.Password);
    }
}
