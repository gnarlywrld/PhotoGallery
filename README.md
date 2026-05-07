# 📷 PhotoGallery

Webová aplikace pro správu a prohlížení fotografií. Umožňuje nahrávat snímky s popisem a kategorií, prohlížet je v responzivní galerii s fulltextovým vyhledáváním a správou prostřednictvím jednoduchého webového rozhraní.

---

## 📸 Náhledy

### Domovská stránka
![Domovská stránka](docs/screenshots/snimekdomu.png)

### Galerie fotografií
![Galerie fotografií](docs/screenshots/snimekgalerie.png)

### Nahrávání fotografií
![Nahrávání fotografií](docs/screenshots/snimeknahrat.png)

---

## 🛠️ Použité technologie

| Technologie | Verze | Účel |
|---|---|---|
| **ASP.NET Core** | 8.0 | Webový framework, hostování aplikace |
| **Razor Pages** | 8.0 | Server-side šablony stránek |
| **Entity Framework Core** | 8.x | ORM, přístup k databázi |
| **SQLite** | embedded | Relační databáze (bez serveru) |
| **Bootstrap** | 5.3.3 | Responzivní UI, komponenty |
| **Bootstrap Icons** | 1.11.3 | Vektorové ikony |
| **C#** | 12 | Programovací jazyk backendu |
| **Docker** | — | Kontejnerizace (volitelné) |

---

## ✅ Požadavky před spuštěním

Pro spuštění aplikace je potřeba nainstalovat pouze:

- **[.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)** – runtime i nástroje pro sestavení  
  Stáhnout: https://dotnet.microsoft.com/download/dotnet/8.0

> SQLite databáze je zabudována přímo v projektu přes NuGet balíček `Microsoft.Data.Sqlite` — **žádný databázový server není potřeba**.

Ověření instalace:

```bash
dotnet --version
# výstup: 8.0.x
```

---

## 🚀 Instalace a spuštění

### Standardní spuštění (.NET SDK)

```bash
# 1. Klonování repozitáře
git clone https://github.com/gnarlywrld/PhotoGallery.git
cd PhotoGallery

# 2. Obnovení NuGet balíčků
dotnet restore

# 3. Instalace EF Core CLI nástroje (pouze poprvé)
dotnet tool install --global dotnet-ef

# 4. Aplikace migrací databáze
dotnet ef database update

# 5. Spuštění aplikace
dotnet run
```

Aplikace bude dostupná na adrese: **http://localhost:5000**

> Při prvním spuštění se automaticky vytvoří soubor `gallery.db` a vloží se 3 ukázková fotografická záznamy.

---

### Spuštění přes Docker (bez nutnosti .NET SDK)

```bash
# Sestavení Docker obrazu
docker build -t photogallery:latest .

# Spuštění kontejneru (port 5000 na hostiteli → 8080 v kontejneru)
docker run -d \
  --name photogallery-app \
  -p 5000:8080 \
  -v "$(pwd)/wwwroot/uploads:/app/wwwroot/uploads" \
  photogallery:latest
```

Aplikace bude dostupná na adrese: **http://localhost:5000**

Zastavení kontejneru:

```bash
docker stop photogallery-app
```

---

## 📁 Struktura projektu

```
PhotoGallery/
│
├── Data/
│   └── AppDbContext.cs            # EF Core databázový kontext, konfigurace entit
│
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs     # Počáteční migrace — vytvoření tabulky Photos
│   └── AppDbContextModelSnapshot.cs        # Snímek aktuálního modelu databáze
│
├── Models/
│   └── Photo.cs                   # Datový model fotografie (entita EF Core)
│
├── Pages/
│   ├── Shared/
│   │   └── _Layout.cshtml         # Sdílené rozložení: navbar, footer, toast notifikace
│   ├── Gallery/
│   │   ├── Index.cshtml           # Stránka galerie: mřížka, filtr, vyhledávání
│   │   ├── Index.cshtml.cs        # Page model galerie: načtení fotek z DB
│   │   ├── Detail.cshtml          # Detail fotografie: náhled, lightbox, smazání
│   │   └── Detail.cshtml.cs       # Page model detailu: GET + POST (smazání)
│   ├── Index.cshtml               # Domovská stránka s hero sekcí
│   ├── Index.cshtml.cs            # Page model domovské stránky
│   ├── Upload.cshtml              # Formulář pro nahrávání fotografií
│   ├── Upload.cshtml.cs           # Page model nahrávání: validace, uložení souboru + DB
│   ├── Error.cshtml               # Chybová stránka
│   ├── _ViewImports.cshtml        # Globální using direktivy, tag helpers
│   └── _ViewStart.cshtml          # Nastavení výchozího layoutu
│
├── wwwroot/
│   ├── css/
│   │   └── site.css               # Vlastní styly: hero, galerie, detail, lightbox
│   ├── js/
│   │   └── site.js                # Sdílené klientské skripty
│   ├── uploads/                   # Složka pro nahrané soubory fotografií
│   │   └── .gitkeep               # Zástupný soubor pro sledování prázdné složky
│   └── favicon.svg                # Favicon aplikace (kamera emoji)
│
├── appsettings.json               # Konfigurace aplikace: connection string, logging
├── appsettings.Development.json   # Konfigurace pro vývojové prostředí
├── Dockerfile                     # Definice Docker obrazu (vícestupňové sestavení)
├── PhotoGallery.csproj            # Definice projektu, NuGet závislosti
└── Program.cs                     # Vstupní bod: DI kontejner, middleware, seed data
```

---

## ✨ Funkce aplikace

### Galerie (`/Gallery`)
- Responzivní mřížka fotografií: 1 sloupec (mobil) / 2 sloupce (tablet) / 3 sloupce (desktop)
- Zobrazení miniatury s poměrem stran 4:3, názvem, kategorií, datem a velikostí souboru
- **Fulltextové vyhledávání** podle názvu a popisu v reálném čase (bez znovunačtení stránky)
- **Filtrování podle kategorií** pomocí tlačítek (Vše + dostupné kategorie z DB)
- Kombinace vyhledávání a filtru funguje současně
- Stav prázdné galerie s výzvou k nahrání první fotografie
- Stav prázdných výsledků při nevyhovujícím filtru
- Každá karta je klikatelná a odkazuje na detail fotografie

### Detail fotografie (`/Gallery/Detail?id={id}`)
- Zobrazení fotografie v plné šířce kontejneru s `object-fit: contain`
- **Lightbox** — kliknutím na fotografii se otevře Bootstrap modální okno s maximálním zobrazením
- Metadata pod fotografií: datum nahrání (česky), velikost souboru, název souboru
- Odznak kategorie (badge)
- **Smazání fotografie** — tlačítko spustí konfirmační modální okno; po potvrzení se smaže záznam z DB i fyzický soubor
- Tlačítko „Zpět do galerie"
- Zobrazení šedého zástupného obrázku, pokud soubor na disku neexistuje

### Nahrávání (`/Upload`)
- Formulářová pole: Název (povinné, max 100 znaků), Popis (volitelné), Kategorie (výběr ze 5 možností), Soubor
- **Validace na straně klienta**: kontrola formátu souboru a velikosti okamžitě při výběru
- **Validace na straně serveru**: povolené formáty JPEG, PNG, GIF, WebP; max. 10 MB
- Počítadlo znaků pro pole Název (živé 0/100)
- Zobrazení názvu a velikosti vybraného souboru před odesláním
- **XHR nahrávání** s reálným Bootstrap progress barem (procenta z události `upload.progress`)
- Generování unikátních názvů souborů pomocí `Guid.NewGuid()` (prevence konfliktů)
- Přesměrování na galerii po úspěšném nahrání s toast notifikací o úspěchu

### Navigace a UI
- Tmavý responzivní navbar s ikonami
- Odznak s celkovým počtem fotografií u odkazu „Galerie" (dynamicky z DB)
- Zvýraznění aktivní stránky v navbaru (server-side, `aria-current="page"`)
- Toast notifikace po úspěšném nahrání nebo smazání fotografie (automaticky zmizí po 5 s)
- Emoji favicon (📷) v SVG formátu
- Patička s rokem a informací o technologii

---

## 🗄️ Schéma databáze

Tabulka **`Photos`** (SQLite):

| Sloupec | Typ C# | Typ SQLite | Povinné | Popis |
|---|---|---|---|---|
| `Id` | `int` | `INTEGER` | ✅ Ano | Primární klíč, auto-increment |
| `Title` | `string` | `TEXT` | ✅ Ano | Název fotografie, max. 200 znaků |
| `Description` | `string?` | `TEXT` | ❌ Ne | Textový popis fotografie, max. 1000 znaků |
| `FileName` | `string?` | `TEXT` | ❌ Ne | Název uloženého souboru (GUID + přípona), max. 500 znaků |
| `FileSize` | `long` | `INTEGER` | ✅ Ano | Velikost souboru v bajtech |
| `UploadedAt` | `DateTime` | `TEXT` | ✅ Ano | Datum a čas nahrání (UTC) |
| `Category` | `string?` | `TEXT` | ❌ Ne | Kategorie: Příroda / Architektura / Lidé / Sport / Ostatní, max. 100 znaků |

---

## ⚙️ Konfigurace

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=gallery.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

| Klíč | Výchozí hodnota | Popis |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `Data Source=gallery.db` | Cesta k SQLite souboru (relativně k pracovnímu adresáři aplikace) |
| `Logging:LogLevel:Default` | `Information` | Úroveň logování pro obecné zprávy |
| `Logging:LogLevel:Microsoft.AspNetCore` | `Warning` | Potlačení informačních zpráv frameworku |

### Maximální velikost nahrávaného souboru

Limit je nastaven v kódu validace v `Pages/Upload.cshtml.cs`:

```csharp
private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
```

Výchozí limit Kestrel serveru (30 MB) je dostatečný — není potřeba extra konfigurace.

### Adresář pro nahrané soubory

Soubory se ukládají do `wwwroot/uploads/` s automaticky generovanými názvy ve formátu:

```
{guid}.{přípona}       // např. a3f7c2d1-8b4e-4f9a-bc12-3456789abcde.jpg
```

---

## ⚠️ Známá omezení a možná vylepšení

1. **Seed data vs. kategorie formuláře** — ukázková data vložená při startu aplikace používají kategorii `Krajina`, která není dostupná v rozbalovacím seznamu formuláře pro nahrávání (ten nabízí: Příroda, Architektura, Lidé, Sport, Ostatní). Tato nekonzistence nemá vliv na funkci, ale hodí se sjednotit.

2. **`EnsureCreated()` místo migrací** — databázové schéma se vytváří metodou `EnsureCreated()`, nikoli `Migrate()`. To znamená, že při změně modelu je nutné ručně smazat soubor `gallery.db` — automatická migrace pro produkční nasazení není plně připravena.

3. **Žádná autentizace** — aplikace nemá systém přihlašování. Kdokoli může nahrávat nebo mazat fotografie. Pro produkční nasazení by bylo nezbytné implementovat ASP.NET Core Identity nebo jiný autentizační mechanismus.

4. **Lokální úložiště souborů** — fotografie se ukládají na disk serveru do složky `wwwroot/uploads/`. Při nasazení v kontejnerizovaném prostředí bez persistentního svazku (volume) se soubory při restartu ztratí. Vhodným vylepšením by bylo cloudové úložiště (Azure Blob Storage, AWS S3 ap.).

5. **Chybí generování miniatur** — v galerii se jako miniatura používá originální soubor fotografie. Velké fotografie (např. 10 MB) se stáhnou celé, i když zobrazení potřebuje jen malý náhled. Implementace on-the-fly resizingu (např. pomocí knihovny `SixLabors.ImageSharp`) by výrazně zlepšila výkon.

---

## 👥 Autoři

| | |
|---|---|
| **Iurii Govorov** | Vývojář |
| **David Volodin** | Vývojář |
| **Vysoká škola finanční a správní (VŠFS)** | Akademická instituce |
| **Rok** | 2025 |
