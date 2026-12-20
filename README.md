# Social Observer - .NET Backend Solutions

![Social Observer](Scraper/Source/SC.SocialObserver.Scraper/SC.SocialObserver.Scraper.Service/wwwroot/Image/01.png)

**Backend services for collecting, processing, and presenting Instagram data from Apify.**

> This repository contains four web APIs, a hosted Scheduler, shared class libraries, and Postman environments for testing the services together.

# Technical requirements

* .NET 8 SDK.
* MySQL or MariaDB for the checked-in Development settings.
* Follow the repository's C# coding style and layered architecture.
* Maintain XML documentation for public code.

## Authentication

**Auth Manager** manages clients, applications, and users. It issues JWT access tokens through `POST /API/v1.0/User/Account/Login`. The other services use those tokens when calling protected endpoints.

## Solutions

1. **[Auth Manager](Auth%20Manager/Source/README.MD)** — Manages client, application, and user records and issues access tokens.
2. **[Scraper](Scraper/Source/README.md)** — Finds actors and runs in Apify, then imports and stores Instagram profile and post datasets.
3. **[Analytics](Analytics/Source/README.MD)** — Imports data from Scraper, groups it by reporting interval, and calculates Instagram indexes.
4. **[Dashboard](Dashboard/Source/README.MD)** — Imports processed Instagram indexes for a date and exposes the stored results through a reporting API.
5. **[Scheduler](Scheduler/Source/sc-socialobserver-api-scheduler/SC.SocialObserver.Scheduler/SC.SocialObserver.Scheduler.sln)** — Signs in through Auth Manager and runs the Scraper and Analytics processes on a schedule.
6. **[Base Libraries](Base%20Libraries/Source/README.MD)** — Provides shared entities, validators, HTTP clients, repositories, and infrastructure for configuring APIs and initializing databases.

## Processing flow

> **Apify → Scraper → Analytics → Dashboard**

Scheduler coordinates data imports in Scraper and processing in Analytics. Dashboard imports the results through its own API.

## Local passwords, secrets, and settings

The Development files provide nonsecret defaults and leave credential values empty. Set secrets in the environment of the process you use to start each service. Environment variables override the Development JSON settings, and `__` separates nested configuration keys. Use development credentials and keep them out of tracked settings, launch profiles, and exported Postman environments. See [ASP.NET Core configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-8.0#environment-variables) and [local secret storage](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-8.0).

### Database access

Use a local database account that can apply migrations to the service's Development catalog. The `HTTP DEV` profiles use MySQL or MariaDB (`DatabaseType` is `0`). In each service's PowerShell 7.2 or newer session, enter the complete connection string for that service.

```powershell
$env:BaseContextSettings__ConnectionStrings__0__ConnectionStringMySQL = Read-Host 'Development MySQL connection string' -MaskInput
```

For example, the Analytics connection string has this form.

```text
Server=127.0.0.1;Port=3306;Database=dbSCSocialObserverAnalytics_Development;User ID=<local-user>;Password=<local-password>;
```

| Service | Development catalog |
| --- | --- |
| Auth Manager | `dbSCSocialObserverUsers_Development` |
| Scraper | `dbSCSocialObserverScraper_Development` |
| Analytics | `dbSCSocialObserverAnalytics_Development` |
| Dashboard | `dbSCSocialObserverDashboard_Development` |
| Scheduler | `dbSCSocialObserverScheduler_Development` |

The connection-string variable has the same name in every service. Give each process its own catalog. For an installation already configured with SQL Server migrations, use `BaseContextSettings__ConnectionStrings__0__DatabaseType=1` and supply `BaseContextSettings__ConnectionStrings__0__ConnectionStringSQLServer`.

### JWT and Auth Manager accounts

Generate one random JWT key for the local environment. The current token flow requires the same value for both JWT key settings across Auth Manager, the other APIs, and Scheduler. Run this once in a parent PowerShell 7.2 or newer session before opening the service sessions from it, or load the same value into each service from your development secret store.

```powershell
$jwtKey = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$env:BaseAuthSettings__JwksSettings__Key = $jwtKey
$env:BaseAuthSettings__JwksSettings__IssuerSigningKey = $jwtKey
```

For a fresh Auth Manager database, set the password for the configured support account before starting Auth Manager. The seed reads the plaintext password from the legacy `PasswordHash` setting and passes it to ASP.NET Core Identity to hash. An empty value skips account creation.

```powershell
$env:BaseUsersSettings__SupportUsers__0__PasswordHash = Read-Host 'Initial support account password' -MaskInput
```

* Sign in with the support account's configured email and password. To customize a fresh support account, set `BaseUsersSettings__SupportUsers__0__Email` and `BaseUsersSettings__SupportUsers__0__UserName` to the same address. For an existing database, use the account already provisioned there.
* To create additional users through the Auth Manager API, supply a separate initial password through `BaseUsersSettings__DefaultPassword`.
* Keep the JWT issuer consistent across services. If you customize the client's name, set `BaseAuthSettings__JwtAuthenticationSettings__ValidAudience` to match that name in each service that validates its tokens.

### Apify, Scheduler, and Postman

* In the Scraper process, set `ApiFySettings__AccessToken` to an [Apify API token](https://docs.apify.com/account/api-tokens). If you use different Instagram actors, override the matching items in `ScraperSettings:ActiveConfiguredScrapers`, for example with `ScraperSettings__ActiveConfiguredScrapers__0` and `ScraperSettings__ActiveConfiguredScrapers__1`.
* Scheduler prompts for an Auth Manager email address and password. For optional Telegram notifications, set `Telegram__ChatId` and supply `Telegram__InfoBotToken` for process updates or `Telegram__AlertBotToken` for startup and error alerts. Scheduler can run with both bots unset. Get the tokens through [BotFather](https://core.telegram.org/bots/tutorial#obtain-your-bot-token) and give the corresponding bots permission to post in the target chat.
* If you change the local ports, update the consumer's `SCSocialObserverScraperSettings__UrlBase`, `SCSocialObserverAnalyticsSettings__UrlBase`, or `SCSocialObserverAuthManagerSettings__UrlBase` as applicable. Keep the `/API` path in those base URLs.
* In Postman, supply `MasterUser` and `MasterPassword` in your local Social Observer environments, then obtain `AccessToken` through **Account → Login**. For direct Apify requests, use the Apify environment and supply its `AccessToken` locally. Update the local base and login URLs if you change ports.

## Local environment and execution

1. **Configure the services.** Apply the local settings documented above before starting any service.
2. **Start the APIs.** Use the `HTTP DEV` profile for Auth Manager, Scraper, Analytics, and Dashboard. Each service applies its Entity Framework Core migrations at startup and exposes Swagger at `/swagger`. The Development databases use the `db` prefix, for example `dbSCSocialObserverAnalytics_Development`.
3. **Start Scheduler when needed.** Scheduler and Dashboard both use ports `5007` and `5008` in their checked-in Development profiles. Change one service's ports to run both at the same time.

From the repository root, build and start Auth Manager with these commands.

```sh
dotnet build "Auth Manager/Source/SC.SocialObserver.AuthManager.sln"
dotnet run --project "Auth Manager/Source/SC.SocialObserver.AuthManager.Service/SC.SocialObserver.AuthManager.Service.csproj" --launch-profile "HTTP DEV"
```

## Testing with Postman

Import the [collection and Development environments](Postman/README.MD). Add credentials to your local environment, then run **Account → Login** to populate the access token. The guide walks through importing data in Scraper, processing it in Analytics, and querying the results in Dashboard.

## Building Base Libraries

The services reference rebuilt DLLs in their solution-local `SC.SocialObserver.BaseLibraries` folders. Build the Base Libraries solution when the shared source changes. A Debug build writes to `Base Libraries/Source/DLLs/Debug/net8.0`. Refresh the DLLs in each consuming solution before rebuilding it.
