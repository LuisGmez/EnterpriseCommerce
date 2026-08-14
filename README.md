# EnterpriseCommerce

EnterpriseCommerce is a learning-oriented e-commerce system designed to practice
enterprise software architecture, backend development, frontend development,
cloud infrastructure, and system design.

The project is being built incrementally, starting with a Product REST API and
evolving toward a distributed microservices architecture.

## Current Version

`v0.1-product-service-rest`

The first version implements the Product Service using .NET and Hexagonal Architecture.

## Architecture

The Product Service is divided into four projects:

### Product.API

Entry point of the application.

Responsibilities:

- REST endpoints
- HTTP request/response handling
- Request DTOs
- Global exception middleware
- Dependency injection bootstrap

### Product.Application

Contains application use cases.

Responsibilities:

- Commands
- Queries
- Handlers
- Application DTOs

Examples:

- CreateProductCommand
- UpdateProductCommand
- DeleteProductCommand
- GetProductsQuery
- GetProductByIdQuery

### Product.Domain

Contains the core business model and business rules.

Responsibilities:

- ProductEntity
- Domain validation
- Repository abstractions
- DomainException

### Product.Infrastructure

Contains technical implementations.

Responsibilities:

- Entity Framework Core
- SQL Server
- ProductDbContext
- ProductRepository
- Database migrations

## Current Request Flow

Example: creating a product.

POST /api/products
        ↓
CreateProductRequest
        ↓
ProductsController
        ↓
CreateProductCommand
        ↓
CreateProductHandler
        ↓
ProductEntity
        ↓
Domain Validation
        ↓
IProductRepository
        ↓
ProductRepository
        ↓
ProductDbContext
        ↓
SQL Server

## Implemented Features

- Product REST API
- Create product
- Get all products
- Get product by ID
- Update product
- Delete product
- Hexagonal Architecture
- CQRS-style Commands and Queries
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server
- Domain validation
- Custom DomainException
- Global exception handling middleware
- HTTP status code handling

## Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Git
- GitHub

## Roadmap

### v0.1 — Product REST Service ✅

- REST CRUD
- Hexagonal Architecture
- EF Core
- SQL Server
- Domain validation
- Global exception handling

### v0.2 — Product Query Improvements 🚧

- Pagination
- Filtering
- Searching
- Sorting
- Efficient EF Core queries

### Future

- GraphQL
- JWT Authentication
- User Service
- API Gateway with YARP
- Angular frontend
- React frontend
- Docker
- Azure SQL
- Redis caching
- MesREMOVED_USERge queues
- WebSockets
- Rate limiting
- Idempotency
- Load balancing
- CDN

## Project Goal

The goal of EnterpriseCommerce is to progressively build a production-style
system while exploring concepts commonly used in enterprise and distributed
software architectures.
