# External API Hub

A centralized .NET Minimal API that serves as a connector to multiple external Norwegian public APIs.

## Features

- **Weather Integration**: Access Yr.no weather forecasts
- **Company Registry**: Search and retrieve company information from Brreg.no
- **Legal Information**: Search and retrieve legal documents from Lovdata.no
- **JWT Authentication**: Secure API access with bearer tokens
- **Auto-Registration**: Automatic service and endpoint discovery
- **Caching**: Performance optimization with memory caching
- **Swagger Documentation**: Interactive API documentation

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Valid API keys (if required for certain endpoints)

### Running the Application

```bash
cd ExternalApiHub
dotnet run
```

The application will start on `http://localhost:5105` with Swagger UI available at `http://localhost:5105/swagger`.

## Authentication

The API uses JWT (JSON Web Tokens) for authentication. Protected endpoints require a valid bearer token in the Authorization header.

### Getting a Token

Send a POST request to `/api/auth/login`:

```bash
curl -X POST http://localhost:5105/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "your-username",
    "password": "your-password"
  }'
```

**For demo purposes**, any non-empty username and password combination will work.

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-08T12:00:00Z",
  "tokenType": "Bearer"
}
```

### Using the Token

Include the token in the Authorization header for protected endpoints:

```bash
curl -X GET http://localhost:5105/api/weather/forecast?lat=59.9139&lon=10.7522 \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

## API Endpoints

### Weather Endpoints

All weather endpoints require authentication.

- `GET /api/weather/forecast?lat={lat}&lon={lon}` - Get weather forecast for coordinates

### Company Endpoints

All company endpoints require authentication.

- `GET /api/company/search?name={name}&page={page}&size={size}` - Search companies by name
- `GET /api/company/details/{organisasjonsnummer}` - Get detailed company information

### Legal Endpoints

All legal endpoints require authentication.

- `GET /api/legal/search?query={query}&page={page}&size={size}` - Search legal documents
- `GET /api/legal/document/{documentId}` - Get detailed legal document information

### Authentication Endpoints

- `POST /api/auth/login` - Get JWT token (no authentication required)

## Configuration

The application uses `appsettings.json` for configuration:

```json
{
  "ExternalApis": {
    "Yr": {
      "BaseUrl": "https://api.met.no/",
      "UserAgent": "ExternalApiHub/1.0 (contact@externalapihub.com)"
    },
    "Brreg": {
      "BaseUrl": "https://data.brreg.no/enhetsregisteret/api/"
    },
    "Lovdata": {
      "BaseUrl": "https://api.lovdata.no/"
    }
  },
  "Jwt": {
    "Issuer": "ExternalApiHub",
    "Audience": "api",
    "Key": "your-super-secret-key-here-make-it-long-and-secure"
  }
}
```

## Architecture

- **Minimal APIs**: Modern, lightweight API development
- **Auto-Registration**: Services and endpoints are automatically discovered and registered
- **Dependency Injection**: Clean architecture with proper separation of concerns
- **Caching**: Memory cache for performance optimization
- **Error Handling**: Comprehensive error responses and logging

## Development

### Project Structure

```
ExternalApiHub/
├── Endpoints/          # API endpoint definitions
│   ├── WeatherEndpoints.cs
│   ├── CompanyEndpoints.cs
│   ├── LegalEndpoints.cs
│   └── AuthEndpoints.cs
├── Services/           # Business logic and external API clients
│   ├── Weather/
│   ├── Company/
│   ├── Legal/
│   └── Auth/
├── Models/             # Data transfer objects
│   ├── WeatherModels.cs
│   ├── CompanyModels.cs
│   ├── LovModels.cs
│   └── AuthModels.cs
├── Extensions/         # Service registration and endpoint discovery
└── Program.cs          # Application entry point
```

### Adding New Integrations

1. Create models in `Models/`
2. Implement service interface and class in `Services/`
3. Create endpoint class implementing `IEndpointDefinition`
4. Register HTTP client in `ServiceCollectionExtensions.cs`

The auto-registration system will automatically discover and register new services and endpoints.