# Lemmikki

API-harjoitus, jossa hallitaan omistajia ja lemmikkeja (SQLite + ASP.NET Core Minimal API).


## Opiskelijalle: kayttoonotto

### 1) Kloonaa projekti

```bash
git clone https://github.com/afrilander/Lemmikki.git
cd Lemmikki
```

### 2) Palauta riippuvuudet

```bash
dotnet restore
```

### 3) Kaynnista sovellus

```bash
dotnet run --urls http://localhost:5055
```

Swagger UI:

```text
http://localhost:5055/swagger/index.html
```

### 4) Aja testit

```bash
dotnet test
```

## API-endpointit

- `POST /omistajat`
- `POST /lemmikit`
- `GET /etsi-puhelin/{lemmikinNimi}`
- `DELETE /testidata`

## Esimerkkidata Swaggeriin

Omistaja (`POST /omistajat`):

```json
{
	"nimi": "Matti",
	"puhelin": "0401234567"
}
```

Lemmikki (`POST /lemmikit`):

```json
{
	"nimi": "Vahti",
	"laji": "Koira",
	"omistajaId": 1
}
```

Haku (`GET /etsi-puhelin/{lemmikinNimi}`):

```text
/etsi-puhelin/Vahti
```

## Yleisimmat ongelmat

### Portti 5055 on varattu

Jos saat virheen "address already in use", pysayta vanha prosessi ja kaynnista uudelleen.

### Swagger ei avaudu

Varmista, etta sovellus on kaynnissa ja avaat oikean osoitteen:

```text
http://localhost:5055/swagger/index.html
```
