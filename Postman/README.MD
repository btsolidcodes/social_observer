# Social Observer - Web Systems: SC.SocialObserver Postman Collections

![Postman](https://upload.wikimedia.org/wikipedia/commons/c/c2/Postman_%28software%29.png)

**Postman environments and collections for testing the SC.SocialObserver APIs.**

> This repository contains the Postman collections and environments used to test the SC.SocialObserver APIs.
> **Keep this file up to date with the instructions the development team needs.**

# Files

* **SC.SocialObserver Analytics Development Environment.json** contains variables for the SC.SocialObserver Analytics API.
* **SC.SocialObserver APIFY Development Environment.json** contains variables for the Apify API.
* **SC.SocialObserver Auth Manager Development Environment.json** contains variables for the SC.SocialObserver Auth Manager API.
* **SC.SocialObserver Dashboard Development Environment.json** contains variables for the SC.SocialObserver Dashboard API.
* **SC.SocialObserver Scraper Development Environment.json** contains variables for the SC.SocialObserver Scraper API.
* **SC.SocialObserver Full Collection.json** contains requests for Apify and the Scraper, Analytics, Dashboard, and Auth Manager APIs.

## Initial setup
1. Clone or download the Social Observer repository.
2. Download and install [Postman](https://www.postman.com/downloads/).
3. Create a new _workspace_.
4. In the new workspace, open _Environments_ and import the environment files from the `Postman` folder.
5. Open _Collections_ and import `SC.SocialObserver Full Collection.json` from the same folder.

## Usage
> 1. **Apify**. Select the Apify environment and set `AccessToken` to your Apify API token. Select _Send_ to run a request.
> 2. **SC.SocialObserver**. Select the environment for the API you are testing and set `MasterUser` and `MasterPassword`. Run **Account → Login** for that API. On success, the post-response script saves `AccessToken` in the active environment for subsequent requests.

## Using the Apify collection
1. **Actors** lists all actors for the account. A post-response script sets _ActorId_.
2. **Runs** lists all runs for the selected actor. A post-response script sets _RunId_ and _DatasetId_.
3. **Storage** lists all items in a dataset.

## Using the Scraper collection
1. **Scraper**:
	* Run **List from APIFY** to list the available Apify scrapers.
	* Run **Create** to create the listed scrapers in SC.SocialObserver Scraper.
	* List the registered scrapers and set `itemIndex` in the post-response script to choose which scraper to store in the Postman variables.
		```
		const httpStatusCode = pm.response.code;
		const itemIndex = 1;
		```
2. **Scraper Run**:
	* Run **List from APIFY** for the scraper selected in the **Scraper** step.
	* Run **Create** to create the listed runs in SC.SocialObserver Scraper.
	* Repeat for runs from the Instagram Profile Scraper and Instagram Scraper.
	
3. **Instagram Profile Dataset**:
	* Run **Import All** to import all available datasets.

4. **Instagram Dataset**:
	* Run **Import All** to import all available datasets.

## Using the Analytics collection
1. **Common Structure**:
	* Run **Import Scrapers** to import all scrapers available in SC.SocialObserver Scraper.
	* List the imported scrapers and set `itemIndex` in the post-response script to choose which scraper to store in the Postman variables.
		```
		const httpStatusCode = pm.response.code;
		const itemIndex = 1;
		```
	* Run **Import Scraper Runs** for the selected scraper.
	* Repeat for each imported scraper.

2. **Instagram Grouped Data**:
	* Run **Import Profiles' Data** to import all Instagram profile data available in SC.SocialObserver Scraper.
	* Run **Import Data** to import all Instagram data available in SC.SocialObserver Scraper.

3. **Instagram Index**:
	* Run **Process By Date** to process the datasets and calculate indexes for the selected date.

## Using the Dashboard collection
1. **Import**:
	* Run **Import Instagram Processed Data** to import processed Instagram data from SC.SocialObserver Analytics.
2. **Instagram Processed Data**:
	* Run **List** to list all imported and processed Instagram data.
