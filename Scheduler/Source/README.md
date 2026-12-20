# Social Observer - Web System: SC.SocialObserver Scheduler .NET

![Social Observer](SC.SocialObserver.Scheduler/SC.SocialObserver.Scheduler.Service/wwwroot/Image/01.png)

**Background service that schedules Instagram data imports and processing.**

> SC.SocialObserver Scheduler signs in through Auth Manager, coordinates calls to Scraper and Analytics, and records each processing step in its own database.

# Technical requirements

* .NET 8.0 LTS SDK.
* Windows and an interactive console to run the service and sign in.
* MySQL or MariaDB for the development environment.
* Follow Microsoft's coding style and the repository's architectural conventions.
* Maintain XML documentation for the code.

## Authentication

At startup, choose a locale and enter your email address and password in the console. Use an [SC.SocialObserver Auth Manager](../../Auth%20Manager/Source/README.MD) account with access to Scraper and Analytics. The Scheduler obtains a JWT from `POST /API/v1.0/User/Account/Login` and sends it with requests to both services.

## Environment settings

### Database settings

The `HTTP DEV` profile uses the `dbSCSocialObserverScheduler_Development` database. Set `BaseContextSettings__ConnectionStrings__0__ConnectionStringMySQL` in the Scheduler process. Use a database account with permission to apply migrations at startup.

See the [repository's local setup instructions](../../README.md#local-passwords-secrets-and-settings) for the connection string, JWT keys, and Auth Manager development account.

### Service connection settings

| Service | Development base URL | Environment variable |
| --- | --- | --- |
| Auth Manager | `http://localhost:5001/API` | `SCSocialObserverAuthManagerSettings__UrlBase` |
| Scraper | `http://localhost:5003/API` | `SCSocialObserverScraperSettings__UrlBase` |
| Analytics | `http://localhost:5005/API` | `SCSocialObserverAnalyticsSettings__UrlBase` |

If you change the ports, update the URLs in the Scheduler process and keep the `/API` path.

### Telegram notifications

Notifications are optional. To enable them, set `Telegram__ChatId` and configure `Telegram__InfoBotToken` for progress updates or `Telegram__AlertBotToken` for startup and error alerts. Supply tokens through environment variables or a secrets manager.

## Features

1. Asks [Scraper](../../Scraper/Source/README.md) to import Instagram scraper runs, profiles, and posts.
2. Asks [Analytics](../../Analytics/Source/README.MD) to import and group the data and calculate indexes when profile and post data are available.
3. Records each step in the `ProcessRuns` table in the Scheduler database.

The timer checks the local time as soon as you sign in and once an hour after that. It starts jobs when a check falls within the 8 AM, 10 AM, 2 PM, or 8 PM hour in the host machine's time zone.

## Local setup and execution

1. Configure the credentials and start Auth Manager, Scraper, and Analytics using the `HTTP DEV` profile.
2. Open [SC.SocialObserver.Scheduler.sln](SC.SocialObserver.Scheduler/SC.SocialObserver.Scheduler.sln) and run the service project, or run the command below from `Scheduler/Source`.
3. In the console, choose `pt-BR` or `en-US` and sign in with an Auth Manager account. Keep the service running so the timer can continue checking the time.

```powershell
dotnet run --project "SC.SocialObserver.Scheduler/SC.SocialObserver.Scheduler.Service/SC.SocialObserver.Scheduler.Service.csproj" --launch-profile "HTTP DEV"
```

Scheduler and Dashboard use ports `5007` and `5008` in their development profiles. Change one service's ports to run both at the same time.
