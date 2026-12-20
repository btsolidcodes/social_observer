# Social Observer - Web System: SC.SocialObserver Scraper .NET API

![Social Observer](https://github.com/relatorio-brasil/sc-socialobserver-api-scraper/blob/dev/SC.SocialObserver.Scraper/SC.SocialObserver.Scraper.Service/wwwroot/Image/01.png)

**Web API for importing social media data.**

> Scraper imports social media data collected by Apify.
> **Keep this file up to date with the instructions the development team needs.**

# Technical requirements

* .NET 8.0 LTS.
* Follow Microsoft's coding style.
* Follow the project's architectural conventions.
* Maintain XML documentation for the code.

## Authentication
The APIs use signed access tokens to authenticate requests and authorization policies to control access.
Obtain an access token from **SC.SocialObserver Auth Manager** before calling protected SC.SocialObserver Scraper endpoints.

### Getting an access token
> For local development, start SC.SocialObserver Auth Manager and send the following request to obtain an access token.

* URL is `http://localhost:5001/API/v1.0/User/Account/Login`.
* Method is `POST`.
* Header is `Content-Type: application/json`.
* Request body
```
{
   "UserName":"{username}",
   "Password":""
}
```
* Example response
```
{
   "AccessToken": "",
   "Expires": "06/05/2025 11:59:21 -03:00"
}
```

## Environment settings
The application requires settings for authentication and authorization, the database, CORS, supported locales, and Swagger.

### JWT signing settings (JWKS)
Add this object to `BaseAuthSettings` in `appsettings.{environment}.json`.
```
{
  "JwksSettings": {
      "JwksSettings": {
      "DefaultClockSkew": 15,
      "Issuer": "SC.SocialObserver",
      "IssuerSigningKey": "",
      "Key": ""
    }
  }
}
```
### Authorization policy settings
The application defines the authorization profiles it uses in its configuration. Add this object to `BaseAuthSettings` in `appsettings.{environment}.json`.
```
{
  "AuthorizationPolicySettings": {
    "AuthPolicies": [
      {
        "Claims": [
          {
            "Type": "Admin",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "Application",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "Client",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "DisplayName"
          },
          {
            "Type": "Email"
          },
          {
            "Type": "Status",
            "Values": [
              "1"
            ]
          },
          {
            "Type": "UserName"
          }
        ],
        "Name": "SC.SocialObserver Admin"
      },
      {
        "Claims": [
          {
            "Type": "Admin",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "Application",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "Client",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "DisplayName"
          },
          {
            "Type": "Email"
          },
          {
            "Type": "Status",
            "Values": [
              "1"
            ]
          },
          {
            "Type": "UserName"
          }
        ],
        "Name": "SC.SocialObserver Support"
      },
      {
        "Claims": [
          {
            "Type": "Application",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "Client",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "DisplayName"
          },
          {
            "Type": "Email"
          },
          {
            "Type": "Status",
            "Values": [
              "1"
            ]
          },
          {
            "Type": "UserName"
          }
        ],
        "Name": "SC.SocialObserver Client"
      },
      {
        "Claims": [
          {
            "Type": "Application",
            "Values": [
              "SC.SocialObserver"
            ]
          },
          {
            "Type": "DisplayName"
          },
          {
            "Type": "Email"
          },
          {
            "Type": "Status",
            "Values": [
              "1"
            ]
          },
          {
            "Type": "UserName"
          }
        ],
        "Name": "SC.SocialObserver User"
      }
    ]
  }
}
```
### JWT validation settings
Add this object to `BaseAuthSettings`.
```
{
	"JwtAuthenticationSettings": {
	  "RequireAudience": true,
	  "RequireExpirationTime": true,
	  "RequireHttpsMetadata": true,
	  "RequireSignedTokens": true,
	  "SaveToken": true,
	  "ValidateAudience": true,
	  "ValidateIssuer": true,
	  "ValidateIssuerSigningKey": true,
	  "ValidateLifetime": true,
	  "ValidAudience": "SC.SocialObserver"
	}
}
```
### Cross-origin resource sharing (CORS) settings
Add this object to `appsettings.{environment}.json` to configure CORS.
```
{
    "BaseCorsPolicySettings": {
    "Headers": [],
    "Methods": [],
    "Name": "SC.SocialObserver",
    "Origins": []
  }
}
```
### Database settings
For local development, set `DatabaseType` to `0` for MySQL or MariaDB, or `1` for SQL Server. Add this object to `appsettings.{environment}.json`.
```
{
	"BaseContextSettings": {
		"ConnectionStrings": [
			{
		      "ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverScraper_Development;uid={your_username};password=",
		      "ConnectionStringSQLServer": "Data Source={your_instance}; Initial Catalog=dbSCSocialObserverScraper_Development; Integrated Security=False; User Id={your_username}; Password=; TrustServerCertificate=true",
		      "ContextName": "SCSocialObserverScraperContext",
		      "DatabaseType": 0
	    }
	  ]
	}
}
```
### Locale settings
These settings define which locales the API controllers support. Add this object to `appsettings.{environment}.json`.
```
{
	"BaseControllersSettings": {
	  "SupportedCultures": [
	    "en-US",
	    "pt-BR"
	  ]
	}
}
```
### Swagger settings
Add this object to `appsettings.{environment}.json`.
```
{
	"BaseSwaggerSettings": {
		"ApiExplorer": {
			"GroupNameFormat": "V.v",
			"SubstitutionFormat": "V.v"
		},
		"Description": "<br>![SC.SocialObserver Scraper - Logo](/Image/01.png)",
		"DocumentName": "SC.SocialObserver Scraper - Web API",
		"GenerateExamples": true,
		"GenerateXmlObjects": true,
		"OpenApiSecurityScheme": {
			"Description": "JWT authorization header using the Bearer schema. Type 'Bearer' [space] and then your token in the text input below. Example: Bearer {token}",
			"Name": "Authorization"
		},
		"Title": "SC.SocialObserver Scraper - Development",
		"UseControllerSummaryAsTagDescription": true,
		"UseRouteNameAsOperationId": false,
		"UseXmlDocumentation": true
	}
}
```
### Apify connection settings
Add this object to `appsettings.{environment}.json`.
```
{
	"ApiFySettings": {
		"AccessToken": "",
		"UrlBase": "https://api.apify.com/v2",
		"EndpointListActors": "/acts",
		"EndpointGetActor": "/acts/{0}",
		"EndpointListRuns": "/acts/{0}/runs",
		"EndpointGetDatasetItems": "/datasets/{0}/items?format=json&skipEmpty=true&skipHidden=true"
	}
}
```
### Active Apify scraper settings
```
{
	"ScraperSettings": {
		"ActiveConfiguredScrapers": [
			"shu8hvrXbJbY3Eb9W",
			"dSCLg0C3YEZ83HzYX"
		]
	}
}
```

## Features

1. **Admin - Instagram Datasets**:
> * <u>GET - /API/v1.0/Admin/InstagramDataset</u>: _lists imported Instagram scraper datasets._
> * <u>POST - /API/v1.0/Admin/InstagramDataset/{datasetDataId}</u>: _imports a single Instagram scraper dataset._
> * <u>POST - /API/v1.0/Admin/InstagramDataset/ImportAll/{scraperId}</u>: _imports all datasets for a single scraper._
> * <u>GET - /API/v1.0/Admin/InstagramDataset/ImportAll/{scraperId}</u>: _lists datasets by run._

2. **Admin - Instagram Profile Datasets**:
> * <u>GET - /API/v1.0/Admin/InstagramProfileDataset</u>: _lists imported Instagram profile scraper datasets._
> * <u>POST - /API/v1.0/Admin/InstagramProfileDataset/{datasetDataId}</u>: _imports a single Instagram profile scraper dataset._
> * <u>POST - /API/v1.0/Admin/InstagramProfileDataset/ImportAll/{scraperId}</u>: _imports all datasets for a single scraper._
> * <u>GET - /API/v1.0/Admin/InstagramProfileDataset/ListByRun</u>: _lists datasets by run._

3. **Admin - Runs**:
> * <u>POST - /API/v1.0/Admin/Run</u>: _creates a list of scraper runs._
> * <u>GET - /API/v1.0/Admin/Run</u>: _lists existing scraper runs._
> * <u>GET - /API/v1.0/Admin/Run/{id}</u>: _gets a single run by ID._
> * <u>GET - /API/v1.0/Admin/Run/ListFromApiFy</u>: _lists Apify runs filtered by scraper._

4. **Admin - Scrapers**:
> * <u>POST - /API/v1.0/Admin/Scraper</u>: _creates a list of scrapers._
> * <u>GET - /API/v1.0/Admin/Scraper</u>: _lists scrapers already created or imported._
> * <u>GET - /API/v1.0/Admin/Scraper/{id}</u>: _gets a single scraper by ID._
> * <u>GET - /API/v1.0/Admin/Scraper/GetFromApiFy/{id}</u>: _gets a single scraper from Apify._
> * <u>GET - /API/v1.0/Admin/Scraper/ListFromApiFy</u>: _lists Apify scrapers._

## Data structure - MySQL and MariaDB

1.	**CommonScrapers**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |DataId|	No|	varchar(50)|	-|	UNI|
    |Title|	No|	varchar(100)|	-|	-|
    |Description|	No|	text|	-|	-|
    |Name|	No|	varchar(100)|	-|	-|
    |CreatedAt|	No|	varchar(33)|	-|	-|
    |ModifiedAt|	Yes|	varchar(33)|	-|	-|

---

2. **InstagramProfileScraperDatasets**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |DataId|	No|	varchar(50)|	-|	-|
    |Url|	No|	varchar(300)|	-|	-|
    |InputUrl|	No|	varchar(300)|	-|	-|
    |UserName|	No|	varchar(150)|	-|	MUL|
    |FullName|	No|	varchar(150)|	-|	-|
    |FollowersCount|	Yes|	int(11)|	10|	-|
    |Verified|	Yes|	bit(1)|	1|	-|
    |Timestamp|	No|	varchar(33)|	-|	-|
    |RunId|	No|	varchar(36)|	-|	MUL|
    |FullObject|	No|	longtext|	-|	-|
    ```mermaid
    graph LR
    A(InstagramProfileScraperDatasets) === FK_RunId  ==> B(ScrapersRuns)
    ```
---

3. **InstagramScraperDatasets**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |DataId|	No|	varchar(50)|	-|	-|
    |Url|	No|	varchar(300)|	-|	-|
    |InputUrl|	No|	varchar(300)|	-|	-|
    |Timestamp|	No|	varchar(33)|	-|	-|
    |RunId|	No|	varchar(36)|	-|	MUL|
    |InstagramProfileId|	No|	varchar(36)|	-|	MUL|
    |FullObject|	No|	longtext|	-|	-|
    ```mermaid
    graph LR
    A(InstagramScraperDatasets) === FK_RunId  ==> B(ScrapersRuns)
    A(InstagramScraperDatasets) === FK_InstagramProfileId  ==> C(InstagramProfileScraperDatasets)
    ```
---

4. **ScrapersRuns**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |DataId|	No|	varchar(50)|	-|	MUL|
    |DataStatus|	No|	varchar(50)|	-|	-|
    |DatasetId|	No|	varchar(50)|	-|	-|
    |StartedAt|	No|	varchar(33)|	-|	-|
    |FinishedAt|	No|	varchar(33)|	-|	-|
    |Imported|	No|	bit(1)|	1|	-|
    |ImportingError|	Yes|	text|	-|	-|
    |ScraperId|	No|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(ScrapersRuns) === FK_ScraperId  ==> B(CommonScrapers)
    ```	
	

## Local setup and execution

 1. **Requirements**

 - MariaDB 10.5.9, available from the [MariaDB download page](https://mariadb.org/download/?t=mariadb&p=mariadb&r=11.3.0).
 - .NET 8.0 SDK, available from the [.NET download page](https://dotnet.microsoft.com/en-us/download/dotnet).

 2. **Local settings**

 - Set `BaseContextSettings__ConnectionStrings__0__ConnectionStringMySQL` in the service process to the connection string for `dbSCSocialObserverScraper_Development`. See the [repository setup instructions](../../README.md#local-passwords-secrets-and-settings) for the connection string, JWT keys, and any other credentials this service requires.

 3. **Running locally**

	> Run the commands in order in one of these shells.
	> - Windows PowerShell
	> - Developer PowerShell for Visual Studio 2022, inside or outside the IDE
	> - Windows Command Prompt
	> 
	> Follow the order shown below.

- Run `dotnet --info` to confirm that the .NET SDK is installed.

		dotnet --info
		
	The output includes the installed SDK version and runtime information.

		.NET SDK:
			Version:           9.0.201
			Commit:            071aaccdc2
			Workload version:  9.0.200-manifests.a3a1a094
			MSBuild version:   17.13.13+1c2026462

		Runtime Environment:
			OS Name:     Windows
			OS Version:  10.0.19045
			OS Platform: Windows
			RID:         win-x64
			Base Path:   C:\Program Files\dotnet\sdk\9.0.201\

		Host:
			Version:      9.0.3
			Architecture: x64
			Commit:       831d23e561

		.NET SDKs installed:
			9.0.201 [C:\Program Files\dotnet\sdk]
  
- Open the directory that contains the `.sln` file and list its contents to confirm you are in the right place.

		cd "{solution directory}"
		dir
	
	Example directory listing

		Mode                 LastWriteTime         Length Name
		----                 -------------         ------ ----
		d-----          5/6/2025  10:26 AM                SC.SocialObserver.BaseLibraries
		d-----         4/28/2025   1:29 PM                SC.SocialObserver.Scraper.Application
		d-----         4/24/2025   3:20 PM                SC.SocialObserver.Scraper.Data.External
		d-----          5/6/2025  10:59 AM                SC.SocialObserver.Scraper.Data.Internal
		d-----         4/29/2025   4:36 PM                SC.SocialObserver.Scraper.Domain
		d-----         4/28/2025   4:28 PM                SC.SocialObserver.Scraper.Infrastructure
		d-----          5/6/2025  11:52 AM                SC.SocialObserver.Scraper.Service
		-a----          5/2/2025  12:40 PM           5477 SC.SocialObserver.Scraper.sln

- Clean the solution and restore its dependencies.

	    dotnet clean
	    dotnet restore

- Build the solution.

		dotnet build

	A successful build reports `Build succeeded.` and lists the number of warnings and errors.

		Build succeeded.
			0 Warning(s)
			0 Error(s)

- From the solution directory, run the service using the `HTTP DEV` profile.

		cd "SC.SocialObserver.Scraper.Service"
		dotnet run --project "SC.SocialObserver.Scraper.Service.csproj" --launch-profile "HTTP DEV"

	Open Swagger at <https://localhost:5004/swagger/index.html> to confirm that the application is running.
	Press `Ctrl+C` to stop the application.
