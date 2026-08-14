# EnterpriseCommerce

EnterpriseCommerce is a learning-oriented e-commerce system designed to practice
enterprise software architecture, backend development, frontend development,
cloud infrastructure, and system design.

The project is being built incrementally, starting with a Product REST API and
evolving toward a distributed microservices architecture.

## Current Version

`v0.2-product-querying`

This version extends the Product Service with pagination, searching, filtering,
sorting, and paginated metadata while maintaining the Hexagonal Architecture
and CQRS-style separation introduced in v0.1.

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
- Paginated application results
- Query validation

Examples:

- CreateProductCommand
- UpdateProductCommand
- DeleteProductCommand
- GetProductsQuery
- GetProductByIdQuery
- ProductDto
- PagedResult<T>

### Product.Domain

Contains the core business model, business rules, and abstractions.

Responsibilities:

- ProductEntity
- Domain validation
- Repository abstractions
- DomainException
- ProductQueryCriteria
- PagedData<T>

### Product.Infrastructure

Contains technical implementations.

Responsibilities:

- Entity Framework Core
- SQL Server
- ProductDbContext
- ProductRepository
- Database migrations
- Filtering, sorting, and pagination query implementation

## Request Flows

### Create Product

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

### Query Products

GET /api/products
↓
GetProductsRequest
↓
ProductsController
↓
GetProductsQuery
↓
GetProductsHandler
↓
ProductQueryCriteria
↓
IProductRepository
↓
ProductRepository
↓
EF Core IQueryable
↓
Filtering
↓
CountAsync()
↓
Sorting
↓
Skip / Take
↓
SQL Server
↓
PagedData<ProductEntity>
↓
ProductDto mapping
↓
PagedResult<ProductDto>
↓
HTTP Response

## Implemented Features

### Product CRUD

- Create product
- Get all products
- Get product by ID
- Update product
- Delete product

### Product Querying

- Pagination with `Page` and `PageSize`
- Search products by name
- Filter by minimum price
- Filter by maximum price
- Sort by product name
- Sort by product price
- Ascending and descending sorting
- Total record count
- Total page calculation
- Generic paginated results
- Query parameter validation
- Efficient EF Core queries using `IQueryable`

Example:

```http
GET /api/products?page=1&pageSize=10&search=laptop&minPrice=500&maxPrice=20000&sortBy=price&sortDirection=desc
```

Example response:

```json
{
  "items": [
    {
      "id": "00000000-0000-0000-0000-000000000000",
      "name": "Laptop",
      "price": 15000,
      "stock": 5
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

### Architecture & Backend

- Hexagonal Architecture
- CQRS-style Commands and Queries
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server
- Domain validation
- Custom `DomainException`
- Global exception handling middleware
- HTTP status code handling
- Request and response DTOs
- Generic models with `PagedData<T>` and `PagedResult<T>`

## Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- LINQ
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

### v0.2 — Product Query Improvements ✅

- Pagination
- Searching
- Price filtering
- Sorting
- `ProductQueryCriteria`
- `PagedData<T>`
- `PagedResult<T>`
- Total record count
- Total page calculation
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