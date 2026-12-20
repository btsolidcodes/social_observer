# Social Observer - Sistemas Web: SC.SocialObserver - Postman Collections

![](https://upload.wikimedia.org/wikipedia/commons/c/c2/Postman_%28software%29.png)

**Arquivos de ambiente e coleções de Postman para testes das APIs SC.SocialObserver**

> Repositório destinado às coleções e ambientes do Postman usadas para testes das APIs SC.SocialObserver.
> **Atualizar este arquivo com instruções importantes à equipe de desenvolvimento.**

# Arquivos

* **SC.SocialObserver Analytics Development Environment.json**: ambiente contendo as variáveis relacionadas à API SC.SocialObserver Analytics;
* **SC.SocialObserver APIFY Development Environment.json**: ambiente contendo as variáveis relacionadas à API do APIFY;
* **SC.SocialObserver Auth Manager Development Environment.json**: ambiente contendo as variáveis relacionadas à API SC.SocialObserver Auth Manager;
* **SC.SocialObserver Dashboard Development Environment.json**: ambiente contendo as variáveis relacionadas à API SC.SocialObserver Dashboard;
* **SC.SocialObserver Scraper Development Environment.json**: ambiente contendo as variáveis relacionadas à API SC.SocialObserver Dashboard;
* **SC.SocialObserver Full Collection**: coleção contendo todas as requisições do APIFY, SC.SocialObserver Scraper, SC.SocialObserver Analytics, SC.SocialObserver Dashboard e SC.SocialObserver Auth Manager.

## Configuração Inicial
1. Realizar o download do repositório do Postman;
2. Realizar o download e a instalação do [Postman](https://www.postman.com/downloads/);
3. 4. Criar um novo _workspace_;
4. No novo _workspace_, na seção de ambientes (_Environments_), importar os arquivos de ambientes (_Environment_) do repositório Postman;
5. No novo _workspace_, na seção de coleções (_Collections_), importar o arquivo de coleção (_Collection_) do repositório Postman.

## Utilização
>1. **APIFY**: a configuração de autenticação já está feita. Para enviar requisições, basta comandar o _Send_ de cada rota;
>2. **Coleções SC.SocialObserver**: a configuração de autenticação está feita nas requisições Account → Login. Basta executar o comando _Send_ e, ao receber o resultado, o _scritp post-request_ realizará a configuração da variável de coleção _AccessToken_. Após isto, basta comandar _Send_ nas outras rotas e a requisição será enviada.

## Uso da collection APIFY
1. **Actors**: liste todos os atores da conta. Um _post-request script_ configurará a variável _ActorId_;
2. **Runs**: liste todas as execuções de um Ator. Um _post-request script_ configurará a variável _DatasetId_;
3. **Storage**: liste todos os items de um Dataset.

## Uso da collection Scraper
1. **Scraper**:
	* Liste os Scrapers disponíveis da APIFY → List from APIFY;
	* Com os Scrapers listados, crie os Scrapers no SC.SocialObserver Scraper → Create;
	* Liste os Scrapers registrados. No _post-request script_, selecione o índice (index) de qual item deseja configurar nas variáveis do Postman:
		```
		const httpStatusCode = pm.response.code;
		const itemIndex =  1;
		```
2. **Scraper Run**:
	* Liste as Runs disponíveis na APIFY para o Scraper selecionado em 1.3. → List from APIFY;
	* Com as Runs listadas, crie as Runs no SC.SocialObserver Scraper → Create;
	* Faça este processo para as Runs do Instagram Profile Scraper e do Instagram Scraper.
	
3. **Instagram Profile Dataset**:
	* Importe todos os Datasets disponíveis → Import All.

4. **Instagram Dataset**:
	* Importe todos os Dadasets disponíveis → Import All.

## Uso da collection Analytics
1. **Common Structure**:
	* Importe todos os Scrapers disponíveis no SC.SocialObserver Scraper → Import Scrapers;
	* Liste os Scrapers importados. No _post-request script_, selecione o índice (index) de qual item deseja configurar nas variáveis do Postman:
		```
		const httpStatusCode = pm.response.code;
		const itemIndex =  1;
		```
	* Importe todas as Runs disponíveis no SC.SocialObserver Scraper para o scraper selecionado em 1.3. → Import Runs;
	* Faça este processo para todos os Scrapers importados em 1.1.

2. **Instagram Grouped Data**:
	* Importe todos os dados de Instagram Profile Data disponíveis no SC.SocialObserver Scraper → Import Profiles' Data;
	* Importe todos os dados de Instagram Data disponíveis no SC.SocialObserver Scraper → Import Data.

3. **Instagram Index**:
	* Processe os dados de Datasets e gere os índices para uma Data de dados importados → Process By Date.

## Uso da collection Dashboard
1. **Import**:
	* Importe todos os dados de Instagram já processados do SC.SocialObserver Analytics → Import Instagram Processed Data.
2. **Instagram Processed Data**:
	* Liste todos os dados de Instagram já processados e importados →  List.
