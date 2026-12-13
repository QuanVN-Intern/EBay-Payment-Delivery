# Module 4

Empty .NET 8 solution for payment and shipping. Business code is not in this commit.

## Build

From this folder:

```
dotnet build Module4.sln
dotnet test Module4.sln
```

`global.json` pins SDK 8.0.422 and rolls forward to the latest 8.0 feature band.

## Database

Run the two SQL scripts in order, on the same SQL Server instance. Do not edit them.

1. `../clone_ebay_sqlserver_schema.sql` creates `CloneEbayDB`.
2. `module4_migration.sql` changes `CloneEbayDB` (it starts with `USE CloneEbayDB`). Run it only after step 1. It is not stored in this repository.

Example with `sqlcmd` (change the server name if yours is not `.\SQLEXPRESS`):

```
sqlcmd -S .\SQLEXPRESS -E -i ..\clone_ebay_sqlserver_schema.sql
sqlcmd -S .\SQLEXPRESS -E -i <path-to>\module4_migration.sql
```

## Connection string

The API reads `ConnectionStrings:Default` from user secrets. Initialize the secret store once, then set the string:

```
dotnet user-secrets init --project src/Module4.Api
dotnet user-secrets set "ConnectionStrings:Default" "<string>" --project src/Module4.Api
```

Example value (local trusted connection, not a committed secret):

`Server=.\SQLEXPRESS;Database=CloneEbayDB;Trusted_Connection=True;TrustServerCertificate=True;`

`dotnet user-secrets init --project src/Module4.Api` has already been run for this skeleton.
