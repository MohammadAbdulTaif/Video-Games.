# Video Games Catalogue

A comprehensive full-stack web application for managing a video games catalogue with ASP.NET Core backend, API Gateway, JWT authentication, and Angular frontend.

## Architecture Overview

```
┌─────────────────────┐
│  Angular Frontend   │  Port 4200
│   (video-games-app) │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│   API Gateway       │  Port 5100 (YARP Reverse Proxy)
│ (VideoGamesGateway) │  - Rate Limiting
└──────────┬──────────┘  - Health Checks
           │              - Request Logging
           ▼
┌─────────────────────┐
│  Backend API        │  Port 5000
│  (VideoGamesAPI)    │  - JWT Authentication
└─────────────────────┘  - EF Core + SQL Server
```

## Project Structure

```
VideoGamesCatalogue/
├── Backend/
│   ├── VideoGamesCatalogue.sln
│   ├── VideoGamesAPI/                    # Main API project
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs         # Authentication endpoints
│   │   │   └── VideoGamesController.cs   # CRUD operations
│   │   ├── Data/                         # Database context
│   │   ├── Models/
│   │   │   ├── DTOs/                     # Data transfer objects
│   │   │   ├── User.cs
│   │   │   └── VideoGame.cs
│   │   ├── Repositories/                 # Data access layer
│   │   ├── Services/                     # Business logic
│   │   ├── Middleware/                   # Custom middleware
│   │   └── Migrations/                   # EF Core migrations
│   ├── VideoGamesGateway/                # API Gateway
│   │   ├── Middleware/
│   │   │   └── GatewayLoggingMiddleware.cs
│   │   ├── Program.cs
│   │   └── appsettings.json             # Gateway routing config
│   └── VideoGamesAPI.Tests/             # Unit tests
└── Frontend/
    └── video-games-app/                  # Angular application
        ├── src/app/
        │   ├── browse/                   # Browse games page
        │   ├── edit/                     # Edit/Create game page
        │   ├── login/                    # Login page
        │   ├── register/                 # Registration page
        │   ├── header/                   # Navigation header
        │   ├── footer/                   # Page footer
        │   ├── guards/                   # Route guards
        │   ├── interceptors/             # HTTP interceptors
        │   ├── models/                   # TypeScript interfaces
        │   └── services/
        │       ├── auth.service.ts       # Authentication service
        │       └── video-games.service.ts
        └── src/assets/
            └── newton-logo.svg
```

## Technologies Used

### Backend API

- **ASP.NET Core 9.0** - Web API framework
- **Entity Framework Core 9.0** - ORM with Code First migrations
- **SQL Server (LocalDB)** - Database
- **JWT Bearer Authentication** - Secure token-based authentication
- **BCrypt.NET** - Password hashing
- **xUnit** - Unit testing framework
- **Swagger/OpenAPI** - API documentation

### API Gateway

- **YARP (Yet Another Reverse Proxy)** - High-performance reverse proxy
- **ASP.NET Core 9.0** - Gateway framework
- **Health Checks** - Active health monitoring
- **Custom Middleware** - Request logging and tracking

### Frontend

- **Angular 16** - Frontend framework
- **TypeScript** - Type-safe development
- **RxJS** - Reactive programming
- **Bootstrap 5** - Responsive UI framework
- **Bootstrap Icons** - Icon library
- **Angular Router** - Client-side routing with guards
- **HTTP Interceptors** - JWT token injection

## Key Features

### Security

- ✅ **JWT Authentication** - Token-based user authentication
- ✅ **Password Hashing** - BCrypt for secure password storage
- ✅ **Route Guards** - Protected routes requiring authentication
- ✅ **HTTP Interceptors** - Automatic token attachment to requests
- ✅ **Input Validation** - Server-side validation with data annotations
- ✅ **XSS Prevention** - Angular's built-in sanitization + backend validation
- ✅ **CORS Configuration** - Controlled cross-origin access

### API Gateway Features

- 🚀 **Reverse Proxy** - Single entry point for all API requests
- 🚀 **Health Monitoring** - Active health checks on backend services
- 🚀 **Request Logging** - Comprehensive request/response logging
- 🚀 **Header Injection** - X-Forwarded-Host and X-Gateway-RequestId
- 🚀 **Scalability** - Easy to add new backend services

### Backend Features

- 📊 **Full CRUD Operations** - Complete video game management
- 📊 **User Management** - Registration and authentication
- 📊 **Repository Pattern** - Clean separation of concerns
- 📊 **Service Layer** - Business logic isolation
- 📊 **Custom Middleware** - Exception handling and logging
- 📊 **Database Migrations** - Automatic schema management
- 📊 **Seed Data** - Pre-populated sample data

### Frontend Features

- 🎮 **User Authentication**
  - Login page with validation
  - Registration with email verification
  - Secure logout functionality
- 🎮 **Browse Page**
  - Search functionality (title, publisher, developer)
  - Genre filtering
  - Multi-column sorting (title, rating, date, genre)
  - Pagination with configurable page size
  - Responsive table design
  - Delete with confirmation
- 🎮 **Edit/Create Page**
  - Form validation (client & server)
  - Date picker for release date
  - Rating input (0-10 scale)
  - Error handling with user feedback
- 🎮 **Navigation**
  - Responsive header with user info
  - Protected routes
  - Clean logout button
  - Footer with branding

## Getting Started

### Prerequisites

- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **SQL Server Express or LocalDB**
- **Node.js (v18+)** and **npm**
- **Angular CLI** (`npm install -g @angular/cli`)

### Quick Start (All Services)

**Option 1: Using PowerShell**

```powershell
# Terminal 1 - Start Backend API
cd Backend\VideoGamesAPI
dotnet run

# Terminal 2 - Start API Gateway
cd Backend\VideoGamesGateway
dotnet run

# Terminal 3 - Start Frontend
cd Frontend\video-games-app
npm start
```

**Option 2: Using Bash**

```bash
# Terminal 1 - Start Backend API
cd Backend/VideoGamesAPI
dotnet run

# Terminal 2 - Start API Gateway
cd Backend/VideoGamesGateway
dotnet run

# Terminal 3 - Start Frontend
cd Frontend/video-games-app
npm start
```

**Access Points:**

- 🌐 **Frontend**: http://localhost:4200
- 🔌 **Gateway**: http://localhost:5100
- 🔧 **Backend API**: http://localhost:5000
- 📚 **API Docs**: http://localhost:5000/swagger

### Detailed Setup

#### 1. Backend API Setup

```bash
cd Backend/VideoGamesAPI

# Restore packages
dotnet restore

# Build project
dotnet build

# Run migrations (optional - auto-runs on startup)
dotnet ef database update

# Start API
dotnet run
```

**Backend API will:**

- ✅ Create database automatically
- ✅ Run migrations
- ✅ Seed sample data (5 games, 1 admin user)
- ✅ Start on http://localhost:5000

**Default Test User:**

- Username: `admin`
- Password: `Admin123!`

#### 2. API Gateway Setup

```bash
cd Backend/VideoGamesGateway

# Restore packages
dotnet restore

# Build project
dotnet build

# Start gateway
dotnet run
```

**Gateway will:**

- ✅ Start on http://localhost:5100
- ✅ Monitor backend health
- ✅ Route requests to backend
- ✅ Log all incoming requests

#### 3. Frontend Setup

```bash
cd Frontend/video-games-app

# Install dependencies
npm install

# Start development server
npm start
# or
ng serve
```

**Frontend will:**

- ✅ Start on http://localhost:4200
- ✅ Auto-reload on file changes
- ✅ Connect to gateway (http://localhost:5100)

### First Time Usage

1. Open browser to http://localhost:4200
2. Click **Register** to create an account
3. Fill in registration form
4. Login with your credentials
5. Browse, add, edit, and delete video games!

## API Endpoints

### Gateway Routes (Port 5100)

| Path                 | Proxied To  | Description              |
| -------------------- | ----------- | ------------------------ |
| `GET /`              | Gateway     | Gateway info and routes  |
| `GET /health`        | Gateway     | Health check status      |
| `/api/videogames/**` | Backend API | Video games endpoints    |
| `/api/auth/**`       | Backend API | Authentication endpoints |

### Authentication Endpoints (via Gateway)

| Method | Endpoint             | Description       | Auth Required |
| ------ | -------------------- | ----------------- | ------------- |
| POST   | `/api/auth/register` | Register new user | ❌            |
| POST   | `/api/auth/login`    | Login user        | ❌            |

**Register Request:**

```json
{
  "username": "johndoe",
  "email": "john@example.com",
  "password": "Password123!",
  "fullName": "John Doe"
}
```

**Login Request:**

```json
{
  "username": "johndoe",
  "password": "Password123!"
}
```

**Login Response:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "johndoe",
  "email": "john@example.com",
  "fullName": "John Doe"
}
```

### Video Games Endpoints (via Gateway)

| Method | Endpoint               | Description       | Auth Required |
| ------ | ---------------------- | ----------------- | ------------- |
| GET    | `/api/videogames`      | Get all games     | ❌            |
| GET    | `/api/videogames/{id}` | Get specific game | ❌            |
| POST   | `/api/videogames`      | Create new game   | ✅            |
| PUT    | `/api/videogames/{id}` | Update game       | ✅            |
| DELETE | `/api/videogames/{id}` | Delete game       | ✅            |

**VideoGame Model:**

```json
{
  "id": 1,
  "title": "The Legend of Zelda: Breath of the Wild",
  "publisher": "Nintendo",
  "developer": "Nintendo EPD",
  "genre": "Action-Adventure",
  "platform": "Nintendo Switch",
  "releaseDate": "2017-03-03T00:00:00",
  "rating": 9.7
}
```

## Database

### Connection String

Located in `Backend/VideoGamesAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=VideoGamesDB;Trusted_Connection=True;MultipleActiveResultSets=true;AttachDbFilename=|DataDirectory|VideoGamesDB.mdf"
  }
}
```

Database files are stored in `Backend/VideoGamesAPI/AppData/`

### Migrations

**Create new migration:**

```bash
cd Backend/VideoGamesAPI
dotnet ef migrations add MigrationName
```

**Update database:**

```bash
dotnet ef database update
```

**Remove last migration:**

```bash
dotnet ef migrations remove
```

### Seed Data

**Pre-seeded Video Games:**

1. The Legend of Zelda: Breath of the Wild (9.7)
2. God of War (9.5)
3. Elden Ring (9.4)
4. Minecraft (9.0)
5. The Witcher 3: Wild Hunt (9.3)

**Pre-seeded User:**

- Username: `admin`
- Email: `admin@videogames.com`
- Password: `Admin123!`
- Full Name: `System Administrator`

## Configuration

### Backend API (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=VideoGamesDB;..."
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "VideoGamesAPI",
    "Audience": "VideoGamesApp"
  }
}
```

### Gateway (appsettings.json)

```json
{
  "ReverseProxy": {
    "Routes": {
      "videogames-route": {
        "ClusterId": "videogames-cluster",
        "Match": {
          "Path": "/api/videogames/{**catch-all}"
        }
      },
      "auth-route": {
        "ClusterId": "videogames-cluster",
        "Match": {
          "Path": "/api/auth/{**catch-all}"
        }
      }
    },
    "Clusters": {
      "videogames-cluster": {
        "Destinations": {
          "destination1": {
            "Address": "http://localhost:5000"
          }
        },
        "HealthCheck": {
          "Active": {
            "Enabled": true,
            "Interval": "00:00:10",
            "Timeout": "00:00:05",
            "Policy": "ConsecutiveFailures",
            "Path": "/health"
          }
        }
      }
    }
  }
}
```

### Frontend Services

**Auth Service** (`src/app/services/auth.service.ts`):

```typescript
private apiUrl = 'http://localhost:5100/api/auth';
```

**Video Games Service** (`src/app/services/video-games.service.ts`):

```typescript
private apiUrl = 'http://localhost:5100/api/videogames';
```

## Testing

### Run Backend Tests

```bash
cd Backend/VideoGamesAPI.Tests
dotnet test
```

**Test Coverage:**

- ✅ Get all video games
- ✅ Get video game by ID (valid/invalid)
- ✅ Create video game
- ✅ Update video game (with validation)
- ✅ Delete video game (valid/invalid)
- ✅ Authentication tests
- ✅ Repository pattern tests

### Manual Testing

**Test Gateway Health:**

```bash
curl http://localhost:5100/health
```

**Test Backend API Health:**

```bash
curl http://localhost:5000/health
```

**Test Authentication:**

```bash
# Register
curl -X POST http://localhost:5100/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "email": "test@example.com",
    "password": "Test123!",
    "fullName": "Test User"
  }'

# Login
curl -X POST http://localhost:5100/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "password": "Test123!"
  }'
```

## Architecture Patterns

### Backend Patterns

- **Repository Pattern** - Data access abstraction
- **Service Layer** - Business logic separation
- **Dependency Injection** - Loose coupling
- **Middleware Pipeline** - Request/response processing
- **DTO Pattern** - Data transfer objects for API communication

### Frontend Patterns

- **Component-Based Architecture** - Reusable UI components
- **Service Layer** - Centralized API communication
- **Route Guards** - Navigation protection
- **HTTP Interceptors** - Request/response interception
- **Reactive Programming** - Observable-based data flow
- **Type Safety** - TypeScript interfaces

## Security Implementations

### Backend Security

✅ JWT token generation and validation  
✅ BCrypt password hashing (work factor: 11)  
✅ Model validation with data annotations  
✅ Input sanitization and length limits  
✅ SQL injection prevention (EF Core parameterization)  
✅ CORS configuration for specific origins

### Frontend Security

✅ Angular XSS protection (automatic sanitization)  
✅ Route guards for protected pages  
✅ HTTP interceptors for token injection  
✅ No unsafe HTML binding (`innerHTML`)  
✅ Type-safe data binding  
✅ Form validation

### Gateway Security

✅ Request logging with unique IDs  
✅ Health monitoring  
✅ Header injection for tracking  
✅ CORS policy enforcement

## Troubleshooting

### Backend Issues

**Issue:** Database connection fails  
**Solution:** Ensure SQL Server LocalDB is installed. Run: `SqlLocalDB.exe start MSSQLLocalDB`

**Issue:** Port 5000 already in use  
**Solution:** Change port in `Properties/launchSettings.json` and update gateway config

**Issue:** Migration errors  
**Solution:**

```bash
dotnet ef database drop --force
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Gateway Issues

**Issue:** Cannot reach backend  
**Solution:** Verify backend is running on port 5000. Check `appsettings.json` cluster configuration

**Issue:** Health checks failing  
**Solution:** Ensure backend `/health` endpoint is accessible

### Frontend Issues

**Issue:** Cannot connect to API  
**Solution:**

1. Verify gateway is running on port 5100
2. Check browser console for CORS errors
3. Verify service URLs in `auth.service.ts` and `video-games.service.ts`

**Issue:** Authentication not working  
**Solution:**

1. Check browser localStorage for currentUser
2. Verify JWT token is being sent in requests (Network tab)
3. Check token expiration

**Issue:** Build/serve errors  
**Solution:**

```bash
rm -rf node_modules package-lock.json
npm install
ng serve
```

### Common Errors

**CORS Error:**

```
Access to XMLHttpRequest at 'http://localhost:5100/api/auth/login' from origin
'http://localhost:4200' has been blocked by CORS policy
```

**Fix:** Ensure gateway CORS policy includes `http://localhost:4200`

**401 Unauthorized:**

```
GET http://localhost:5100/api/videogames/1 401 (Unauthorized)
```

**Fix:** Login first to get JWT token, or remove `[Authorize]` attribute if endpoint should be public

## Performance Considerations

- **Database Indexing** - Primary keys and foreign keys indexed
- **Async/Await** - All I/O operations are asynchronous
- **Connection Pooling** - EF Core connection pooling enabled
- **API Gateway** - Single entry point reduces CORS preflight requests
- **Lazy Loading** - Angular lazy loads routes
- **Tree Shaking** - Unused code removed in production build

## Development Workflow

### Adding a New Feature

1. **Backend:**
   - Create/modify models in `Models/`
   - Add migration: `dotnet ef migrations add FeatureName`
   - Update repositories in `Repositories/`
   - Update services in `Services/`
   - Add controller endpoints in `Controllers/`
   - Write tests in `VideoGamesAPI.Tests/`

2. **Frontend:**
   - Update models in `models/`
   - Update services in `services/`
   - Create/modify components
   - Update routing in `app-routing.module.ts`
   - Add route guards if needed

### Production Deployment

1. **Backend:**

```bash
dotnet publish -c Release
```

2. **Gateway:**

```bash
dotnet publish -c Release
```

3. **Frontend:**

```bash
ng build --configuration production
```

Update `appsettings.json` with production database connection and JWT settings.
Update frontend service URLs to point to production gateway.

## License

This is a demonstration project for educational purposes.

## Author

Created to demonstrate modern full-stack development with:

- Microservices architecture
- API Gateway pattern
- JWT authentication
- Clean architecture principles
- Security best practices
