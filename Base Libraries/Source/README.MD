# Social Observer - Class Library: SC.SocialObserver Base Libraries .NET

![Social Observer](https://github.com/relatorio-brasil/sc-socialobserver-auth-manager/blob/dev/SC.SocialObserver.AuthManager.Service/wwwroot/Image/01.png)

**Class libraries that support the SC.SocialObserver backend systems.**

> This repository contains shared classes for the SC.SocialObserver backend projects.
> **Keep this file up to date with the instructions the development team needs.**

# Technical requirements

* .NET 8.0 LTS.
* Follow Microsoft's coding style.
* Follow the project's architectural conventions.
* Maintain XML documentation for the code.

## Structure
1. Service
2. Application
3. Domain
4. Data.Internal
5. Data.External
6. Infrastructure

---
### Service
> Supports the Service layers of the SC.SocialObserver backend APIs.

* **Extension** contains extension classes that configure API behavior.
* **Filter** contains filters for incoming requests and outgoing responses.
* **Utils** contains utilities shared by the APIs.
---
### Application
> Supports the Application layers of the SC.SocialObserver backend APIs.

* **Properties** contains resources shared by the APIs.
* **Model** contains models shared by the APIs.
* **Settings** contains classes for static API configuration.
* **Utils** contains utilities shared by the APIs.
* **Validator** contains validators shared by the APIs.
---
### Domain
> Supports the Domain layers of the SC.SocialObserver backend APIs.

* **Entity** contains entity classes shared by the APIs.
* **Enumerator** contains enumerations shared by the APIs.
* **Interface** contains domain interfaces shared by the APIs.
---
### Data.Internal
> Supports the Data.Internal layers of the SC.SocialObserver backend APIs.

* **Properties** contains resources shared by the APIs.
* **Repository** contains internal data access classes shared by the APIs.
* **Settings** contains classes for static API configuration.
---
### Data.External
> Supports the Data.External layers of the SC.SocialObserver backend APIs.

* **Client** contains HTTP client classes shared by the APIs.
---
### Infrastructure
> Supports the Infrastructure layers of the SC.SocialObserver backend APIs.

* **Common** contains infrastructure classes shared across API layers.
* **Initialization** contains classes that initialize processes used by the APIs.
* **IoC** contains classes that register API dependencies using inversion of control.


## Local setup and build

 1. **Building locally**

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
		d-----         4/16/2025   4:40 PM                DLLs
		d-----         4/24/2025   2:20 PM                SC.SocialObserver.BaseLibraries.Application
		d-----         4/24/2025   2:20 PM                SC.SocialObserver.BaseLibraries.Data.External
		d-----         4/24/2025   2:20 PM                SC.SocialObserver.BaseLibraries.Data.Internal
		d-----         4/30/2025  12:14 PM                SC.SocialObserver.BaseLibraries.Domain
		d-----         4/24/2025   2:20 PM                SC.SocialObserver.BaseLibraries.Infrastructure
		d-----         4/16/2025   4:40 PM                SC.SocialObserver.BaseLibraries.Service
		-a----         4/16/2025   4:40 PM            762 .gitignore
		-a----          5/2/2025   9:22 AM           5585 SC.SocialObserver.BaseLibraries.sln
		-a----          5/7/2025   6:56 PM           5051 README.MD

- Clean the solution and restore its dependencies.

	    dotnet clean
	    dotnet restore

- Build the solution.

		dotnet build

	A successful build reports `Build succeeded.` and lists the number of warnings and errors.

		Build succeeded.
			0 Warning(s)
			0 Error(s)
