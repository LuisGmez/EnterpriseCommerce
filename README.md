# EnterpriseCommerce

EnterpriseCommerce is a learning-oriented e-commerce system designed to practice
enterprise software architecture, backend development, frontend development,
cloud infrastructure, and system design.

The project is being built incrementally, starting with a Product REST API and
evolving toward a distributed microservices architecture.

## Current Version

`v0.3-graphql`

This version introduces GraphQL as an additional API interface alongside REST,
while reusing the REMOVED_USERme Application, Domain, and Infrastructure layers.

## Architecture

The Product Service is divided into four projects:

### Product.API

Entry point of the application.

Responsibilities:

- REST endpoints
- GraphQL endpoint
- HTTP request/response handling
- REST request DTOs
- GraphQL Queries and Mutations
- GraphQL Inputs and Payloads
- GraphQL error handling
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

## API Interfaces

The Product Service currently exposes two API interfaces:

- REST
- GraphQL

Both interfaces reuse the REMOVED_USERme Application use cases, Domain model, and
Infrastructure implementations.

```text
REST
  │
  └── ProductsController
            │
            ├──────────────┐
                           │
GraphQL                    │
  │                        │
  ├── ProductQuery         │
  └── ProductMutation      │
            │              │
            └──────────────┘
                   │
                   ▼
          Product.Application
                   │
                   ▼
            Product.Domain
                   │
                   ▼
        Product.Infrastructure
                   │
                   ▼
              SQL Server
```

## REST Request Flows

### Create Product

```text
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
```

### Query Products

```text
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
```

## GraphQL Request Flows

### Query Product By ID

```text
GraphQL Query
↓
ProductQuery
↓
GetProductByIdQuery
↓
GetProductByIdHandler
↓
IProductRepository
↓
ProductRepository
↓
Entity Framework Core
↓
SQL Server
↓
ProductDto
↓
GraphQL Response
```

### Create Product

```text
GraphQL Mutation
↓
CreateProductInput
↓
ProductMutation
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
SQL Server
↓
CreateProductPayload
↓
GraphQL Response
```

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

REST example:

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

### GraphQL

- GraphQL endpoint using Hot Chocolate
- REST and GraphQL running in parallel
- Query all products
- Query product by ID
- Create product mutation
- Update product mutation
- Delete product mutation
- GraphQL Input types
- GraphQL Payload types
- Pagination through GraphQL
- Searching through GraphQL
- Price filtering through GraphQL
- Sorting through GraphQL
- Selective field retrieval
- Domain error handling
- Validation error handling
- Internal error handling
- Exception details hidden from clients

GraphQL query example:

```graphql
query {
  products(
    input: {
      page: 1
      pageSize: 10
      minPrice: 500
      maxPrice: 20000
      sortBy: "price"
      sortDirection: "desc"
    }
  ) {
    items {
      id
      name
      price
      stock
    }
    page
    pageSize
    totalCount
    totalPages
  }
}
```

GraphQL mutation example:

```graphql
mutation {
  createProduct(
    input: {
      name: "Laptop"
      price: 15000
      stock: 5
    }
  ) {
    id
    mesREMOVED_USERge
  }
}
```

### GraphQL Error Handling

GraphQL errors are translated into client-REMOVED_USERfe error codes.

```text
DomainException
→ DOMAIN_ERROR

ArgumentException
→ VALIDATION_ERROR

Unexpected Exception
→ INTERNAL_ERROR
```

Example:

```json
{
  "errors": [
    {
      "mesREMOVED_USERge": "Product price must be greater than zero.",
      "extensions": {
        "code": "DOMAIN_ERROR"
      }
    }
  ]
}
```

Internal exception details and stack traces are not exposed to GraphQL clients.

### Architecture & Backend

- Hexagonal Architecture
- CQRS-style Commands and Queries
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server
- Domain validation
- Custom `DomainException`
- Global REST exception handling middleware
- GraphQL error filtering
- HTTP status code handling
- REST Request and Response DTOs
- GraphQL Inputs and Payloads
- Generic models with `PagedData<T>` and `PagedResult<T>`
- Shared Application use cases between REST and GraphQL

## Technologies

- .NET 8
- ASP.NET Core Web API
- Hot Chocolate GraphQL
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

### v0.3 — GraphQL ✅

- Hot Chocolate GraphQL server
- Product queries
- Product mutations
- GraphQL Input types
- GraphQL Payload types
- Pagination, filtering, searching, and sorting
- Selective field retrieval
- GraphQL error filtering
- `DOMAIN_ERROR`
- `VALIDATION_ERROR`
- `INTERNAL_ERROR`
- Hidden internal exception details
- REST and GraphQL sharing the REMOVED_USERme Application use cases

### Future

- JWT Authentication
- Authorization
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