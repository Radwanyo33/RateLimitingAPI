# Project Name:  ASP.NET Core Web API with Rate Limiting

## Project Overview
This is a simple ASP.NET Core Web API project that demonstrates rate limiting using .NET 9's built-in rate limiting middleware.

## Features
- GET `/hello` endpoint that returns "Hello World!" message in JSON format
- Rate limiting: 3 requests per 10 seconds per IP address
- Returns HTTP 429 (Too Many Requests) when limit is exceeded
- Custom JSON response for rate limit exceeded errors

## Requirements
- .NET 9 SDK
- Visual Studio 2022 or VS Code, or any code editor with .NET support

## How to Run

### Option 1: Using dotnet CLI
```bash
# Clone the repository
git clone [repository-url]

# Navigate to project directory
cd RateLimitingApi

# Restore dependencies
dotnet restore

# Run the application
dotnet run