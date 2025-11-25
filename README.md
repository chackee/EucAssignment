### **Prerequsities**
* Visual Studio 2026
* MSSQL

### To run EUC.Assignment.Server
* Before running the server, please add connection string to appsettings.json
* Run SQL migrations

### To run end to end tests
* Playwright needs to be installed first.
* Playwright installation script is located here: ..\EucAssignment\EUC.Assignment.Tests\bin\Debug\net9.0\playwright.ps1
* Run this command in net9.0 directory: playwright.ps1 install
* End to end test is set to run server with InMemory database. If you want to save the form input to real database, run the server host via http profile instead of test.
