using System.Net;
using System.Net.Http.Json;

namespace DevBBQ.API.Tests;

public sealed class BBQParticipantsTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public BBQParticipantsTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Create_ReturnsTheAddressOfTheNewParticipant()
    {
        var bbq = await _client.CreateBBQAsync();

        var ana = await _client.GetJsonAsync(await _client.AddParticipantAsync(bbq, "Ana", 50.25m));

        Assert.Equal("Ana", ana.GetProperty("name").GetString());
        Assert.Equal(50.25m, ana.GetProperty("contribution").GetDecimal());
        Assert.EndsWith($"/{ana.GetProperty("bbqId").GetInt32()}", bbq);
    }

    [Fact]
    public async Task Create_InAnUnknownBBQ_IsNotFound()
    {
        using var response = await _client.PostAsJsonAsync("/api/BBQ/9999/bbqparticipants", new { name = "Ana", contribution = 50 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ParticipantOfAnotherBBQ_IsNotFoundAndIsKept()
    {
        var bbq = await _client.CreateBBQAsync();
        var other = await _client.CreateBBQAsync();
        var ana = await _client.AddParticipantAsync(bbq, "Ana", 50m);
        var throughOther = $"{other}/bbqparticipants/{ana.Split('/')[^1]}";

        using var get = await _client.GetAsync(throughOther);
        using var delete = await _client.DeleteAsync(throughOther);

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("Ana", (await _client.GetJsonAsync(ana)).GetProperty("name").GetString());
    }

    [Fact]
    public async Task Delete_RemovesTheParticipantFromTheTotal()
    {
        var bbq = await _client.CreateBBQAsync();
        var ana = await _client.AddParticipantAsync(bbq, "Ana", 50m);
        await _client.AddParticipantAsync(bbq, "Bia", 30m);

        using var first = await _client.DeleteAsync(ana);
        using var second = await _client.DeleteAsync(ana);

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(30m, (await _client.GetJsonAsync(bbq)).GetProperty("totalContribution").GetDecimal());
    }
}
