# User Management API

## Description
This is a RESTful API for managing users, built with C# and ASP.NET Core Web API. The API supports CRUD operations for users, password security, input validation, and Swagger integration for API documentation.

## System Requirements
- .NET SDK 8.0
- SQL Server or SQLite

## Installation
1. Clone the repository:
   ```bash
   git clone <repository-url>
   ```

2. Navigate to the project directory:
   ```bash
   cd UserManagement
   ```

3. Restore the required packages:
   ```bash
   dotnet restore
   ```

4. Configure the database connection string in `appsettings.json` or `appsettings.Development.json`:
   ```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=UserManagement;Trusted_Connection=True;"
   }
   ```

5. Run migrations to create the database:
   ```bash
   dotnet ef database update
   ```

## Running the Project
1. Start the application:
   ```bash
   dotnet run
   ```

2. Open your browser and navigate to Swagger UI:
   ```
   http://localhost:5000/swagger
   ```

## Features
- Create a new user (POST /api/users)
- Retrieve all users (GET /api/users)
- Retrieve user details by ID (GET /api/users/{id})
- Update user information (PUT /api/users/{id})
- Delete a user (DELETE /api/users/{id})

## Notes
- Passwords are hashed before being stored in the database.
- Emails must be unique.
- The API returns appropriate HTTP status codes for errors.

## Swagger Integration
Swagger UI is integrated for testing the API. Access it at `http://localhost:5000/swagger` after starting the application.

## Generating .gitignore
To generate a `.gitignore` file for the .NET project, run the following command:
```bash
dotnet new gitignore
```