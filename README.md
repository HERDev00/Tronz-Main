# Tronz

**Tronz** (internal namespace `Tronzelas`) is a mobile-first **vehicle auction platform** built for the Angolan market. Sellers submit vehicles ("lotes"), staff validate them and group them into catalogs, and registered clients bid on them live.

Tronz was developed as the **final course project** of the Computer Science (Informática) technical high-school program at the *Complexo Escolar Politécnico do Girassol*, Luanda, Angola.

The solution is made up of three deliverables that share one data contract:

| Component | What it is | Who uses it |
|---|---|---|
| **Client app** (`Tronzelas.Client.*`) | .NET MAUI mobile app | Buyers and sellers |
| **Admin app** (`Tronzelas.Admin.*`) | .NET MAUI back-office app | Employees and administrators |
| **Server** (`Tronzelas.Server`) | ASP.NET Core 8 Web API + SignalR hub | Both apps |

---

## Features

### Client app
- Account creation with identity verification (Angolan BI number validation, front/back ID photos and a face photo)
- Login and password reset via an SMS verification code
- Browse auction catalogs and the vehicles inside them
- Join a live auction and place bids in real time
- Submit your own vehicle for sale and track its status ("My lotes")
- Notifications, profile editing, and terms and policies screens

### Admin app
- Employee login and profile
- Create, edit and remove **catalogs** and **lots** (with photos)
- **Validate** submitted lots and PDFs before they go to auction
- Create, start, close, edit and delete **auctions**
- Monitor live **bids** per auction
- Manage **clients** (including banning) and **employees**
- Settings

### Server
- REST API for accounts, catalogs, lots, photos, auctions, bids, notifications and password reset
- **SignalR hub** (`/leilaoHub`) that broadcasts bids and join/leave events to everyone in an auction
- PostgreSQL persistence through Entity Framework Core
- Password hashing with PBKDF2-HMAC-SHA3-512
- SMS delivery through the TelcoSMS gateway (Angola)
- Static image hosting under `/images`
- Swagger UI in development

---

## Architecture

```
Tronz-Main/
├── Tronz-Main.sln
│
├── Tronzelas.Server/              # ASP.NET Core 8 Web API + SignalR
│   ├── Controllers/               # HTTP endpoints
│   ├── Service/                   # Business logic (I*Service + implementation)
│   ├── Repository/                # Data access (I*Repository + implementation)
│   ├── Model/                     # EF Core entities, SignalR hub, crypto, SMS models
│   ├── Data/AppDbContext.cs       # EF Core context (PostgreSQL / Npgsql)
│   └── URL/Server.cs              # Public image URL and local storage path
│
├── Tronzelas.Client.DTO/          # DTOs shared by server, client and admin
│
├── Tronzelas.Client.Main/         # MAUI shell for the client app (entry point)
├── Tronzelas.Client.View/         # XAML pages
├── Tronzelas.Client.ViewModel/    # MVVM view models, API access, validators
│
├── Tronzelas.Admin.Main/          # MAUI shell for the admin app (entry point)
├── Tronzelas.Admin.View/          # XAML pages
└── Tronzelas.Admin.ViewModel/     # MVVM view models and API access
```

Both apps follow **MVVM** and are split into `Main` (host and startup), `View` and `ViewModel` projects. The server follows a layered **Controller → Service → Repository** structure with dependency injection.

### Tech stack

- **.NET 8**, C#
- **.NET MAUI** (Android, iOS, Mac Catalyst, Windows)
- **ASP.NET Core Web API** with **SignalR** for real-time bidding
- **Entity Framework Core 8** with **PostgreSQL** (Npgsql)
- **Swashbuckle** (Swagger / OpenAPI)

---

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- .NET MAUI workload: `dotnet workload install maui`
- [PostgreSQL](https://www.postgresql.org/download/)
- Visual Studio 2022 (17.8+) with the *.NET Multi-platform App UI* workload, or VS Code with the C# Dev Kit
- Android SDK / emulator, or a physical device, to run the mobile apps (Xcode is required for iOS and Mac Catalyst)

### 1. Create the database

Create a PostgreSQL database named `tronz`:

```sql
CREATE DATABASE tronz;
```

> **Note:** the repository does not include EF Core migrations or a SQL schema script. The context maps to these tables: `tabelafuncionario`, `tabelacliente`, `tabelanotificacao`, `tabelacatalogo`, `tabelalote`, `tabelafoto`, `tabelaleilao`, `tabelalance`, `tabelaredefinicaosenha`. You will need to generate migrations (`dotnet ef migrations add Initial`) or create the tables from the models in `Tronzelas.Server/Model/`.

### 2. Configure the server

Edit `Tronzelas.Server/appsettings.json` (or, better, use user secrets or environment variables) to point at your database:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost; Port=5432; Username=postgres; Database=tronz; Password=<your-password>"
  }
}
```

Then fix the image storage settings. Two places currently contain machine-specific values and **must be changed** before the server will work on your machine:

| File | Setting | Purpose |
|---|---|---|
| `Tronzelas.Server/Program.cs` | `PhysicalFileProvider("C:/Users/.../StorageTronzelas")` | Folder served at `/images` |
| `Tronzelas.Server/URL/Server.cs` | `Storage` | Folder where uploaded images are written |
| `Tronzelas.Server/URL/Server.cs` | `URL` | Public base URL clients use to load images (`http://<server-ip>:5153/images`) |

Make the folder exist and use the same path in both places.

### 3. Run the server

```bash
cd Tronzelas.Server
dotnet run --launch-profile http
```

The API listens on `http://*:5153` and Swagger is available at `http://localhost:5153/swagger` in development.

### 4. Point the apps at the server

Mobile devices cannot reach `localhost`, so each app needs your machine's LAN IP:

| App | File |
|---|---|
| Client | `Tronzelas.Client.ViewModel/Base/UrlPath.cs` |
| Admin | `Tronzelas.Admin.ViewModel/Base/UrlPath.cs` |

```csharp
public static string BaseUrlPath = "http://<your-lan-ip>:5153";
```

The device and the server must be on the same network, and your firewall must allow inbound connections on port `5153`.

### 5. Run the apps

```bash
# Client app
dotnet build Tronzelas.Client.Main -t:Run -f net8.0-android

# Admin app
dotnet build Tronzelas.Admin.Main -t:Run -f net8.0-android
```

Or open `Tronz-Main.sln` in Visual Studio, set the desired `Main` project as the startup project, and pick a device.

---

## API overview

All routes are absolute paths (no `/api` prefix) and are Portuguese-named. A summary by area:

| Area | Examples |
|---|---|
| Clients | `POST /criar/conta`, `GET /logar/conta/{email}/{senha}`, `PUT /editar/perfil`, `DELETE /eliminar/conta`, `GET /listar/cliente` |
| Password reset | `GET /redefinir/senha/codigo/{busca}`, `PUT /redefinir/senha/{busca}/{senha}`, `POST /guardar/codigo`, `GET /verificar/codigo/{clienteFk}/{codigo}` |
| Employees | `POST /cadastrar/funcionario`, `GET /logar/conta/funcionario/{email}/{senha}`, `GET /listar/funcionario`, `PUT /banir/usuario/{id}` |
| Catalogs | `GET /listar/catalogos`, `GET /visualizar/catalogo/{id}`, `POST /criar/catalogo`, `PUT /editar/catalogo`, `DELETE /remover/catalogo` |
| Lots | `POST /submeter/lote`, `GET /listar/lotes`, `GET /listar/lotes/catalogo/{id}`, `POST /cadastrar/lote`, `PUT /editar/lote` |
| Photos | `POST /carregar/imagem`, `GET /listar/imagens/{loteFk}`, `DELETE /excluir/imagem/{id}` |
| Auctions | `GET /listar/leiloes`, `POST /criar/leilao/{idlote}`, `POST /iniciar/leilao/{idcatalogo}`, `POST /fechar/leilao/{idcatalogo}`, `POST /entrar/leilao`, `POST /sair/leilao` |
| Bids | `POST /fazer/lance`, `GET /listar/lances/leilao/{id}`, `GET /listar/lances/cliente/{id}` |
| Notifications | `GET /listar/notificacoes`, `POST /notificar/usuario` |

Open Swagger for the complete, current list.

### Real-time (SignalR)

Hub endpoint: **`/leilaoHub`**

| Hub method | Description |
|---|---|
| `AdicionarAoLeilao(leilaoId, cliente)` | A client joins an auction group |
| `AdicionarAoLeilaoFuncionario(leilaoId)` | An employee observes an auction |
| `DarLance(lance)` | Broadcasts a new bid to the auction group (`LanceRecebido`) |
| `RemoverDoLeilao(leilaoId, cliente)` | A client leaves an auction group |
| `EnviarNotificacao*` | Push notification helpers |

---

## Known issues and security notes

This project is a work in progress. Before deploying it anywhere beyond a local development setup, address the following:

- **Hardcoded secrets.** The database password lives in `appsettings.json` and the SMS gateway API key is hardcoded as a default value in `Tronzelas.Server/Model/Sms/Mensagem.cs`. Move both to user secrets or environment variables, and **rotate the SMS key**, since it is now in version-control history.
- **Credentials in the URL.** Login is `GET /logar/conta/{email}/{senha}`, which puts the password in the request path and therefore in server logs and proxies. Switch to `POST` with a body.
- **No authentication or authorization on the API.** `UseAuthorization()` is registered, but no authentication scheme is configured, and employee-only endpoints (lots, catalogs, banning, auctions) are not protected. Add JWT bearer auth and role checks.
- **Plain HTTP.** HTTPS redirection is disabled in development, and the apps are configured with `http://` URLs. Use TLS in any real deployment.
- **Machine-specific paths and IPs** are hardcoded in `Program.cs`, `Server.cs` and both `UrlPath.cs` files.
- **Payment is not implemented.** `PaymantPage` is an empty placeholder.
- **No tests and no database migrations** are included.

---

## Roadmap ideas

- Authentication (JWT) and role-based authorization
- EF Core migrations and seed data
- Payment integration
- Configuration through environment variables instead of source constants
- Automated tests for the service layer and bid-validation rules
- CI pipeline (build server and MAUI projects)

---

## Authors

Developed by:

- **Hércules Vanda**
- **Elávio dos Santos**
- **Rúben Ribeiro**

Final course project, Computer Science (Informática), Complexo Escolar Politécnico do Girassol.

---

## License

No license file is included in this repository. Add one (for example MIT) if you intend to make the project open source.
