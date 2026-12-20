using Hmz.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hmz.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Users.AnyAsync()) return;

        User Create(string first, string last, string email, string job, string password, bool admin = false)
        {
            var user = new User { FirstName = first, LastName = last, Email = email, Job = job, IsAdmin = admin };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

        db.Users.Add(Create("Admin", "HMZ", "admin@hmz.com", "Administrador", "Admin@123", admin: true));

            (string First, string Last, string Email, string Job)[] people =
        [
            ("Ana", "Souza", "ana.souza@exemplo.com.br", "Analista de Sistemas"),
            ("Bruno", "Oliveira", "bruno.oliveira@exemplo.com.br", "Desenvolvedor"),
            ("Camila", "Santos", "camila.santos@exemplo.com.br", "Analista de Qualidade"),
            ("Diego", "Pereira", "diego.pereira@exemplo.com.br", "Analista de Suporte"),
            ("Fernanda", "Lima", "fernanda.lima@exemplo.com.br", "Gerente de Projetos"),
            ("Gabriel", "Costa", "gabriel.costa@exemplo.com.br", "Desenvolvedor"),
            ("Helena", "Rodrigues", "helena.rodrigues@exemplo.com.br", "Analista de Dados"),
            ("Igor", "Almeida", "igor.almeida@exemplo.com.br", "Administrador de Banco de Dados"),
            ("Juliana", "Carvalho", "juliana.carvalho@exemplo.com.br", "Analista de Suporte"),
            ("Lucas", "Ferreira", "lucas.ferreira@exemplo.com.br", "Desenvolvedor"),
            ("Mariana", "Gomes", "mariana.gomes@exemplo.com.br", "Analista de Qualidade"),
            ("Rafael", "Martins", "rafael.martins@exemplo.com.br", "Analista de Sistemas")
        ];

        foreach (var p in people)
            db.Users.Add(Create(p.First, p.Last, p.Email, p.Job, "Senha@123"));

        await db.SaveChangesAsync();
    }
}
