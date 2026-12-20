# Social Observer - Sistema Web: SC.SocialObserver Analytics .NET API

![enter image description here](https://github.com/relatorio-brasil/sc-socialobserver-api-analytics/blob/dev/SC.SocialObserver.Analytics/SC.SocialObserver.Analytics.Service/wwwroot/Image/01.png)

**Serviço Web (API) de ferramentas de processamento de dados obtidos pelo SC.SocialObserver Scraper .NET API.**

> Repositório destinado aos serviços .NET de Processamento das informações obtidas pelo SC.SocialObserver Scraper, oriundas do sistema APIFY de aquisição de dados por scrapers.
> **Atualizar este arquivo com instruções importantes à equipe de desenvolvimento.**

# Requisitos técnicos do projeto

* .NET 8.0 LTS;
* Seguir estilo de código proposto pela Microsoft;
* Seguir padrões de arquitetura;
* Manter documentação XML do código.

## Autenticação
A autenticação de cada aplicação será realizada pela associação das informações: **Token de Acesso, Políticas de Autenticação e Autorização e Chaves de Assinatura**.
Para autenticar-se na aplicação SC.SocialObserver Analytics com Políticas de Autenticação e Autorização Configuradas, assim como as Chaves de Assinatura, é necessário possuir o Token de Acesso obtido diretamente do sistema **SC.SocialObserver Auth Manager**.

### Obtenção do Token de Autenticação:
> No presente momento, o sistema de autenticação SC.SocialObserver Auth Manager ainda não está em ambientes de Desenvolvimento, Homologação e/ou Produção. Portanto, deve ser executado localmente para permitir a obtenção do Token de Acesso.

* Local: http://localhost:5001/API/v1.0/User/Account/Login
* Método: POST;
* Header: Content-Type: application/json;
* Body: 
```
{
   "UserName":"{username}",
   "Password":""
}
```
* Response:
```
{
   "AccessToken": "",
   "Expires": "06/05/2025 11:59:21 -03:00"
}
```

## Configurações estáticas de ambientes
Diversas configurações estáticas são necessárias para o funcionamento correto da aplicação. Entre estas, estão: Autenticação e Autorização, Banco de Dados, CORS, Culture e Swagger.

### Configurações de segurança para o token JWT (JWKS)
O arquivo de configuração appsettings.{*environment*}.json deve conter, dentro do objeto *BaseAuthSettings*, o objeto:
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
### Configurações de segurança para as Políticas de Autorização
Visto que o controle completo dos perfis de autorização ainda não está em operação atualmente, as aplicações contam com todos os perfis que já foram apresentados/usados em algum momento. Portanto, o arquivo de configuração appsettings.{*environment*}.json deve conter, dentro do objeto *BaseAuthSettings*, o objeto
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
### Configurações de validação para a Autenticação dos tokens JWT
O objecto *BaseAuthSettings* deve conter o objeto:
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
### Configurações de Cross-Origin Resource Sharing - CORS
A configuração de CORS foi montada como provisionamento futuro. Ou seja, não é enforçada mas está disponível. Para que seja disponibilizada em código, o arquivo appsettings.{*environment*}.json deve conter o objeto:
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
### Configurações de bancos de dados
As configurações de bancos de dados ainda são locais, visto que os ambientes de Desenvolvimento, Homologação e/ou Produção ainda não estão disponíveis. A configuração suporta bancos MySQL e MSSQL Server. Para aplicá-las, o campo *DatabaseType* pode ser alterado de 0 (MySQL) para 1 (MSSQL). O arquivo appsettings.{*environment*}.json deve conter o objeto:
```
{
  "BaseContextSettings": {
	  "ConnectionStrings": [
	    {
	      "ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverAnalytics_Development;uid={seu_usuário};password=",
	      "ConnectionStringSQLServer": "Data Source={sua_instância}; Initial Catalog=dbSCSocialObserverAnalytics_Development; Integrated Security=False; User Id={seu_usuário}; Password=; TrustServerCertificate=true",
	      "ContextName": "SCSocialObserverAnalyticsContext",
	      "DatabaseType": 0
	    }
	  ]
	}
}
```
### Configurações de cultura
As configurações de cultura estabelecem quais as culturas suportadas pelos controladores da API. O arquivo appsettings.{*environment*}.json deve conter o objeto:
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
### Configurações de Swagger
O arquivo appsettings.{*environment*}.json deve conter o objeto:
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
### Configurações de conexão com o sistema SC.SocialObserver Scraper:
O arquivo appsettings.{*environment*}.json deve conter o objeto:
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

## Funcionalidades

1. **Admin - Common Structures**:
> * POST - <u>/API/v1.0/Admin/CommonStructure/ImportScrapers</u>: _importação dos Scrapers do sistema SC.SocialObserver Scraper;_
> * POST - <u>/API/v1.0/Admin/CommonStructure/ImportScraperRuns/{scraperId}</u>: _importação das Runs do sistema SC.SocialObserver Scraper para um dado Scraper;_
> * GET - <u>/API/v1.0/Admin/CommonStructure/ListScrapers</u>: _listagem dos Scrapers já importados;_
> * GET - <u>/API/v1.0/Admin/CommonStructure/ListScraperRuns/{scraperId}</u>: _listagem das Runs já importadas._

2. **Admin - Instagram Grouped Data**:
> * GET - <u>/API/v1.0/Admin/InstagramGroupedData/ImportInstagramProfilesData</u>: _importação e agrupamento dos dados de dataset de Instagram Profile Scraper Dataset disponíveis no SC.SocialObserver Scraper_;
> * POST - <u>/API/v1.0/Admin/InstagramGroupedData/ImportInstagramData</u>: _importação e agrupamento dos dados de dataset de Instagram Scraper Dataset disponíveis no SC.SocialObserver Scraper e filtrados pelos Instagram Profiles já importados pelo SC.SocialObserver Analytics_;
> * POST - <u>/API/v1.0/Admin/InstagramGroupedData</u>: _listagem dos dados de Instagram Grouped Data referentes aos datasets já importados e agrupados._

## Estrutura de dados - MySQL Maria DB

1.	**CommonScraperProcesses**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |Created|	Não|	varchar(33)|	-|	-|
    |Modified|	Sim|	varchar(33)|	-|	-|
    |Removed|	Sim|	varchar(33)|	-|	-|
    |Title|	Não|	varchar(100)|	-|	-|
    |Name|	Não|	varchar(100)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|

---

2. **InstagramGroupedData**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |FullName|	Sim|	varchar(150)|	-|	-|
    |ProfileName|	Não|	varchar(150)|	-|	-|
    |Followers|	Não|	int(11)|	10|	-|
    |Likes|	Não|	int(11)|	10|	-|
    |Comments|	Não|	int(11)|	10|	-|
    |Play|	Não|	int(11)|	10|	-|
    |Posts|	Não|	int(11)|	10|	-|
    |InputUrl|	Não|	varchar(300)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Timestamp|	Não|	varchar(33)|	-|	-|
    |Start|	Sim|	date|	-|	-|
    |End|	Sim|	date|	-|	-|
    |Created|	Não|	varchar(33)|	-|	-|
    |Modified|	Sim|	varchar(33)|	-|	-|
    |Removed|	Sim|	varchar(33)|	-|	-|
    |InstagramProfileRunId|	Não|	varchar(36)|	-|	MUL|
    |InstagramRunId|	Sim|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(InstagramGroupedData) === FK_InstagramProfileRunId  ==> B(ScraperRunProcesses)
    A(InstagramGroupedData) --- FK_InstagramRunId --> C(ScraperRunProcesses)
    ```
---

3. **InstagramIndexes**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |FullName|	Sim|	varchar(150)|	-|	-|
    |ProfileName|	Não|	varchar(150)|	-|	-|
    |InputUrl|	Não|	varchar(300)|	-|	-|
    |Followers|	Não|	int(11)|	10|	-|
    |Likes|	Não|	int(11)|	10|	-|
    |Comments|	Não|	int(11)|	10|	-|
    |Play|	Não|	int(11)|	10|	-|
    |Posts|	Não|	int(11)|	10|	-|
    |Timestamp|	Não|	varchar(33)|	-|	-|
    |Interval|	Não|	int(11)|	10|	-|
    |Eₐ|	Não|	decimal(20,10)|	20|	-|
    |TAₐ|	Não|	decimal(20,10)|	20|	-|
    |TF|	Não|	decimal(20,10)|	20|	-|
    |TFⁿ|	Não|	decimal(20,10)|	20|	-|
    |I|	Não|	decimal(20,10)|	20|	-|
    |SCSocialObserverᵖ|	Não|	decimal(20,10)|	20|	-|
    |Created|	Não|	varchar(33)|	-|	-|
    |Modified|	Sim|	varchar(33)|	-|	-|
    |Removed|	Sim|	varchar(33)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |InstagramGroupedDataId|	Não|	varchar(36)|	-|	MUL|
    ```mermaid
    graph LR
    A(InstagramIndexes) === FK_InstagramGroupedDataId  ==> B(InstagramGroupedData)
    ```
---
4. **ScraperRunProcesses**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |Created|	Não|	varchar(33)|	-|	-|
    |Modified|	Sim|	varchar(33)|	-|	-|
    |Removed|	Sim|	varchar(33)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Imported|	Não|	bit(1)|	1|	-|
    |Processed|	Não|	bit(1)|	1|	-|
    |Timestamp|	Não|	varchar(33)|	-|	-|
    |ScraperId|	Não|	varchar(36)|	-|	MUL|  
    ```mermaid
    graph LR
    A(ScraperRunProcesses) === FK_ScraperId  ==> B(CommonScraperProcesses)
    ```
## Ambiente local e execução

 1. **Requisitos**

 - Banco de dados - My SQL Maria DB v. 10.5.9 (pode ser obtido no link [Download Maria DB](https://mariadb.org/download/?t=mariadb&p=mariadb&r=11.3.0)), e
 - Runtime do .NET Core 8.0 instalado (pode ser obtido no link [Download do .NET](https://dotnet.microsoft.com/en-us/download/dotnet)).

 2. **Configurações locais**

	> No presente momento da aplicação, a única configuração local a ser
	> feita é a de conexão com o banco de dados local.
	
 - Navegue até o arquivo **appsettings.json**, abra-o com algum editor de texto e altere a propriedade **ContextSettings.ConnectionStrings[0].ConnectionString**, preenchendo seu valor com as suas credenciais locais de conexão ao seu banco de dados:
	```
	{
	  	"BaseContextSettings": {
			  "ConnectionStrings": [
				{
			      		"ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverAnalytics_Development;uid={seu_usuário};password=",
			      		"ConnectionStringSQLServer": "Data Source={sua_instância}; Initial Catalog=dbSCSocialObserverAnalytics_Development; Integrated Security=False; User Id={seu_usuário}; Password=; TrustServerCertificate=true",
			      		"ContextName": "SCSocialObserverAnalyticsContext",
			      		"DatabaseType": 0
			    	}
			]
		}
	}
	```
 3. **Execução local**

	>As instruções dadas são válidas para:
	> - Windows PowerShell;
	> - Developer PowerShell  for VS 2022 (dentro ou fora da IDE do VS 2022), e
	> - Windows Command Prompt,
	> 
	>e devem ser executas na ordem dada.

- Dentro do prompt de comando escolhido, execute o comando seguinte para verificar se o runtime do .NET está disponível:

		dotnet --info
		
	O resultado do comando deve iniciar com informações similares a:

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
  
- Dentro do prompt de comando escolhido, navegue até a pasta raiz do projeto, onde se localiza o arquivo de solução do mesmo `*.sln`. Após navegar, liste os itens presentes no diretório e verifique se está no local correto antes de continuar:

		cd {diretório raiz do projeto}
		dir
	
	O resultado da listagem (comando: `dir`) deverá exibir algo como:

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

- Para garantir que todas as dependências necessárias estão disponíveis, limpe o projeto e restaure as dependências, executando os 02 comandos seguintes:

	    dotnet clean
	    dotnet restore

- Após a execução destas operações, bastará certificar-se de que a aplicação está possível de ser compilada sem erros. Para isso, execute o comando:

		dotnet build

	O resultado deve exibir:

		Build succeeded.
			0 Warning(s)
			0 Error(s)

- Após a execução destas operações, restará executar a aplicação. Após o início da execução, o mesmo já estará disponível no endereço determinado no arquivo **launchSettings.json**. Para iniciar a aplicação, navegue até a pasta que contém o projeto de serviço de API `{*.Service.csproj}`. Nesta pasta, execute a aplicação passando o nome do arquivo de projeto como parâmetro/argumento. Considerando que ainda "estamos" na pasta raiz do projeto, siga os comandos:

		cd src\SC.SocialObserver.Analytics.Service
		dotnet run --project SC.SocialObserver.Analytics.Service.csproj
		
	Visite o endereço de execução da aplicação e certifique-se de que a mesma funciona como esperado:
	https://localhost:5002/swagger/index.html
	para encerrar a execução da aplicação, basta executar o comando `Ctrl+C` no prompt de comando usado.
