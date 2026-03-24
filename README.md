# Lemmikki

API-harjoitus, jossa hallitaan omistajia ja lemmikkeja (SQLite + ASP.NET Core Minimal API).

## Opettajalle: miten opiskelijat saavat paasyyn

Valitse jompikumpi tapa:

1. **Public-repo**: opiskelijat voivat kloonata suoraan linkista.
2. **Private-repo**: lisaa opiskelijat collaboratoriksi GitHubissa.

Collaboratorien lisays GitHubissa:

1. Avaa repository -> **Settings** -> **Collaborators and teams**.
2. Paina **Add people**.
3. Syota opiskelijan GitHub-kayttajanimi.
4. Opiskelija hyvaksyy kutsun omasta sahkopostistaan tai GitHub-notifikaatiosta.

## Valmis kutsuviesti opiskelijoille

Kopioi ja laheta tama esimerkiksi Teamsiin/sahkopostiin:

```text
Hei,

Kurssin API-harjoituskoodi on GitHubissa:
https://github.com/afrilander/Lemmikki

Jos repo on private, hyvaksy ensin GitHub-kutsu (Collaborator invite).

Kayttoonotto:
1) git clone https://github.com/afrilander/Lemmikki.git
2) cd Lemmikki
3) dotnet restore
4) dotnet run --urls http://localhost:5055
5) Avaa selaimessa: http://localhost:5055/swagger/index.html

Testit:
- dotnet test

Terveisin,
[Opettajan nimi]
```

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
