# AuctionHouse API

A comprehensive ASP.NET Core Web API for managing an online auction house system. Built with .NET 10.0, Entity Framework Core, and SQLitegh auth login --with-token, featuring JWT authentication and Swagger documentation.

## Features

### User Management
- User registration and login with JWT authentication
- Secure password hashing
- User profile management

### Asset Management
- Create and manage auction items/assets
- Track asset ownership and status
- View assets by owner

### Auction System
- Create auctions for assets
- Real-time auction management with start/end times
- Active auction listing
- Auction status tracking (Pending, Active, Closed)

### Bidding System
- Place bids on active auctions
- Bid validation and history tracking
- Winner determination

### Wallet System
- User wallet management
- Deposit and withdraw funds
- Balance tracking for bidding

### API Documentation
- Interactive Swagger UI at `/swagger/index.html`
- OpenAPI specification available
- Comprehensive endpoint documentation

## Technology Stack

- **Framework**: ASP.NET Core 10.0
- **Database**: SQLite with Entity Framework Core
- **Authentication**: JWT Bearer Tokens
- **Documentation**: Swashbuckle/Swagger
- **Architecture**: Clean Architecture with Repository Pattern
- **Testing**: xUnit (AuctionHouse.Tests project)

## Project Structure

```
AuctionHouse/
├── Api/                 # API controllers/endpoints
├── Data/                # Database context and Unit of Work
├── DTOs/                # Data Transfer Objects
├── Interfaces/          # Repository and Service interfaces
├── Models/              # Entity models
├── Properties/          # Launch settings
├── Repositories/        # Data access implementations
├── Services/            # Business logic services
└── appsettings.json     # Configuration
```

## Getting Started

### Prerequisites
- .NET 10.0 SDK
- SQLite (included with .NET)

### Installation

1. Clone the repository:
```bash
git clone https://github.com/JayendraPanwar31/AuctionHouse.git
cd AuctionHouse
```

2. Restore packages:
```bash
dotnet restore
```

3. Run the application:
```bash
cd AuctionHouse
dotnet run
```

The API will be available at `http://localhost:5084`

### Database Setup
The application automatically creates and migrates the SQLite database on startup. The database file is located at `/AuctionHouse/AuctionHouse.db`.

### API Documentation
Access the Swagger UI at: `http://localhost:5084/swagger/index.html`

## API Endpoints

### Authentication
- `POST /api/users/register` - Register a new user
- `POST /api/users/login` - Login and receive JWT token
- `GET /api/users/{id}` - Get user details (authenticated)

### Assets
- `POST /api/assets` - Create a new asset (authenticated)
- `GET /api/assets/{id}` - Get asset details (authenticated)
- `GET /api/assets` - Get user's assets (authenticated)
- `PUT /api/assets/{id}` - Update asset (authenticated)
- `DELETE /api/assets/{id}` - Delete asset (authenticated)

### Auctions
- `POST /api/auctions` - Create an auction (authenticated)
- `GET /api/auctions/{id}` - Get auction details (authenticated)
- `GET /api/auctions/active` - Get active auctions (authenticated)
- `POST /api/auctions/{auctionId}/close` - Close an auction (authenticated)

### Bidding
- `POST /api/auctions/{auctionId}/bid` - Place a bid (authenticated)

### Wallet
- `GET /api/wallet` - Get wallet balance (authenticated)
- `POST /api/wallet/deposit` - Deposit funds (authenticated)
- `POST /api/wallet/withdraw` - Withdraw funds (authenticated)

## Authentication

The API uses JWT Bearer tokens for authentication. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## Testing

Run the test suite:
```bash
dotnet test
```

## Configuration

Key settings in `appsettings.json`:
- Database connection string
- JWT settings (issuer, audience, key)
- Logging levels

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

Jayendra Panwar - jayendrapanwar31@gmail.com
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