# HealthApp API

Backend API built with ASP.NET Core 8 using Clean Architecture.

## Features
- User registration
- User login with JWT
- Password hashing (BCrypt)
- Swagger documentation

## Architecture
- Api
- Application
- Domain
- Infrastructure

## Run
```bash
dotnet run
```
## Swagger
```
https://localhost:7138/swagger
```
## Endpoints
- POST /api/auth/register
- POST /api/auth/login