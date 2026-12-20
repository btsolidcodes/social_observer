# Social Observer - Web System: SC.SocialObserver Analytics .NET API

![Social Observer](https://github.com/relatorio-brasil/sc-socialobserver-api-analytics/blob/dev/SC.SocialObserver.Analytics/SC.SocialObserver.Analytics.Service/wwwroot/Image/01.png)

**Web API for processing data collected by the SC.SocialObserver Scraper .NET API.**

> Analytics processes Apify data imported through SC.SocialObserver Scraper.
> **Keep this file up to date with the instructions the development team needs.**

# Technical requirements

* .NET 8.0 LTS.
* Follow Microsoft's coding style.
* Follow the project's architectural conventions.
* Maintain XML documentation for the code.

## Authentication
The APIs use signed access tokens to authenticate requests and authorization policies to control access.
Obtain an access token from **SC.SocialObserver Auth Manager** before calling protected SC.SocialObserver Analytics endpoints.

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
	      "ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverAnalytics_Development;uid={your_username};password=",
	      "ConnectionStringSQLServer": "Data Source={your_instance}; Initial Catalog=dbSCSocialObserverAnalytics_Development; Integrated Security=False; User Id={your_username}; Password=; TrustServerCertificate=true",
	      "ContextName": "SCSocialObserverAnalyticsContext",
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
		"Description": "<br>![SC.SocialObserver Analytics - Logo](/Image/01.png)",
		"DocumentName": "SC.SocialObserver Analytics - Web API",
		"GenerateExamples": true,
		"GenerateXmlObjects": true,
		"OpenApiSecurityScheme": {
		"Description": "JWT authorization header using the Bearer schema. Type 'Bearer' [space] and then your token in the text input below. Example: Bearer {token}",
		"Name": "Authorization"
		},
		"Title": "SC.SocialObserver Analytics - Development",
		"UseControllerSummaryAsTagDescription": true,
		"UseRouteNameAsOperationId": false,
		"UseXmlDocumentation": true
	}
}
```
### SC.SocialObserver Scraper connection settings
Add this object to `appsettings.{environment}.json`.
```
{
	"SCSocialObserverScraperSettings": {
		"UrlBase": "http://localhost:5003/API",
		"EndpointListScraper": "/v1.0/Admin/Scraper?status=1",
		"EndpointListScraperRun": "/v1.0/Admin/Run?scraperId={0}&imported=true",
		"EndpointListInstagramProfileDataset": "/v1.0/Admin/InstagramProfileDataset/ListByRun?runId={0}",
		"EndpointListInstagramDataset": "/v1.0/Admin/InstagramDataset/ListByRun?runId={0}"
	}
}
```

## Features

1. **Admin - Common Structures**:
> * POST - <u>/API/v1.0/Admin/CommonStructure/ImportScrapers</u>: _imports scrapers from SC.SocialObserver Scraper._
> * POST - <u>/API/v1.0/Admin/CommonStructure/ImportScraperRuns/{scraperId}</u>: _imports runs for a given scraper from SC.SocialObserver Scraper._
> * GET - <u>/API/v1.0/Admin/CommonStructure/ListScrapers</u>: _lists imported scrapers._
> * GET - <u>/API/v1.0/Admin/CommonStructure/ListScraperRuns/{scraperId}</u>: _lists imported runs._

2. **Admin - Instagram Grouped Data**:
> * GET - <u>/API/v1.0/Admin/InstagramGroupedData/ImportInstagramProfilesData</u>: _imports and groups Instagram profile datasets from SC.SocialObserver Scraper._
> * POST - <u>/API/v1.0/Admin/InstagramGroupedData/ImportInstagramData</u>: _imports and groups Instagram datasets from SC.SocialObserver Scraper for profiles already imported into Analytics._
> * POST - <u>/API/v1.0/Admin/InstagramGroupedData</u>: _lists grouped Instagram data._

## Data structure - MySQL and MariaDB

1.	**CommonScraperProcesses**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Title|	No|	varchar(100)|	-|	-|
    |Name|	No|	varchar(100)|	-|	-|
    |Status|	No|	int(11)|	10|	-|

---

2. **InstagramGroupedData**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |FullName|	Yes|	varchar(150)|	-|	-|
    |ProfileName|	No|	varchar(150)|	-|	-|
    |Followers|	No|	int(11)|	10|	-|
    |Likes|	No|	int(11)|	10|	-|
    |Comments|	No|	int(11)|	10|	-|
    |Play|	No|	int(11)|	10|	-|
    |Posts|	No|	int(11)|	10|	-|
    |InputUrl|	No|	varchar(300)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Timestamp|	No|	varchar(33)|	-|	-|
    |Start|	Yes|	date|	-|	-|
    |End|	Yes|	date|	-|	-|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |InstagramProfileRunId|	No|	varchar(36)|	-|	MUL|
    |InstagramRunId|	Yes|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(InstagramGroupedData) === FK_InstagramProfileRunId  ==> B(ScraperRunProcesses)
    A(InstagramGroupedData) --- FK_InstagramRunId --> C(ScraperRunProcesses)
    ```
---

3. **InstagramIndexes**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |FullName|	Yes|	varchar(150)|	-|	-|
    |ProfileName|	No|	varchar(150)|	-|	-|
    |InputUrl|	No|	varchar(300)|	-|	-|
    |Followers|	No|	int(11)|	10|	-|
    |Likes|	No|	int(11)|	10|	-|
    |Comments|	No|	int(11)|	10|	-|
    |Play|	No|	int(11)|	10|	-|
    |Posts|	No|	int(11)|	10|	-|
    |Timestamp|	No|	varchar(33)|	-|	-|
    |Interval|	No|	int(11)|	10|	-|
    |Eₐ|	No|	decimal(20,10)|	20|	-|
    |TAₐ|	No|	decimal(20,10)|	20|	-|
    |TF|	No|	decimal(20,10)|	20|	-|
    |TFⁿ|	No|	decimal(20,10)|	20|	-|
    |I|	No|	decimal(20,10)|	20|	-|
    |SCSocialObserverᵖ|	No|	decimal(20,10)|	20|	-|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |InstagramGroupedDataId|	No|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(InstagramIndexes) === FK_InstagramGroupedDataId  ==> B(InstagramGroupedData)
    ```
---
4. **ScraperRunProcesses**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Created|	No|	varchar(33)|	-|	-|
    |Modified|	Yes|	varchar(33)|	-|	-|
    |Removed|	Yes|	varchar(33)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Imported|	No|	bit(1)|	1|	-|
    |Processed|	No|	bit(1)|	1|	-|
    |Timestamp|	No|	varchar(33)|	-|	-|
    |ScraperId|	No|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(ScraperRunProcesses) === FK_ScraperId  ==> B(CommonScraperProcesses)
    ```
## Local setup and execution

 1. **Requirements**

 - MariaDB 10.5.9, available from the [MariaDB download page](https://mariadb.org/download/?t=mariadb&p=mariadb&r=11.3.0).
 - .NET 8.0 SDK, available from the [.NET download page](https://dotnet.microsoft.com/en-us/download/dotnet).

 2. **Local settings**

 - Set `BaseContextSettings__ConnectionStrings__0__ConnectionStringMySQL` in the service process to the connection string for `dbSCSocialObserverAnalytics_Development`. See the [repository setup instructions](../../README.md#local-passwords-secrets-and-settings) for the connection string, JWT keys, and any other credentials this service requires.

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
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Application
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Data.External
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Data.Internal
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Domain
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Infrastructure
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.Analytics.Service
		d-----          5/5/2025   3:26 PM                SC.SocialObserver.BaseLibraries
		-a----          5/5/2025   3:26 PM           5513 SC.SocialObserver.Analytics.sln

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

		cd "SC.SocialObserver.Analytics.Service"
		dotnet run --project "SC.SocialObserver.Analytics.Service.csproj" --launch-profile "HTTP DEV"

	Open Swagger at <https://localhost:5006/swagger/index.html> to confirm that the application is running.
	Press `Ctrl+C` to stop the application.
