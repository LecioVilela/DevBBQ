using System.Net;
using System.Net.Http.Json;

namespace DevBBQ.API.Tests;

public sealed class BBQTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public BBQTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Create_ReturnsTheAddressOfTheNewBBQ()
    {
        var bbq = await _client.CreateBBQAsync("Aniversário");

        var details = await _client.GetJsonAsync(bbq);

        Assert.Equal("Aniversário", details.GetProperty("titleBBQ").GetString());
        Assert.Equal("Domingo", details.GetProperty("description").GetString());
        Assert.Equal("Levar gelo", details.GetProperty("extraInfo").GetString());
        Assert.Equal(new DateTime(2027, 1, 10, 12, 0, 0), details.GetProperty("bbqDay").GetDateTime());
        Assert.Equal(0, details.GetProperty("totalParticipants").GetInt32());
    }

    [Fact]
    public async Task Details_SumOnlyTheParticipantsOfTheBBQ()
    {
        var bbq = await _client.CreateBBQAsync();
        var other = await _client.CreateBBQAsync();
        await _client.AddParticipantAsync(bbq, "Ana", 50.25m);
        await _client.AddParticipantAsync(bbq, "Bia", 30m);
        await _client.AddParticipantAsync(other, "Caio", 99m);

        var details = await _client.GetJsonAsync(bbq);

        Assert.Equal(2, details.GetProperty("totalParticipants").GetInt32());
        Assert.Equal(80.25m, details.GetProperty("totalContribution").GetDecimal());
        Assert.Equal(["Ana", "Bia"], details.GetProperty("participants").EnumerateArray().Select(p => p.GetProperty("name").GetString()));
    }

    [Theory]
    [InlineData("", 2)]
    [InlineData("?query=QUINTAL", 1)]
    [InlineData("?query=%20quintal%20", 1)]
    [InlineData("?query=praia", 0)]
    public async Task List_FiltersByPartOfTheTitle(string query, int expected)
    {
        await _client.CreateBBQAsync("Churrasco no Quintal");
        await _client.CreateBBQAsync("Aniversário");

        var list = await _client.GetJsonAsync("/api/BBQ" + query);

        Assert.Equal(expected, list.GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheBBQInTheUrl()
    {
        var bbq = await _client.CreateBBQAsync("Antigo");
        var other = await _client.CreateBBQAsync("Outro");

        using var response = await _client.PutAsJsonAsync(bbq,
            new { titleBBQ = "Novo", description = "Sábado", bbqDay = "2027-02-06T13:00:00" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var details = await _client.GetJsonAsync(bbq);
        Assert.Equal("Novo", details.GetProperty("titleBBQ").GetString());
        Assert.Equal("Sábado", details.GetProperty("description").GetString());
        Assert.Equal("Outro", (await _client.GetJsonAsync(other)).GetProperty("titleBBQ").GetString());
    }

    [Fact]
    public async Task Update_WithAnotherIdInTheBody_IsRejected()
    {
        var bbq = await _client.CreateBBQAsync("Antigo");

        using var response = await _client.PutAsJsonAsync(bbq,
            new { id = 9999, titleBBQ = "Novo", description = "d", bbqDay = "2027-02-06T13:00:00" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Antigo", (await _client.GetJsonAsync(bbq)).GetProperty("titleBBQ").GetString());
    }

    [Fact]
    public async Task Delete_RemovesTheBBQAndOnlyItsParticipants()
    {
        var bbq = await _client.CreateBBQAsync();
        var other = await _client.CreateBBQAsync();
        var ana = await _client.AddParticipantAsync(bbq, "Ana", 50m);
        var bia = await _client.AddParticipantAsync(bbq, "Bia", 50m);
        var caio = await _client.AddParticipantAsync(other, "Caio", 30m);

        using var response = await _client.DeleteAsync(bbq);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        foreach (var removed in new[] { bbq, ana, bia })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(removed)).StatusCode);
        }
        Assert.Equal("Caio", (await _client.GetJsonAsync(caio)).GetProperty("name").GetString());
    }

    [Fact]
    public async Task UnknownBBQ_IsNotFound()
    {
        using var get = await _client.GetAsync("/api/BBQ/9999");
        using var put = await _client.PutAsJsonAsync("/api/BBQ/9999",
            new { titleBBQ = "Novo", description = "d", bbqDay = "2027-02-06T13:00:00" });

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }
}
