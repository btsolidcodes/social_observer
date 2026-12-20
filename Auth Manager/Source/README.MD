# Social Observer - Sistema Web: SC.SocialObserver Auth Manager .NET API

![](https://github.com/relatorio-brasil/sc-socialobserver-auth-manager/blob/dev/SC.SocialObserver.AuthManager.Service/wwwroot/Image/01.png)

**Serviço Web (API) de ferramentas gestão de usuários e de acesso .NET API.**

> Repositório destinado aos serviços .NET de gestão de usuários, aplicações, clientes e acesso.
> **Atualizar este arquivo com instruções importantes à equipe de desenvolvimento.**

# Requisitos técnicos do projeto

* .NET 8.0 LTS;
* Seguir estilo de código proposto pela Microsoft;
* Seguir padrões de arquitetura;
* Manter documentação XML do código.

## Autenticação
A autenticação de cada aplicação será realizada pela associação das informações: **Token de Acesso, Políticas de Autenticação e Autorização e Chaves de Assinatura**.
Para autenticar-se na aplicação SC.SocialObserver Auth Manager com Políticas de Autenticação e Autorização Configuradas, assim como as Chaves de Assinatura, é necessário obter o Token de Acesso no próprio sistema **SC.SocialObserver Auth Manager**.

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
				"ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverUsers_Development;uid={seu_usuário};password=",
				"ConnectionStringSQLServer": "Data Source={sua_instância}; Initial Catalog=dbSCSocialObserverUsers_Development; Integrated Security=False; User Id={seu_usuário}; Password=; TrustServerCertificate=true",
				"ContextName": "SCSocialObserverAuthManagerContext",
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
### Configurações de usuário base:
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

## Funcionalidades

1. **Admin - Applications**:
> * <u>POST - /API/v1.0/Admin/Application</u>: _criação de uma Aplicação;_
> * <u>GET - /API/v1.0/Admin/Application</u>: _listagem de Aplicações;_
> * <u>PUT - /API/v1.0/Admin/Application</u>: _edição de uma Aplicação;_
> * <u>GET - /API/v1.0/Admin/Application/{id}</u>: _obtenção de uma Aplicação;_
> * <u>DELETE - /API/v1.0/Admin/Application/{id}</u>: _exclusão de uma Aplicação._

2. **Admin - Clients**:
> * <u>POST - /API/v1.0/Admin/Client</u>: _criação de um Cliente;_
> * <u>GET - /API/v1.0/Admin/Client</u>: _listagem de Clientes;_
> * <u>PUT - /API/v1.0/Admin/Client</u>: _edição de um Cliente;_
> * <u>GET - /API/v1.0/Admin/Client/{id}</u>: _obtenção de um Cliente;_
> * <u>DELETE - /API/v1.0/Admin/Client/{id}</u>: _exclusão de um Cliente._

3. **Admin - Users**:
> * <u>POST - /API/v1.0/Admin/User</u>: _criação de um Usuário;_
> * <u>GET - /API/v1.0/Admin/User</u>: _listagem de Usuário;_
> * <u>PUT - /API/v1.0/Admin/User</u>: _edição de um Usuário;_
> * <u>GET - /API/v1.0/Admin/User/{id}</u>: _obtenção de um Usuário;_
> * <u>DELETE - /API/v1.0/Admin/User/{id}</u>: _exclusão de um Usuário._

4. **User - Account**:
> * <u>POST - /API/v1.0/User/Account/Login</u>: _obtenção do Token de Autenticação - Login._

## Estrutura de dados - MySQL Maria DB

1.	**Applications**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |ClientId|	Não|	varchar(36)|	-|	MUL|
    |Name|	Não|	varchar(150)|	-|	MUL|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(Applications) === FK_ClientId  ==> B(Clients)
    ```
---

2. **Clients**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |Name|	Não|	varchar(150)|	-|	UNI|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|

---

3. **Roles**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |Description|	Não|	varchar(500)|	-|	-|
    |Name|	Não|	varchar(100)|	-|	-|
    |NormalizedName|	Não|	varchar(100)|	-|	UNI|
    |ConcurrencyStamp|	Não|	varchar(500)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    
---

4. **RolesClaims**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |RoleId|	Não|	varchar(36)|	-|	MUL|
    |ClaimType|	Não|	varchar(50)|	-|	-|
    |ClaimValue|	Não|	varchar(300)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(RolesClaims) === FK_RoleId  ==> B(Roles)
    ```

---

5. **Users**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |UserName|	Não|	varchar(200)|	-|	-|
    |DisplayName|	Não|	varchar(50)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |ApplicationId|	Não|	varchar(36)|	-|	MUL|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    |NormalizedUserName|	Sim|	varchar(256)|	-|	UNI|
    |Email|	Sim|	varchar(256)|	-|	-|
    |NormalizedEmail|	Sim|	varchar(256)|	-|	UNI|
    |EmailConfirmed|	Não|	tinyint(1)|	3|	-|
    |PasswordHash|	Sim|	longtext|	-|	-|
    |SecurityStamp|	Sim|	longtext|	-|	-|
    |ConcurrencyStamp|	Sim|	longtext|	-|	-|
    |PhoneNumber|	Sim|	longtext|	-|	-|
    |PhoneNumberConfirmed|	Não|	tinyint(1)|	3|	-|
    |TwoFactorEnabled|	Não|	tinyint(1)|	3|	-|
    |LockoutEnd|	Sim|	datetime(6)|	-|	-|
    |LockoutEnabled|	Não|	tinyint(1)|	3|	-|
    |AccessFailedCount|	Não|	int(11)|	10|	-|

---

6. **UsersClaims**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |UserId|	Não|	varchar(36)|	-|	MUL|
    |ClaimType|	Não|	varchar(50)|	-|	-|
    |ClaimValue|	Não|	varchar(300)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersClaims) === FK_UserId  ==> B(Users)
    ```

---

7. **UsersLogins**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |UserId|	Não|	varchar(36)|	-|	MUL|
    |LoginProvider|	Não|	varchar(500)|	-|	-|
    |ProviderKey|	Não|	varchar(500)|	-|	-|
    |ProviderDisplayName|	Não|	varchar(500)|	-|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersLogins) === FK_UserId  ==> B(Users)
    ```

---

8. **UsersRoles**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	PRI|
    |UserId|	Não|	varchar(36)|	-|	MUL|
    |RoleId|	Não|	varchar(36)|	-|	MUL|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	-|
    |Modified|	Sim|	datetime(6)|	-|	-|
    |Removed|	Sim|	datetime(6)|	-|	-|
    ```mermaid
    graph LR
    A(UsersRoles) === FK_UserId  ==> B(Users)
    A(UsersRoles) === FK_RoleId  ==> C(Roles)
    ```

---

9. **UsersTokens**

    |Nome|Anulável|Tipo|Precisão|Chave|
    |--|--|--|--|--|
    |Id|	Não|	varchar(36)|	-|	UNI|
    |UserId|	Não|	varchar(36)|	-|	PRI|
    |LoginProvider|	Não|	varchar(500)|	-|	-|
    |Name|	Não|	varchar(500)|	-|	-|
    |Value|	Não|	varchar(500)|	-|	-|
    |Status|	Não|	int(11)|	10|	-|
    |Created|	Não|	datetime(6)|	-|	PRI|
    ```mermaid
    graph LR
    A(UsersTokens) === FK_UserId  ==> B(Users)
    ```

---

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
				"ConnectionStringMySQL": "server=127.0.0.1;port=3306;database=dbSCSocialObserverScraper_Development;uid={seu_usuário};password=",
				"ConnectionStringSQLServer": "Data Source={sua_instância}; Initial Catalog=dbSCSocialObserverScraper_Development; Integrated Security=False; User Id={seu_usuário}; Password=; TrustServerCertificate=true",
				"ContextName": "SCSocialObserverScraperContext",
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
		d-----         4/16/2025   4:45 PM                .github
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Application
		d-----         4/22/2025  11:57 AM                SC.SocialObserver.AuthManager.Data.Internal
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Domain
		d-----         4/16/2025   4:45 PM                SC.SocialObserver.AuthManager.Infrastructure
		d-----          5/5/2025  12:05 PM                SC.SocialObserver.AuthManager.Service
		d-----         4/16/2025   6:19 PM                SC.SocialObserver.BaseLibraries
		-a----         4/16/2025   4:45 PM            653 .gitignore
		-a----         4/17/2025  10:05 AM           4702 SC.SocialObserver.AuthManager.sln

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
