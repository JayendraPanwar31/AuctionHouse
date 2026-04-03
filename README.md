# AuctionHouse API

A minimal API-based ASP.NET Core Web API for an auction house system where users can register assets for auction, place bids, and manage payments through an internal wallet system.

## Features

- User registration and JWT authentication
- Asset management (create, update, delete)
- Auction creation and bidding
- Wallet system for payments

## Technology Stack

- ASP.NET Core 10.0
- Entity Framework Core with SQLite
- JWT Authentication
- Swagger/OpenAPI documentation

## Getting Started

### Prerequisites
- .NET 10.0 SDK

### Installation

1. Clone the repository
2. Run `dotnet restore`
3. Run `dotnet run`

The API will be available at `http://localhost:5084` with Swagger UI at `/swagger/index.html`

## API Endpoints

- `POST /api/users/register` - Register user
- `POST /api/users/login` - Login
- `POST /api/assets` - Create asset
- `POST /api/auctions` - Create auction
- `POST /api/auctions/{id}/bid` - Place bid
- `GET /api/wallet` - Get wallet balance
- And more...

## Project Structure

```
AuctionHouse/
├── Api/          # API endpoints
├── Data/         # Database context
├── Models/       # Entity models
├── Services/     # Business logic
├── Repositories/ # Data access
└── DTOs/         # Data transfer objects
```
- SQLite database with EF Core
- Unit tests with xUnit and Moq

## Architecture

- **Minimal API**: Endpoints defined directly in Program.cs
- **Service Layer**: Business logic abstracted in services (IAssetService, IAuctionService, etc.)
- **Repository Pattern**: Data access through repositories and UnitOfWork
- **EF Core**: ORM with InMemory for testing and SQLite for production

## API Endpoints

### Portal User
- `POST /api/users/register` - Register a new user
- `POST /api/users/login` - Login and get JWT token
- `GET /api/users/{id}` - Get user details (authenticated)

### Asset
- `POST /api/assets` - Create a new asset (authenticated)
- `GET /api/assets/{id}` - Get asset details (authenticated)
- `GET /api/assets` - Get user's assets (authenticated)
- `PUT /api/assets/{id}` - Update asset (authenticated)
- `DELETE /api/assets/{id}` - Delete asset (authenticated)

### Auction
- `POST /api/auctions` - Create an auction (authenticated)
- `GET /api/auctions/{id}` - Get auction details (authenticated)
- `GET /api/auctions/active` - Get active auctions (authenticated)
- `POST /api/auctions/{auctionId}/bid` - Place a bid (authenticated)
- `POST /api/auctions/{auctionId}/close` - Close an auction (authenticated)

### Wallet
- `GET /api/wallet` - Get wallet balance (authenticated)
- `POST /api/wallet/deposit` - Deposit money (authenticated)
- `POST /api/wallet/withdraw` - Withdraw money (authenticated)

## Running the Application

1. Restore packages: `dotnet restore`
2. Build: `dotnet build`
3. Run: `dotnet run`
4. Access Swagger UI at `http://localhost:5084/swagger`

## Testing

Run tests: `dotnet test`

Tests include unit tests for services using InMemory database.

## Database

- Development: SQLite (`AuctionHouse.db`)
- Testing: EF Core InMemory

## Authentication

Uses JWT Bearer tokens. Include `Authorization: Bearer <token>` header for protected endpoints.