# Social Observer - Web System: SC.SocialObserver Auth Manager .NET API

![Social Observer](https://github.com/relatorio-brasil/sc-socialobserver-auth-manager/blob/dev/SC.SocialObserver.AuthManager.Service/wwwroot/Image/01.png)

**Web API for user and access management.**

> This repository contains .NET services for managing users, applications, clients, and access.
> **Keep this file up to date with the instructions the development team needs.**

# Technical requirements

* .NET 8.0 LTS.
* Follow Microsoft's coding style.
* Follow the project's architectural conventions.
* Maintain XML documentation for the code.

## Authentication
The APIs use signed access tokens to authenticate requests and authorization policies to control access.
Obtain an access token from **SC.SocialObserver Auth Manager** before calling its protected endpoints.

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
				"ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverUsers_Development;uid={your_username};password=",
				"ConnectionStringSQLServer": "Data Source={your_instance}; Initial Catalog=dbSCSocialObserverUsers_Development; Integrated Security=False; User Id={your_username}; Password=; TrustServerCertificate=true",
				"ContextName": "SCSocialObserverAuthManagerContext",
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
		"Description": "<br>![SC.SocialObserver Auth Manager - Logo](/Image/01.png)",
		"DocumentName": "SC.SocialObserver Auth Manager - Web API",
		"GenerateExamples": true,
		"GenerateXmlObjects": true,
		"OpenApiSecurityScheme": {
			"Description": "JWT authorization header using the Bearer schema. Type 'Bearer' [space] and then your token in the text input below. Example: Bearer {token}",
			"Name": "Authorization"
		},
		"Title": "SC.SocialObserver Auth Manager - Development",
		"UseControllerSummaryAsTagDescription": true,
		"UseRouteNameAsOperationId": false,
		"UseXmlDocumentation": true
	}
}
```
### Default user settings
```
{
	"BaseUsersSettings": {
		"SupportUsers": [
		{
			"Application": {
			"Client": {
				"Name": "SC.SocialObserver"
			},
			"Name": "SC.SocialObserver"
		},
			"DisplayName": "SC.SocialObserver Master",
			"Email": "master@SC.SocialObserver.com",
			"PasswordHash": "",
			"UserName": "master@SC.SocialObserver.com"
		}]
	}
}
```

## Features

1. **Admin - Applications**:
> * <u>POST - /API/v1.0/Admin/Application</u>: _creates an application._
> * <u>GET - /API/v1.0/Admin/Application</u>: _lists applications._
> * <u>PUT - /API/v1.0/Admin/Application</u>: _updates an application._
> * <u>GET - /API/v1.0/Admin/Application/{id}</u>: _gets an application._
> * <u>DELETE - /API/v1.0/Admin/Application/{id}</u>: _deletes an application._

2. **Admin - Clients**:
> * <u>POST - /API/v1.0/Admin/Client</u>: _creates a client._
> * <u>GET - /API/v1.0/Admin/Client</u>: _lists clients._
> * <u>PUT - /API/v1.0/Admin/Client</u>: _updates a client._
> * <u>GET - /API/v1.0/Admin/Client/{id}</u>: _gets a client._
> * <u>DELETE - /API/v1.0/Admin/Client/{id}</u>: _deletes a client._

3. **Admin - Users**:
> * <u>POST - /API/v1.0/Admin/User</u>: _creates a user._
> * <u>GET - /API/v1.0/Admin/User</u>: _lists users._
> * <u>PUT - /API/v1.0/Admin/User</u>: _updates a user._
> * <u>GET - /API/v1.0/Admin/User/{id}</u>: _gets a user._
> * <u>DELETE - /API/v1.0/Admin/User/{id}</u>: _deletes a user._

4. **User - Account**:
> * <u>POST - /API/v1.0/User/Account/Login</u>: _signs in and returns an access token._

## Data structure - MySQL and MariaDB

1.	**Applications**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |ClientId|	No|	varchar(36)|	-|	MUL|
    |Name|	No|	varchar(150)|	-|	MUL|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(Applications) === FK_ClientId  ==> B(Clients)
    ```
---

2. **Clients**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Name|	No|	varchar(150)|	-|	UNI|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|

---

3. **Roles**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |Description|	No|	varchar(500)|	-|	-|
    |Name|	No|	varchar(100)|	-|	-|
    |NormalizedName|	No|	varchar(100)|	-|	UNI|
    |ConcurrencyStamp|	No|	varchar(500)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    
---

4. **RolesClaims**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |RoleId|	No|	varchar(36)|	-|	MUL|
    |ClaimType|	No|	varchar(50)|	-|	-|
    |ClaimValue|	No|	varchar(300)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(RolesClaims) === FK_RoleId  ==> B(Roles)
    ```

---

5. **Users**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |UserName|	No|	varchar(200)|	-|	-|
    |DisplayName|	No|	varchar(50)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |ApplicationId|	No|	varchar(36)|	-|	MUL|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    |NormalizedUserName|	Yes|	varchar(256)|	-|	UNI|
    |Email|	Yes|	varchar(256)|	-|	-|
    |NormalizedEmail|	Yes|	varchar(256)|	-|	UNI|
    |EmailConfirmed|	No|	tinyint(1)|	3|	-|
    |PasswordHash|	Yes|	longtext|	-|	-|
    |SecurityStamp|	Yes|	longtext|	-|	-|
    |ConcurrencyStamp|	Yes|	longtext|	-|	-|
    |PhoneNumber|	Yes|	longtext|	-|	-|
    |PhoneNumberConfirmed|	No|	tinyint(1)|	3|	-|
    |TwoFactorEnabled|	No|	tinyint(1)|	3|	-|
    |LockoutEnd|	Yes|	datetime(6)|	-|	-|
    |LockoutEnabled|	No|	tinyint(1)|	3|	-|
    |AccessFailedCount|	No|	int(11)|	10|	-|

---

6. **UsersClaims**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |UserId|	No|	varchar(36)|	-|	MUL|
    |ClaimType|	No|	varchar(50)|	-|	-|
    |ClaimValue|	No|	varchar(300)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersClaims) === FK_UserId  ==> B(Users)
    ```

---

7. **UsersLogins**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |UserId|	No|	varchar(36)|	-|	MUL|
    |LoginProvider|	No|	varchar(500)|	-|	-|
    |ProviderKey|	No|	varchar(500)|	-|	-|
    |ProviderDisplayName|	No|	varchar(500)|	-|	-|
    |Created|	No|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersLogins) === FK_UserId  ==> B(Users)
    ```

---

8. **UsersRoles**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	PRI|
    |UserId|	No|	varchar(36)|	-|	MUL|
    |RoleId|	No|	varchar(36)|	-|	MUL|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	-|
    |Modified|	Yes|	datetime(6)|	-|	-|
    |Removed|	Yes|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersRoles) === FK_UserId  ==> B(Users)
    A(UsersRoles) === FK_RoleId  ==> C(Roles)
    ```

---

9. **UsersTokens**

    |Name|Nullable|Type|Precision|Key|
    |--|--|--|--|--|
    |Id|	No|	varchar(36)|	-|	UNI|
    |UserId|	No|	varchar(36)|	-|	PRI|
    |LoginProvider|	No|	varchar(500)|	-|	-|
    |Name|	No|	varchar(500)|	-|	-|
    |Value|	No|	varchar(500)|	-|	-|
    |Status|	No|	int(11)|	10|	-|
    |Created|	No|	datetime(6)|	-|	PRI|
    ```mermaid
    graph LR
    A(UsersTokens) === FK_UserId  ==> B(Users)
    ```

---

## Local setup and execution

 1. **Requirements**

 - MariaDB 10.5.9, available from the [MariaDB download page](https://mariadb.org/download/?t=mariadb&p=mariadb&r=11.3.0).
 - .NET 8.0 SDK, available from the [.NET download page](https://dotnet.microsoft.com/en-us/download/dotnet).

 2. **Local settings**

 - Set `BaseContextSettings__ConnectionStrings__0__ConnectionStringMySQL` in the service process to the connection string for `dbSCSocialObserverUsers_Development`. See the [repository setup instructions](../../README.md#local-passwords-secrets-and-settings) for the connection string, JWT keys, and any other credentials this service requires.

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
		d-----         4/16/2025   4:45 PM                .github
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Application
		d-----         4/22/2025  11:57 AM                SC.SocialObserver.AuthManager.Data.Internal
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Domain
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Infrastructure
		d-----          5/5/2025  12:05 PM                SC.SocialObserver.AuthManager.Service
		d-----         4/16/2025   6:19 PM                SC.SocialObserver.BaseLibraries
		-a----         4/16/2025   4:45 PM            653 .gitignore
		-a----         4/17/2025  10:05 AM           4702 SC.SocialObserver.AuthManager.sln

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

		cd "SC.SocialObserver.AuthManager.Service"
		dotnet run --project "SC.SocialObserver.AuthManager.Service.csproj" --launch-profile "HTTP DEV"

	Open Swagger at <https://localhost:5002/swagger/index.html> to confirm that the application is running.
	Press `Ctrl+C` to stop the application.
