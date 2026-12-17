# SmartBudget.Api

## What it does

SmartBudget.Api is a multi-currency finance tracker. You can register, login, and manage your money. Each user sees only their own data.

## Features

- User registration and login with JWT authentication
- Add, edit, and delete transactions (income and expenses)
- Manage categories with custom HEX colors and archiving
- Multi-currency converter with live exchange rates and fallback
- Monthly analytics report with category breakdown
- Global error handling and masked request logging

## Live Demo
- **App:** https://smartbudget-nyqz.onrender.com
- *(Note: Hosted on Render Free Tier — the first request after 15 minutes of inactivity may take up to 50 seconds to wake up the container).*

## How to run

1. Install .NET SDK
2. Set up a PostgreSQL database
3. Navigate to `SmartBudget.Api` and set your secrets via `user-secrets`:
   ```bash
   cd SmartBudget.Api
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."
   dotnet user-secrets set "Jwt:Key" "..."
   ```
4. Update your database:
   ```bash
   dotnet ef database update
   ```
5. Run the API (Scalar UI will be available at `http://localhost:5071/scalar/v1`):
   ```bash
   dotnet run
   ```

## API Endpoints

- `POST /api/Auth/register` - Create a new account
- `POST /api/Auth/login` - Sign in and get a token
- `GET /api/Categories` - List your categories
- `POST /api/Categories` - Create a category
- `GET /api/Transactions` - List your transactions
- `POST /api/Transactions` - Add a transaction
- `GET /api/Analytics/monthly` - Get monthly report

## Tech

- C# / .NET
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT authentication
- VS Code
- Linux Ubuntu