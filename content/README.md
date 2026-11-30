# SDApp

## End-to-end tests

The tests in `tests/SDApp.EndToEndTests` run the app and drive it in a browser with [Playwright](https://playwright.dev/dotnet/).

Before running them for the first time, build the project and install the browsers with the following commands from the root directory (the install script needs [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell)):

```shell
dotnet build tests/SDApp.EndToEndTests
pwsh tests/SDApp.EndToEndTests/bin/Debug/net10.0/playwright.ps1 install
```

Run the install command again after updating the `Microsoft.Playwright.Xunit.v3` package.

## Database migrations

Ensure you have the Entity Framework Core tools installed. You can install them using the following command from the root directory:

```shell
dotnet tool restore
```

### Add a migration

From the root directory, run the following command:

```shell
dotnet ef migrations add <MigrationName> -p src/SDApp.Web
```

### Update the database

From the root directory, run the following command:

```shell
dotnet ef database update -p src/SDApp.Web
```