# Product Management System API

## Overview

This project is a RESTful Web API built using ASP.NET Core following Clean Architecture principles.

## Features

* Product CRUD Operations
* JWT Authentication
* Refresh Token Strategy
* Global Exception Handling
* FluentValidation
* Serilog Logging
* Swagger Documentation
* Unit and Integration Testing

## Architecture

* API Layer
* Application Layer
* Domain Layer
* Infrastructure Layer

## Technologies Used

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* FluentValidation
* Serilog
* Swagger/OpenAPI
* xUnit
* Moq
* Docker

## Setup Instructions

1. Clone the repository.

2. Update the connection string in appsettings.json.

3. Apply migrations:

dotnet ef database update

4. Run the application:

dotnet run

## Swagger URL

https://localhost:7251/swagger

## API Endpoints

POST /api/Auth/login

POST /api/Auth/refresh-token

GET /api/Products

GET /api/Products/{id}

POST /api/Products

PUT /api/Products/{id}

DELETE /api/Products/{id}

## Testing

Run tests using Visual Studio Test Explorer.

## Docker

Build Docker Image:

docker build -t productmanagementapi .

Run Docker Container:

docker run -p 8080:8080 productmanagementapi
