# EnterpriseCommerce

EnterpriseCommerce is a learning-oriented e-commerce system designed to practice
enterprise software architecture, backend development, frontend development,
cloud infrastructure, security, and system design.

The project is being built incrementally, starting with a Product REST API and
evolving toward a distributed microservices architecture.

## Current Version

`v0.4-auth`

This version introduces a dedicated User Service, JWT authentication,
role-based authorization, secure password hashing, user administration,
FluentValidation, standardized HTTP error handling, and protected Product
operations.

The system currently contains two independent services:

- Product Service
- User Service

Each service follows a layered architecture with separate Application, Domain,
Infrastructure, and API projects.

## Current Architecture

```text
                         Client
                           │
             ┌─────────────┴─────────────┐
             │                           │
             ▼                           ▼
         User.API                   Product.API
             │                           │
      Register / Login             REST / GraphQL
      User Management              Product Management
      JWT Generation               JWT Validation
             │                           │
             ▼                           ▼
      User.Application            Product.Application
             │                           │
             ▼                           ▼
        User.Domain                 Product.Domain
             │                           │
             ▼                           ▼
     User.Infrastructure         Product.Infrastructure
             │                           │
             ▼                           ▼
        User Database              Product Database
```

The User Service generates JWT access tokens.

The Product Service validates those tokens and uses role-based authorization
to protect product operations.

An API Gateway will be introduced in the next phase so clients no longer need
to communicate directly with each service.

---

# Product Service

The Product Service is divided into four projects:

## Product.API

Entry point of the Product Service.

Responsibilities:

- REST endpoints
- GraphQL endpoint
- HTTP request/response handling
- REST Request DTOs
- REST Response DTOs
- GraphQL Queries and Mutations
- GraphQL Inputs and Payloads
- JWT authentication
- Role-based authorization
- Swagger JWT support
- OpenAPI response documentation
- GraphQL error handling
- Global REST exception middleware
- Dependency injection bootstrap

## Product.Application

Contains Product application use cases.

Responsibilities:

- Commands
- Queries
- Handlers
- Application DTOs
- Paginated application results
- Application-level validation
- FluentValidation
- Mapping Domain entities to application DTOs

Examples:

- CreateProductCommand
- UpdateProductCommand
- DeleteProductCommand
- GetProductsQuery
- GetProductByIdQuery
- ProductDto
- PagedResult<T>
- GetProductsQueryValidator

## Product.Domain

Contains the core Product business model, business rules, and abstractions.

Responsibilities:

- ProductEntity
- Domain validation
- Repository abstractions
- DomainException
- ProductQueryCriteria
- PagedData<T>

Product invariants are protected directly by `ProductEntity`.

Examples:

- Product name is required
- Product price must be greater than zero
- Product stock cannot be negative

These rules are applied both when creating and updating a Product.

## Product.Infrastructure

Contains technical Product implementations.

Responsibilities:

- Entity Framework Core
- SQL Server
- ProductDbContext
- ProductRepository
- Database migrations
- Filtering
- Sorting
- Pagination
- Efficient EF Core query implementation

---

# User Service

The User Service is also divided into four projects:

## User.API

Entry point of the User Service.

Responsibilities:

- User registration endpoint
- Login endpoint
- User administration endpoints
- JWT authentication
- Role-based authorization
- Swagger JWT support
- OpenAPI response documentation
- Global exception handling
- REST Request DTOs
- REST Response DTOs
- Dependency injection bootstrap

## User.Application

Contains User application use cases.

Responsibilities:

- Commands
- Queries
- Handlers
- User DTOs
- Registration validation
- FluentValidation
- Password hashing abstractions
- JWT generation abstractions
- Application exceptions

Examples:

- RegisterUserCommand
- LoginUserCommand
- PromoteUserCommand
- DeleteUserCommand
- GetUserByIdQuery
- GetUsersQuery
- UserDto
- RegisterUserCommandValidator

## User.Domain

Contains the User business model and abstractions.

Responsibilities:

- UserEntity
- UserRole
- Domain validation
- Repository abstractions
- DomainException

User roles currently include:

```text
User
Admin
```

## User.Infrastructure

Contains technical User implementations.

Responsibilities:

- Entity Framework Core
- SQL Server
- UserDbContext
- UserRepository
- Database migrations
- Password hashing
- JWT token generation
- JWT configuration
- Initial Admin database seed

---

# API Interfaces

The Product Service currently exposes two API interfaces:

- REST
- GraphQL

Both interfaces reuse the same Application use cases, Domain model, and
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

The User Service currently exposes REST endpoints.

---

# Authentication

## User Registration

```text
POST /api/users/register
↓
RegisterUserRequest
↓
RegisterUserCommand
↓
FluentValidation
↓
RegisterUserHandler
↓
Check existing email
↓
IPasswordHasher
↓
Password Hash
↓
UserEntity
↓
IUserRepository
↓
UserRepository
↓
UserDbContext
↓
SQL Server
↓
201 Created
```

Public registration creates a normal `User`.

Clients cannot assign themselves the `Admin` role during registration.

Passwords are never stored in plain text.

Only the generated password hash is persisted.

## Registration Validation

FluentValidation validates registration input before password hashing.

Current rules include:

- Email is required
- Email must have a valid format
- Password is required
- Password must contain at least 8 characters

Example invalid request:

```json
{
  "email": "invalid-email",
  "password": ""
}
```

Returns:

```text
400 Bad Request
```

Domain validation remains responsible for protecting the internal state of
`UserEntity`, including ensuring that an email and password hash exist.

## Login

```text
POST /api/users/login
↓
LoginUserRequest
↓
LoginUserCommand
↓
LoginUserHandler
↓
IUserRepository.GetByEmail()
↓
Password verification
↓
IJwtTokenGenerator
↓
JWT
↓
200 OK
```

Invalid credentials return:

```text
401 Unauthorized
```

with a generic response so the API does not reveal whether the email or
password was incorrect.

## JWT

JWT tokens contain information about the authenticated user.

Current claims include:

```text
sub   → User ID
email → User email
role  → User / Admin
```

The `sub` claim identifies the user who owns the token.

ASP.NET Core authentication validates:

- Token signature
- Issuer
- Audience
- Token expiration

---

# Authorization

EnterpriseCommerce currently uses two roles:

```text
User
Admin
```

## Product Permissions

Authenticated users can read products.

```text
GET /api/products
GET /api/products/{id}

User  → Allowed
Admin → Allowed
```

Only Admin users can modify products.

```text
POST   /api/products
PATCH  /api/products/{id}
DELETE /api/products/{id}

User  → 403 Forbidden
Admin → Allowed
```

## User Administration Permissions

Administrative User endpoints require the `Admin` role.

```text
GET    /api/users
GET    /api/users/{id}
PATCH  /api/users/{id}/promote
DELETE /api/users/{id}
```

A normal User receives:

```text
403 Forbidden
```

An unauthenticated request receives:

```text
401 Unauthorized
```

---

# User Management

The User Service currently supports:

- Register user
- Login
- Get all users
- Filter users by role
- Get user by ID
- Promote User to Admin
- Delete user
- Initial Admin seed

## Get Users

```http
GET /api/users
```

Admin only.

Users can also be filtered by role:

```http
GET /api/users?role=Admin
```

```http
GET /api/users?role=User
```

User responses use `UserDto`.

The password hash is never exposed through API responses.

## Get User By ID

```http
GET /api/users/{id}
```

Admin only.

Returns:

```text
200 → User found
404 → User not found
401 → Authentication required
403 → Admin role required
```

## Promote User

```http
PATCH /api/users/{id}/promote
```

Admin only.

The client cannot send a role directly.

The application controls the transition from:

```text
User → Admin
```

## Delete User

```http
DELETE /api/users/{id}
```

Admin only.

An Admin can delete other users but cannot delete their own account.

The authenticated Admin ID is obtained from the JWT user identifier claim and
compared with the requested User ID.

Attempting self-deletion returns:

```text
409 Conflict
```

This rule also prevents the final remaining Admin from deleting themselves.

---

# Product REST Request Flows

## Create Product

```text
POST /api/products
↓
JWT Authentication
↓
Admin Authorization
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
↓
201 Created
```

## Query Products

```text
GET /api/products
↓
JWT Authentication
↓
GetProductsRequest
↓
ProductsController
↓
GetProductsQuery
↓
GetProductsHandler
↓
FluentValidation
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

---

# Product Query Validation

FluentValidation is used for Product query input.

Current validation includes:

- Page must be greater than or equal to 1
- PageSize must be between 1 and 100
- Minimum price cannot be negative
- Maximum price cannot be negative
- Maximum price must be greater than or equal to minimum price
- SortBy must contain a supported field
- SortDirection must be `asc` or `desc`

Examples:

```text
GET /api/products?page=0
→ 400 Bad Request

GET /api/products?pageSize=500
→ 400 Bad Request

GET /api/products?minPrice=100&maxPrice=50
→ 400 Bad Request

GET /api/products?sortBy=invalid
→ 400 Bad Request
```

FluentValidation is used for application input validation while Domain
entities continue protecting business invariants.

---

# Product Querying

Implemented features:

- Pagination with `Page` and `PageSize`
- Search products by name
- Filter by minimum price
- Filter by maximum price
- Sort by product name
- Sort by product price
- Sort by product stock
- Ascending and descending sorting
- Total record count
- Total page calculation
- Generic paginated results
- FluentValidation query validation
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

---

# GraphQL

The Product Service continues supporting GraphQL alongside REST.

Implemented features:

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
    message
  }
}
```

---

# GraphQL Error Handling

GraphQL errors are translated into client-safe error codes.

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
      "message": "Product price must be greater than zero.",
      "extensions": {
        "code": "DOMAIN_ERROR"
      }
    }
  ]
}
```

Internal exception details and stack traces are not exposed to GraphQL clients.

---

# REST Error Handling

Both REST APIs use global exception handling middleware.

Errors use a consistent response structure:

```json
{
  "status": 404,
  "message": "Resource not found."
}
```

Common HTTP responses:

```text
200 OK
→ Successful query or login

201 Created
→ Resource created

204 No Content
→ Successful update/delete operation

400 Bad Request
→ Invalid input / validation failure

401 Unauthorized
→ Authentication required or invalid credentials

403 Forbidden
→ Authenticated user does not have the required role

404 Not Found
→ Requested resource does not exist

409 Conflict
→ Operation conflicts with the current state

500 Internal Server Error
→ Unexpected internal error
```

Examples:

```text
Invalid registration
→ 400

Invalid Product query
→ 400

Invalid login
→ 401

Request without JWT
→ 401

User accessing Admin endpoint
→ 403

Missing Product/User
→ 404

Duplicate email
→ 409

Admin attempting self-deletion
→ 409
```

Unexpected internal exception details are not exposed to clients.

---

# Swagger / OpenAPI

REST endpoints include OpenAPI response documentation using
`ProducesResponseType`.

Swagger documents expected responses such as:

- 200
- 201
- 204
- 400
- 401
- 403
- 404
- 409

Swagger also supports JWT Bearer authentication, allowing protected endpoints
to be tested directly from the Swagger UI.

---

# Security

Current security practices include:

- Passwords are never stored in plain text
- Password hashes are never exposed through DTOs
- JWT signature validation
- JWT issuer validation
- JWT audience validation
- JWT expiration validation
- Role-based authorization
- Public registration cannot assign Admin privileges
- Administrative operations require the Admin role
- Generic invalid-login responses
- Internal exception details hidden from clients
- Admin self-deletion protection
- Separate User and Product databases

---

# Architecture & Backend

Implemented architectural concepts:

- Microservice-oriented architecture
- Hexagonal Architecture
- CQRS-style Commands and Queries
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server
- Domain validation
- Application validation
- FluentValidation
- Custom Domain exceptions
- Application exceptions
- Global REST exception handling middleware
- GraphQL error filtering
- HTTP status code handling
- JWT Authentication
- Role-based Authorization
- REST Request and Response DTOs
- GraphQL Inputs and Payloads
- Generic models with `PagedData<T>` and `PagedResult<T>`
- Shared Product Application use cases between REST and GraphQL
- Independent Product and User persistence

---

# Technologies

- .NET 8
- ASP.NET Core Web API
- Hot Chocolate GraphQL
- Entity Framework Core
- LINQ
- SQL Server
- JWT Bearer Authentication
- ASP.NET Core Authorization
- Microsoft Identity PasswordHasher
- FluentValidation
- Swagger / OpenAPI
- Git
- GitHub

---

# Roadmap

## v0.1 — Product REST Service ✅

- REST CRUD
- Hexagonal Architecture
- EF Core
- SQL Server
- Domain validation
- Global exception handling

## v0.2 — Product Query Improvements ✅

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

## v0.3 — GraphQL ✅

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
- REST and GraphQL sharing the same Application use cases

## v0.4 — Authentication & User Service ✅

- User microservice
- Independent User database
- User registration
- Secure password hashing
- User login
- JWT generation
- JWT validation
- JWT claims
- User and Admin roles
- Role-based authorization
- Initial Admin seed
- Promote User to Admin
- Get all users
- Filter users by role
- Get user by ID
- Delete users
- Admin self-deletion protection
- Password hash protection through DTOs
- FluentValidation for User registration
- FluentValidation for Product queries
- Global REST exception handling
- Standardized REST error responses
- 400 / 401 / 403 / 404 / 409 handling
- Swagger JWT authorization
- OpenAPI response documentation
- Product endpoint authorization

## Future

### v0.5 — API Gateway

- YARP Reverse Proxy
- Central API entry point
- User Service routing
- Product Service routing
- Authentication forwarding
- Gateway architecture

### Frontend

- Angular frontend
- React frontend
- Product management UI
- User authentication UI
- Role-based UI

### Infrastructure & Distributed Systems

- Docker
- Docker Compose
- Azure SQL
- Redis caching
- Message queues
- WebSockets
- Rate limiting
- Idempotency
- Load balancing
- CDN

---

# Next Architecture Phase

The next version will introduce an API Gateway using YARP.

The architecture will evolve from:

```text
Client
 ├── User.API
 └── Product.API
```

to:

```text
                    Client
                       │
                       ▼
               API Gateway
                   YARP
                       │
          ┌────────────┴────────────┐
          │                         │
          ▼                         ▼
      User.API                  Product.API
          │                         │
          ▼                         ▼
    User Database             Product Database
```

The Gateway will become the primary entry point for clients while User.API
and Product.API remain independent services.

---

# Project Goal

The goal of EnterpriseCommerce is to progressively build a production-style
distributed system while exploring concepts commonly used in enterprise
software development and system design.

The project intentionally introduces architectural concepts incrementally so
each phase can be understood independently before increasing system
complexity.