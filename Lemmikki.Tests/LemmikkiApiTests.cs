using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Lemmikki.Tests;

public sealed class LemmikkiApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public LemmikkiApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task OmistajaJaLemmikki_HappyPath_PalauttaaPuhelimen()
    {
        var omistajaResponse = await _client.PostAsJsonAsync("/omistajat", new
        {
            nimi = "Testaaja",
            puhelin = "0401234567"
        });

        Assert.Equal(HttpStatusCode.Created, omistajaResponse.StatusCode);
        var omistaja = await omistajaResponse.Content.ReadFromJsonAsync<OmistajaDto>();
        Assert.NotNull(omistaja);
        Assert.True(omistaja.Id > 0);

        var lemmikkiResponse = await _client.PostAsJsonAsync("/lemmikit", new
        {
            nimi = "Musti",
            laji = "Koira",
            omistajaId = omistaja.Id
        });

        Assert.Equal(HttpStatusCode.Created, lemmikkiResponse.StatusCode);

        var puhelinResponse = await _client.GetAsync("/etsi-puhelin/Musti");
        Assert.Equal(HttpStatusCode.OK, puhelinResponse.StatusCode);

        var puhelin = await puhelinResponse.Content.ReadFromJsonAsync<PuhelinDto>();
        Assert.NotNull(puhelin);
        Assert.Equal("0401234567", puhelin.Puhelin);
    }

    [Fact]
    public async Task EtsiPuhelin_KunLemmikkiaEiOle_PalauttaaNotFound()
    {
        var response = await _client.GetAsync("/etsi-puhelin/Tuntematon");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Ei loytynyt", body);
    }

    private sealed record OmistajaDto(long Id, string Nimi, string Puhelin);

    private sealed record PuhelinDto(string Puhelin);
}
