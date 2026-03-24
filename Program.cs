using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Kaytetaan appsettingsin yhteysmerkkijonoa, mutta sallitaan turvallinen oletus paikalliseen kehitykseen.
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=lemmikit.db";

// Varmistetaan taulujen olemassaolo sovelluksen kaynnistyksessa.
AlustaTietokanta();

// Ohjataan juuriosoite Swagger-kayttoliittymaan.
app.MapGet("/", () => Results.Redirect("/swagger"));

// 1) Lisää omistaja ja palauta luodun resurssin sijainti + sisältö.
app.MapPost("/omistajat", (OmistajaInput syote) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();

    // Suoritetaan lisäys ja haetaan uusi ID samalla yhteydellä
    komento.CommandText = @"
        INSERT INTO Omistaja (Nimi, Puhelin) VALUES ($n, $p);
        SELECT last_insert_rowid();";

    komento.Parameters.AddWithValue("$n", syote.Nimi);
    komento.Parameters.AddWithValue("$p", syote.Puhelin);

    var tulos = komento.ExecuteScalar();
    if (tulos is null)
    {
        return Results.Problem("Omistajan lisays epaonnistui.");
    }

    long uusiId = (long)tulos;

    return Results.Created($"/omistajat/{uusiId}", new Omistaja(uusiId, syote.Nimi, syote.Puhelin));
});

// 2) Lisää lemmikki ja palauta luodun resurssin sijainti + sisältö.
app.MapPost("/lemmikit", (LemmikkiInput syote) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();

    komento.CommandText = @"
        INSERT INTO Lemmikki (Nimi, Laji, OmistajaId) VALUES ($n, $l, $oid);
        SELECT last_insert_rowid();";

    komento.Parameters.AddWithValue("$n", syote.Nimi);
    komento.Parameters.AddWithValue("$l", syote.Laji);
    komento.Parameters.AddWithValue("$oid", syote.OmistajaId);

    var tulos = komento.ExecuteScalar();
    if (tulos is null)
    {
        return Results.Problem("Lemmikin lisays epaonnistui.");
    }

    long uusiId = (long)tulos;

    return Results.Created($"/lemmikit/{uusiId}", new Lemmikki(uusiId, syote.Nimi, syote.Laji, syote.OmistajaId));
});

// 3) Hae omistajan puhelinnumero lemmikin nimella.
// Nimi normalisoidaan (trim + lower), jotta haku kestaa kirjainkoko- ja valilyontierot.
app.MapGet("/etsi-puhelin/{lemmikinNimi}", (string lemmikinNimi) =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = "SELECT O.Puhelin FROM Omistaja O JOIN Lemmikki L ON O.Id = L.OmistajaId WHERE LOWER(TRIM(L.Nimi)) = LOWER(TRIM($nimi))";
    komento.Parameters.AddWithValue("$nimi", lemmikinNimi);

    var tulos = komento.ExecuteScalar();
    return tulos is not null ? Results.Ok(new { Puhelin = tulos.ToString() }) : Results.NotFound("Ei loytynyt");
});

// 4) Tyhjenna testidata ja nollaa AUTO INCREMENT -laskurit testiajoja varten.
app.MapDelete("/testidata", () =>
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    komento.CommandText = @"
        DELETE FROM Lemmikki;
        DELETE FROM Omistaja;
        DELETE FROM sqlite_sequence WHERE name IN ('Lemmikki', 'Omistaja');";

    komento.ExecuteNonQuery();

    return Results.Ok(new { Viesti = "Testidata tyhjennetty." });
});

void AlustaTietokanta()
{
    using var yhteys = new SqliteConnection(connectionString);
    yhteys.Open();
    var komento = yhteys.CreateCommand();
    // Taulut luodaan vain, jos niita ei viela ole.
    komento.CommandText = @"
        CREATE TABLE IF NOT EXISTS Omistaja (Id INTEGER PRIMARY KEY AUTOINCREMENT, Nimi TEXT, Puhelin TEXT);
        CREATE TABLE IF NOT EXISTS Lemmikki (Id INTEGER PRIMARY KEY AUTOINCREMENT, Nimi TEXT, Laji TEXT, OmistajaId INTEGER);";
    komento.ExecuteNonQuery();
}

app.Run();

// --- TIETOMALLIT ---

// Syote-mallit (mita kayttaja lahettaa)
record OmistajaInput(string Nimi, string Puhelin);
record LemmikkiInput(string Nimi, string Laji, int OmistajaId);

// Palautus-mallit (mita API vastaa, sisaltaa ID:n)
record Omistaja(long Id, string Nimi, string Puhelin);
record Lemmikki(long Id, string Nimi, string Laji, int OmistajaId);

public partial class Program { }

