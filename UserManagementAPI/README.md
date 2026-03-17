# UserManagementAPI

A simple ASP.NET Core Web API for managing users, created for TechHive Solutions.

## Features

- CRUD operations for users (GET all, GET by ID, POST, PUT, DELETE)
- Model validation with Data Annotations
- Logging middleware that logs HTTP method, path, and response status
- Global exception handling middleware that returns JSON error response
- Swagger for API documentation

## Running the project

1. Install .NET 6 SDK from https://dotnet.microsoft.com/download
2. Navigate to the UserManagementAPI folder
3. Run `dotnet restore` to install dependencies
4. Run `dotnet run` to start the application

The API will be available at https://localhost:5001/swagger for testing.

## API Endpoints

- GET /api/users - Get all users
- GET /api/users/{id} - Get user by ID
- POST /api/users - Create a new user
- PUT /api/users/{id} - Update a user
- DELETE /api/users/{id} - Delete a user