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

## Local environment and execution

1. **Configure the services.** Supply database credentials and matching JWT signing settings through local runtime configuration. Set `ApiFySettings:AccessToken` for Scraper.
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
