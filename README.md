# NBP – Muzicka aplikacija

Web aplikacija za praćenje muzičkog ukusa korisnika, pretragu i slušanje pesama, kreiranje plejlista i evidenciju slušanja. Aplikacija koristi NoSQL baze podataka Redis i Neo4j, dok se podaci o pesmama i izvođačima preuzimaju putem Deezer API-ja.

## Projekat 1 – Redis

Prvi deo projekta predstavlja aplikaciju za praćenje muzičkog ukusa korisnika, zasnovanu na Redis bazi podataka.

### Funkcionalnosti

- Registracija i prijavljivanje korisnika
- Pregled i izmena korisničkog profila i promena lozinke
- Pretraga pesama putem Deezer API-ja
- Pregled izvođača i pesama
- Kreiranje, pregled i brisanje plejlista
- Dodavanje i uklanjanje pesama iz plejlista
- Evidencija preslušanih pesama
- Pregled ličnih statistika slušanja
- Pregled globalnih statistika – pet najslušanijih pesama i izvođača

### Korišćene tehnologije

Backend:
- C# / ASP.NET Core (.NET 9)
- Redis
- StackExchange.Redis
- JWT autentifikacija

Frontend:
- React
- Vite
- Axios
- React Router

Ostalo:
- Docker
- Deezer API

### Redis – model podataka

Redis se koristi kao primarna baza podataka za čuvanje korisnika, pesama, izvođača, plejlista i podataka o slušanju. Za organizaciju podataka koriste se odgovarajuće Redis strukture, uključujući Hash, Set, Sorted Set i Stream.

## Projekat 2 – Redis i Neo4j

Drugi deo projekta predstavlja proširenje postojeće aplikacije korišćenjem Neo4j graf baze podataka.

Redis zadržava svoju ulogu iz prvog projekta, dok se Neo4j koristi za predstavljanje i obradu odnosa između korisnika i pesama, kao i za funkcionalnosti povezivanja korisnika.

### Funkcionalnosti

- Slanje, prihvatanje, odbijanje i otkazivanje zahteva za prijateljstvo
- Pregled liste prijatelja i uklanjanje prijatelja
- Pregled zajedničkih prijatelja
- Preporuka novih prijatelja
- Povezivanje korisnika sa pesmama koje su slušali
- Preporuka pesama na osnovu muzičkog ukusa prijatelja

### Neo4j – model grafa

Graf model obuhvata čvorove koji predstavljaju korisnike i pesme, kao i sledeće relacije:

- `SENT_REQUEST` – predstavlja zahtev za prijateljstvo između korisnika.
- `FRIENDS_WITH` – predstavlja prijateljstvo između dva korisnika.
- `LISTENED_TO` – povezuje korisnika sa pesmom koju je slušao.

Na osnovu ovih odnosa omogućeno je pronalaženje zajedničkih prijatelja i generisanje preporuka prijatelja i pesama.

## Pokretanje projekta

### Preduslovi

Pre pokretanja potrebno je instalirati:

- .NET 9 SDK
- Node.js i npm
- Docker Desktop

### 1. Konfiguracija Redis-a

U glavnom direktorijumu projekta napraviti lokalni `.env` fajl na osnovu `.env.example` fajla.

U `.env` fajlu podesiti lozinku za Redis:

```env
REDIS_PASSWORD=unesi_svoju_redis_lozinku
```

### 2. Konfiguracija backend-a

U direktorijumu `backend` napraviti `appsettings.json` fajl na osnovu `appsettings.example.json` fajla.

U `appsettings.json` podesiti Redis konekciju:

```json
{
  "Redis": {
    "ConnectionString": "localhost:6379,password=unesi_svoju_redis_lozinku"
  }
}
```

Lozinka mora biti ista kao vrednost `REDIS_PASSWORD` iz `.env` fajla.

Ostala podešavanja iz primera konfiguracije, kao što su CORS adresa, JWT issuer, audience i vreme važenja tokena, mogu ostati nepromenjena za lokalno pokretanje.

JWT ključ čuva se pomoću .NET User Secrets mehanizma i ne nalazi se u `appsettings.json` fajlu.

Otvoriti terminal u direktorijumu `backend` i postaviti sopstveni JWT ključ:

```bash
dotnet user-secrets set "Jwt:Key" "OVDE_UNESI_SVOJ_TAJNI_KLJUC"
```

Ključ treba da bude nasumično generisan i najmanje 32 bajta dug.

### 3. Konfiguracija Neo4j baze

U root `.env` fajlu dodati konfiguraciju za Neo4j:

```env
NEO4J_URI=bolt://localhost:7687
NEO4J_USERNAME=neo4j
NEO4J_PASSWORD=unesi_svoju_neo4j_lozinku
NEO4J_DATABASE=neo4j
```

Lozinka mora odgovarati lozinci definisanoj za Neo4j u Docker Compose konfiguraciji.

### 4. Pokretanje Redis i Neo4j baza

Iz glavnog direktorijuma projekta pokrenuti:

```bash
docker compose up -d
```

Ovom komandom pokreću se Redis i Neo4j kontejneri.

Redis je dostupan na portu `6379`, dok je Neo4j dostupan na sledećim adresama:

- Neo4j Browser: `http://localhost:7474`
- Bolt konekcija: `bolt://localhost:7687`

Obe baze koriste Docker volumene za trajno čuvanje podataka.

### 5. Pokretanje backend-a

U terminalu otvoriti direktorijum `backend`:

```bash
dotnet run
```

Backend je dostupan na adresi:

`http://localhost:5143`

Swagger dokumentacija dostupna je na:

`http://localhost:5143/swagger`

Za pokretanje frontend aplikacije pogledati `frontend/README.md`.

### Zaustavljanje aplikacije

Redis i Neo4j kontejnere zaustaviti iz glavnog direktorijuma projekta:

```bash
docker compose down
```

Podaci ostaju sačuvani u Docker volumenima.