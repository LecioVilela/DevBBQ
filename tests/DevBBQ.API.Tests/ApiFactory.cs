using System.Net.Http.Json;
using System.Text.Json;
using DevBBQ.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DevBBQ.API.Tests;

/// <summary>Runs the real API with an empty database for each test.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _database = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.ConfigureServices(services =>
    {
        services.RemoveAll<IDbContextOptionsConfiguration<DevBBQDbContext>>();
        services.RemoveAll<DbContextOptions<DevBBQDbContext>>();
        services.AddDbContext<DevBBQDbContext>(options => options.UseInMemoryDatabase(_database));
    });
}

internal static class ApiClientExtensions
{
    public static async Task<string> CreateBBQAsync(this HttpClient client, string title = "Churrasco no Quintal")
    {
        using var response = await client.PostAsJsonAsync("/api/BBQ",
            new { titleBBQ = title, description = "Domingo", extraInfo = "Levar gelo", bbqDay = "2027-01-10T12:00:00" });
        response.EnsureSuccessStatusCode();
        return response.Headers.Location.AbsolutePath;
    }

    public static async Task<string> AddParticipantAsync(this HttpClient client, string bbq, string name, decimal contribution)
    {
        using var response = await client.PostAsJsonAsync($"{bbq}/bbqparticipants", new { name, contribution });
        response.EnsureSuccessStatusCode();
        return response.Headers.Location.AbsolutePath;
    }

    public static Task<JsonElement> GetJsonAsync(this HttpClient client, string path) =>
        client.GetFromJsonAsync<JsonElement>(path);
}
