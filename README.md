# MicroCommerce - Microservices E-Commerce System

A production-ready microservices architecture demonstration project built with .NET 9, showcasing distributed system design patterns, API Gateway implementation, and event-driven communication.

## Overview

MicroCommerce is a comprehensive e-commerce platform built using microservices architecture principles. The system demonstrates best practices in distributed systems, including service isolation, API Gateway pattern, JWT authentication, and asynchronous inter-service communication.

## Architecture

The system consists of the following components:

- **API Gateway (YARP)** - Central entry point for all client requests, handles routing and load balancing
- **Identity Service** - User authentication and authorization using ASP.NET Identity and JWT tokens
- **Catalog Service** - Product catalog management with CRUD operations and pagination
- **Basket Service** - Shopping cart management using Redis for high-performance temporary storage
- **Order Service** - Order processing and management
- **Message Broker (RabbitMQ)** - Asynchronous event-driven communication between services
- **Building Blocks** - Shared libraries containing common events, exceptions, and middleware

## Technology Stack

- **.NET 9** - Latest .NET framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM for database operations
- **YARP (Yet Another Reverse Proxy)** - API Gateway implementation
- **ASP.NET Identity** - Authentication and user management
- **JWT Bearer Authentication** - Token-based authentication
- **Redis** - In-memory data store for shopping cart
- **RabbitMQ** - Message broker for event-driven architecture
- **SQL Server** - Relational database (can be replaced with in-memory storage for testing)
- **Docker Compose** - Container orchestration for infrastructure services

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (optional, for full infrastructure setup)
- Visual Studio 2022 or VS Code with C# extension

## Quick Start

### Option 1: In-Memory Mode (No Database Required)

For quick testing without Docker:

1. Navigate to project root
2. Run `START.bat` (Windows) or `START.ps1` (PowerShell)
3. Services will start automatically and browsers will open

This mode uses in-memory storage and does not require Docker or database setup.

### Option 2: Full Infrastructure Setup

1. Start infrastructure services:
```bash
docker-compose up -d
```

2. Verify containers are running:
```bash
docker ps
```

3. Start each service manually:
```bash
# Terminal 1 - Catalog Service
cd src/Services/Catalog.API
dotnet run

# Terminal 2 - Identity Service
cd src/Services/Identity.API
dotnet run

# Terminal 3 - API Gateway
cd src/Gateways/ApiGateway
dotnet run
```

## Service Endpoints

### API Gateway
- **URL**: `http://localhost:5000`
- **Routes**:
  - `/api/products/*` → Catalog Service
  - `/api/brands/*` → Catalog Service
  - `/api/producttypes/*` → Catalog Service
  - `/api/auth/*` → Identity Service

### Catalog Service
- **URL**: `http://localhost:5001`
- **Endpoints**:
  - `GET /api/products` - Get products with pagination
  - `GET /api/products/{id}` - Get product by ID
  - `POST /api/products` - Create new product
  - `PUT /api/products/{id}` - Update product
  - `DELETE /api/products/{id}` - Delete product
  - `GET /api/brands` - Get all brands
  - `GET /api/producttypes` - Get all product types

### Identity Service
- **URL**: `http://localhost:5003`
- **Endpoints**:
  - `POST /api/auth/register` - Register new user
  - `POST /api/auth/login` - User login (returns JWT token)
  - `GET /api/home` - Service information

## Project Structure

```
micro/
├── src/
│   ├── BuildingBlocks/
│   │   └── MicroCommerce.BuildingBlocks/
│   │       ├── Events/          # Integration Events
│   │       ├── Exceptions/      # Custom Exceptions
│   │       ├── Middleware/      # Shared Middleware
│   │       └── Common/          # Shared Utilities
│   ├── Services/
│   │   ├── Catalog.API/        # Catalog Service
│   │   ├── Identity.API/        # Identity Service
│   │   ├── Basket.API/          # Basket Service (Planned)
│   │   └── Order.API/           # Order Service (Planned)
│   └── Gateways/
│       └── ApiGateway/          # YARP Gateway
├── docker-compose.yml           # Infrastructure configuration
├── MicroCommerce.sln            # Solution file
├── START.bat                    # Quick start script (Windows)
├── START.ps1                    # Quick start script (PowerShell)
└── README.md                    # This file
```

## Configuration

### Connection Strings

Connection strings are configured in `appsettings.json` files for each service:

- **CatalogDb**: `Server=localhost,1434;Database=CatalogDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;`
- **IdentityDb**: `Server=localhost,1433;Database=IdentityDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;`

### RabbitMQ

- Management UI: `http://localhost:15672`
- Username: `admin`
- Password: `admin123`
- AMQP Port: `5672`

### Redis

- Port: `6379`
- No authentication (development mode)

## API Usage Examples

### Register User

```bash
curl -X POST "http://localhost:5000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Login

```bash
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!"
  }'
```

### Get Products with Pagination

```bash
curl "http://localhost:5000/api/products?pageIndex=0&pageSize=10&brandId=1"
```

### Create Product

```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Product Name",
    "description": "Product Description",
    "price": 99.99,
    "pictureUrl": "/images/product.jpg",
    "brandId": 1,
    "typeId": 1,
    "stock": 10
  }'
```

## Implementation Status

### Completed Features

- [x] Docker Compose infrastructure setup (SQL Server, Redis, RabbitMQ)
- [x] BuildingBlocks shared library (Events, Exceptions, Middleware)
- [x] Catalog Service with full CRUD operations
- [x] Product pagination and filtering
- [x] Identity Service with ASP.NET Identity
- [x] JWT token-based authentication
- [x] API Gateway with YARP
- [x] Exception handling middleware
- [x] In-memory mode for testing without database

### Planned Features

- [ ] Basket Service with Redis integration
- [ ] Order Service with MassTransit
- [ ] Event-driven communication between services
- [ ] Order processing workflow
- [ ] Stock management integration

## Testing

The project includes an in-memory mode for quick testing without database setup. Use `START.bat` or `START.ps1` to launch all services with in-memory storage.

For API testing, use tools like:
- Postman
- curl
- HTTPie
- Swagger UI (when enabled)

See `POSTMAN-GUIDE.md` for detailed Postman setup instructions.

## Development

### Building the Solution

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Code Structure

- **BuildingBlocks**: Shared code used across all services
- **Services**: Individual microservices with their own databases
- **Gateways**: API Gateway implementation

## Best Practices Demonstrated

- **Service Isolation**: Each service has its own database
- **API Gateway Pattern**: Single entry point for all clients
- **Event-Driven Architecture**: Asynchronous communication via message broker
- **Shared Kernel**: Common code in BuildingBlocks library
- **Exception Handling**: Centralized error handling middleware
- **JWT Authentication**: Token-based security
- **Dependency Injection**: Proper DI container usage
- **Configuration Management**: Environment-based configuration

## Resources

- [YARP Documentation](https://microsoft.github.io/reverse-proxy/)
- [MassTransit Documentation](https://masstransit.io/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Redis Documentation](https://redis.io/docs/)
- [RabbitMQ Documentation](https://www.rabbitmq.com/documentation.html)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)

## License

This project is created for educational and portfolio purposes.

---

## Опис на српском језику

### О пројекту

MicroCommerce је е-комерц систем изграђен коришћењем архитектуре микросервиса. Пројекат демонстрира најбоље праксе у развоју дистрибуираних система, укључујући изолацију сервиса, API Gateway патерн, JWT аутентификацију и асинхрону комуникацију између сервиса.

### Кључне карактеристике

- **Микросервисна архитектура** - Сваки сервис је независан и има своју базу података
- **API Gateway** - Једини улазни тачка за све клијенте
- **JWT аутентификација** - Токен-базирана безбедност
- **Event-Driven комуникација** - Асинхрона комуникација преко RabbitMQ
- **Redis интеграција** - Високо-перформансно складиштење за кошницу
- **Docker подршка** - Контејнеризација инфраструктуре

### Технологије

Пројекат користи .NET 9, ASP.NET Core, Entity Framework Core, YARP, Redis, RabbitMQ и SQL Server.

### Брз почетак

За брзо тестирање без базе података, покрените `START.bat` скрипт који аутоматски покреће све сервисе са in-memory складиштењем.

За пуну инфраструктуру, користите Docker Compose за покретање свих потребних сервиса (SQL Server, Redis, RabbitMQ).

### Статус развоја

Пројекат садржи потпуно имплементиране Catalog и Identity сервисе, као и API Gateway. Basket и Order сервиси су планирани за будући развој.
