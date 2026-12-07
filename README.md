# Rivile to SQL Server Data Transfer Console Application

A C#/.NET Core console application that integrates with the Rivile API to retrieve business data and transfer it into Microsoft SQL Server databases.

The application automates data extraction from multiple Rivile API views and lists, processes the returned JSON responses, and loads the resulting records into designated SQL Server tables for two separate datasets: KLP and VLN.

## Overview

This application provides a structured data transfer process between the Rivile API and SQL Server.

It retrieves data through HTTP requests, deserializes JSON responses into strongly typed C# models, and uses ADO.NET `DataTable` objects and SQL Server `SqlBulkCopy` to transfer records efficiently.

Before starting the transfer, the application clears the existing records from the configured destination tables and then reloads them with data retrieved from the API.

## Key Features

- **Rivile API Integration:** Communicates with the Rivile API through HTTP POST requests using JSON payloads and API-key authentication.
- **Paginated Data Retrieval:** Retrieves records from multiple API views and lists using page-based requests.
- **JSON Deserialization:** Uses Newtonsoft.Json to convert API responses into strongly typed C# objects.
- **Flexible JSON Handling:** Includes a custom JSON converter to support API responses where a collection may be returned as either a single object or an array.
- **SQL Server Integration:** Uses ADO.NET and SQL Server connections to manage destination data.
- **Bulk Data Transfer:** Uses `SqlBulkCopy` to load records into SQL Server tables.
- **Multiple Dataset Support:** Maintains separate transfer operations and destination tables for KLP and VLN datasets.
- **Configurable Database Connection:** Reads the SQL Server connection string from `appsettings.json`.

## Technology Stack

| Component | Technology |
|---|---|
| Language | C# |
| Framework | .NET Core 3.1 |
| Application Type | Console Application |
| API Communication | HttpClient |
| Data Format | JSON |
| JSON Processing | Newtonsoft.Json 13.0.1 |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET, System.Data.SqlClient |
| Bulk Transfer | SqlBulkCopy |
| Configuration | Microsoft.Extensions.Configuration |

## Data Transfer Workflow

1. Load the SQL Server connection string from `appsettings.json`.
2. Establish a connection to the destination SQL Server database.
3. Clear the existing records from the designated KLP and VLN destination tables.
4. Send authenticated requests to the Rivile API.
5. Retrieve data from the configured API views and lists, including paginated responses.
6. Deserialize the JSON responses into corresponding C# model collections.
7. Map the retrieved records into `DataTable` objects.
8. Transfer the data into the appropriate SQL Server tables using `SqlBulkCopy`.
9. Complete the transfer operations and display a completion message in the console.

## Data Entities

The application contains transfer routines for the following data entities:

| Entity | Description |
|---|---|
| I44_SKOL | Accounting-related records |
| N08_KLIJ | Client records |
| N07_IMON | Company records |
| T02_DKS | Document-related records |
| I03_DKD | Document-related records |
| I02_DKH | Document-related records |
| I06_PARH | Data entity represented by the corresponding API model |
| I07_PARD | Data entity represented by the corresponding API model |
| A20_PA | Data entity represented by the corresponding API model |
| A06_TAB | Data entity represented by the corresponding API model |
| N01_ACCT | Account-related records |
| I17_VPRO | Data entity represented by the corresponding API model |
| N17_PROD | Product records |
| T03_SDOK | Document-related records |
| I04_ATH | Data entity retrieved through the Rivile API list endpoint |
| I05_ATD | Data entity retrieved through the Rivile API list endpoint |

Separate destination tables are maintained under the `syncklp` and `syncvln` schemas.

## Project Structure

The main project is organized around the following components:

```text
DataTransferConsoleAppDotnetCore/
│
├── Common/
│   ├── Data model classes
│   └── Collection model classes
│
├── Utility/
│   └── SingleValueArrayConverter.cs
│
├── Program.cs
├── appsettings.json
└── DataTransferConsoleAppDotnetCore.csproj
```

The model classes represent the data structures returned by the Rivile API. The collection classes hold paginated API results, while the utility converter handles JSON responses that may contain either a single object or an array.

## Prerequisites

- Windows or another supported .NET runtime environment
- .NET SDK compatible with the project target framework
- Microsoft SQL Server
- Access to the Rivile API
- Valid Rivile API credentials
- A configured SQL Server database with the required destination schemas and tables

**Note:** The project currently targets .NET Core 3.1, which is out of support. For a new deployment, consider upgrading to a supported .NET version and validating compatibility before running the application.

## Configuration

The application reads the destination SQL Server connection string using the `Default` connection-string key in `appsettings.json`.

Example configuration:

```json
{
  "ConnectionStrings": {
    "Default": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

Replace the placeholder values with the appropriate database connection details.

Rivile API credentials should also be moved out of the source code and stored securely, for example through environment variables or a secrets-management solution.

Do not commit actual API keys, database passwords, or other sensitive credentials to the repository.

## Build and Run

Clone the repository:

```bash
git clone https://github.com/sumuongit/rivile-sql-server-data-transfer.git
```

Navigate to the project directory:

```bash
cd rivile-sql-server-data-transfer/DataTransferConsoleAppDotnetCore
```

Restore NuGet packages:

```bash
dotnet restore
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Ensure that the configuration file is available and that the database and API credentials are correctly configured before execution.

## Important Operational Considerations

- The application clears existing records from its destination tables before starting the data transfer.
- Ensure that the destination database is backed up and that the configured tables are correct before execution.
- The SQL Server account requires appropriate permissions to delete and insert records.
- The API account must have access to the required Rivile views and lists.
- The transfer should be tested in a development or staging environment before production use.
- API credentials and database connection details must be kept outside the source code.

## Purpose

The application was developed to automate the transfer of business data from the Rivile system into SQL Server, reducing the need for manual data extraction and loading while maintaining separate datasets for the KLP and VLN environments.
