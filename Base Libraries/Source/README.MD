# Social Observer - Biblioteca de Classes: SC.SocialObserver Base Libraries .NET

![](https://github.com/relatorio-brasil/sc-socialobserver-auth-manager/blob/dev/SC.SocialObserver.AuthManager.Service/wwwroot/Image/01.png)

**Biblioteca de Classes de suporte àos sistemas de backend do SC.SocialObserver.**

> Repositório destinado às classes de suporte aos projetos de backend do SC.SocialObserver.
> **Atualizar este arquivo com instruções importantes à equipe de desenvolvimento.**

# Requisitos técnicos do projeto

* .NET 8.0 LTS;
* Seguir estilo de código proposto pela Microsoft;
* Seguir padrões de arquitetura;
* Manter documentação XML do código.

## Estrutura:
1. Service;
2. Application;
3. Domain;
4. Data.Internal;
5. Data.External;
6. Infrastructure.

---
### Service
> Projeto para suporte das camadas Service das APIs de backend do SC.SocialObserver.

* **Extension**: _namespace_ para as classes de extensão e configuração dos comportamentos da APIs;
* **Filter**: _namespace_ para as classes de filtro e configuração dos comportamentos de entrada e saída da APIs;
* **Utils**: _namespace_ para as classes de utilitários comuns às APIs.
---
### Application
> Projeto para suporte das camadas Application das APIs de backend do SC.SocialObserver.

* **Properties**: diretório para registro de recursos comuns às APIs;
* **Model**: _namespace_ para as classes de modelo comuns às APIs;
* **Settings**:  _namespace_ para as classes de configurações estáticas das APIs;
* **Utils**: _namespace_ para as classes de utilitários comuns às APIs;
* **Validator**: _namespace_ para as classes de validação comuns às APIs.
---
### Domain
> Projeto para suporte das camadas Domain das APIs de backend do SC.SocialObserver.

* **Entity**: _namespace_ para as classes de entidades comuns às APIs;
* **Enumerator**: _namespace_ para as classes de enumeradores comuns às APIs;
* **Interface**: _namespace_ para as interfaces de _Domain_ comuns às APIs.
---
### Data.Internal
> Projeto para suporte das camadas Data.Internal das APIs de backend do SC.SocialObserver.

* **Properties**: diretório para registro de recursos comuns às APIs;
* **Repository**: _namespace_ para as classes de Dados Internos comuns às APIs;
* **Settings**: _namespace_ para as classes de configurações estáticas das APIs.
---
### Data.External
> Projeto para suporte das camadas Data.External das APIs de backend do SC.SocialObserver.

* **Client**: _namespace_ para as classes de _HTTP Client_ comuns às APIs.
---
### Infrastructure
> Projeto para suporte das camadas Infrastructure das APIs de backend do SC.SocialObserver.

* **Common**: _namespace_ para classes de infrastrutura comuns a todas as camadas das APIs;
* **Initialization**: _namespace_ para classes de infrastrutura de inicialização de processos das APIs;
* **IoC**: _namespace_ para classes de infrastrutura de registro de inversão de controle das APIs.


## Ambiente local e compilação

 1. **Compilação local**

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

- Para garantir que todas as dependências necessárias estão disponíveis, limpe o projeto e restaure as dependências, executando os 02 comandos seguintes:

	    dotnet clean
	    dotnet restore

- Após a execução destas operações, bastará certificar-se de que a aplicação está possível de ser compilada sem erros. Para isso, execute o comando:

		dotnet build

	O resultado deve exibir:

		Build succeeded.
			0 Warning(s)
			0 Error(s)
