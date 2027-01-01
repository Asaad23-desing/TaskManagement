# Task Management API

A RESTful Task Management API built with ASP.NET Core Web API, Entity Framework Core, and Microsoft SQL Server.

The application allows users to register, log in, and securely manage their own tasks using JWT-based authentication.

## Features

### Authentication
- User registration and login.
- JWT Bearer authentication.
- Secure password hashing.
- Unique username and email validation.
- JWT claims containing UserId, Username, and Email.

### Task Management
- Create, retrieve, update, and delete tasks.
- Filter tasks by title and status.
- Validate task start and due dates.
- Validate task status.
- Restrict task access to the authenticated owner.

### Database
- Microsoft SQL Server.
- Entity Framework Core Code First.
- Database migrations.
- Foreign key relationships.
- Unique database indexes.
- Automatic lookup data seeding.

### Security
- Protected task endpoints.
- User-specific data isolation.
- Secure JWT key storage using .NET User Secrets.
- Centralized exception handling.
- Request validation using DTOs and Data Annotations.

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core Web API | RESTful API development |
| C# | Programming language |
| Entity Framework Core | Object-relational mapping |
| Microsoft SQL Server | Relational database |
| JWT Bearer | Authentication and authorization |
| Swagger / OpenAPI | API documentation and testing |
| ASP.NET Core PasswordHasher | Secure password hashing |
| LINQ | Database querying |

## Project Structure

```
TaskManagement.Api/
├── Controllers/
│   ├── AuthController.cs
│   └── TasksController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── Auth/
│   │   ├── SignupDto.cs
│   │   ├── LoginDto.cs
│   │   ├── UserDto.cs
│   │   └── TokenDto.cs
│   └── Tasks/
│       ├── CreateTaskDto.cs
│       ├── UpdateTaskDto.cs
│       ├── TaskCriteriaDto.cs
│       └── TaskResponseDto.cs
├── Exceptions/
│   └── ApiException.cs
├── Middleware/
│   └── ExceptionMiddleware.cs
├── Models/
│   ├── User.cs
│   ├── Lookup.cs
│   └── TaskItem.cs
├── Services/
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   ├── ITaskService.cs
│   │   └── ITokenService.cs
│   ├── AuthService.cs
│   ├── TaskService.cs
│   └── TokenService.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── TaskManagement.Api.csproj
```

## Database Design

The database consists of three main tables.

### Users

| Property | Data Type |
|---|---|
| Id | long |
| Username | string |
| Email | string |
| HashedPassword | string |

### Lookups

| Property | Data Type |
|---|---|
| Id | long |
| MajorCode | int |
| MinorCode | int |
| Name | string |

### Tasks

| Property | Data Type |
|---|---|
| Id | long |
| Title | string |
| Description | string (nullable) |
| FromDate | DateTime |
| ToDate | DateTime |
| StatusId | long (Foreign Key) |
| UserId | long (Foreign Key) |

### Database Relationships

- One User can have many Tasks.
- Each Task belongs to one User.
- Each Task references one Lookup status.
- Username and Email are unique.

## Task Statuses

The following lookup values are seeded using Entity Framework Core.

| Id | MajorCode | MinorCode | Name |
|---|---|---|---|
| 1 | 1 | 0 | Task Status |
| 2 | 1 | 1 | Initiated |
| 3 | 1 | 2 | In Progress |
| 4 | 1 | 3 | Completed |
| 5 | 1 | 4 | Cancelled |

The Task Status category is not a selectable task status.

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/auth/Signup | Register a new user |
| POST | /api/auth/Login | Authenticate and generate JWT token |

### Tasks

All task endpoints require a valid JWT Bearer token.

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/tasks/GetByCriteria | Retrieve and filter user tasks |
| GET | /api/tasks/GetById/{id} | Retrieve a specific task |
| POST | /api/tasks/Add | Create a new task |
| PUT | /api/tasks/Update | Update an existing task |
| DELETE | /api/tasks/Delete/{id} | Delete an existing task |

## Getting Started

### Prerequisites

- .NET 8 SDK or a compatible development environment.
- Microsoft SQL Server.
- SQL Server Management Studio (optional).
- Visual Studio or Visual Studio Code.

### 1. Restore Dependencies

Run the following command inside the API project directory:

```bash
dotnet restore
```

### 2. Configure the Database

Update the connection string in `appsettings.json` according to your SQL Server instance.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Configure JWT Secret Key

Open PowerShell inside the API project directory.

```powershell
dotnet user-secrets init

$key = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($key)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($key))
$rng.Dispose()
```

The JWT signing key is stored locally and must not be committed to source control.

### 4. Apply Database Migrations

Open the Package Manager Console in Visual Studio and run:

```powershell
Update-Database
```

This creates the database schema, relationships, and lookup seed data.

### 5. Run the Application

```bash
dotnet run
```

Run the application in the Development environment and navigate to `/swagger` using the local application URL.

## API Usage Examples

### Register a User

**POST /api/auth/Signup**

```json
{
  "username": "TestUser",
  "email": "test@example.com",
  "password": "Test@123"
}
```

### Login

**POST /api/auth/Login**

```json
{
  "email": "test@example.com",
  "password": "Test@123"
}
```

Copy the returned JWT token and use the Authorize button in Swagger to access protected endpoints.

### Create a Task

**POST /api/tasks/Add**

```json
{
  "title": "Implement Authentication",
  "description": "Implement JWT authentication",
  "fromDate": "2027-01-01T09:00:00",
  "toDate": "2027-01-10T17:00:00",
  "statusId": 2
}
```

### Filter Tasks

```
GET /api/tasks/GetByCriteria?Title=Authentication&StatusId=2
```

### Update a Task

**PUT /api/tasks/Update**

```json
{
  "id": 1,
  "title": "Implement Authentication",
  "description": "Authentication completed",
  "fromDate": "2027-01-01T09:00:00",
  "toDate": "2027-01-10T17:00:00",
  "statusId": 4
}
```

### Delete a Task

```
DELETE /api/tasks/Delete/1
```

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Successful request |
| 201 Created | Resource successfully created |
| 204 No Content | Resource successfully deleted |
| 400 Bad Request | Invalid input or task ownership violation |
| 401 Unauthorized | Missing or invalid authentication |
| 404 Not Found | Requested task does not exist |
| 500 Internal Server Error | Unexpected server error |

## Testing

The API was manually tested using Swagger and SQL Server Management Studio.

| Test Category | Result |
|---|---|
| User Registration | Passed |
| Duplicate Email Validation | Passed |
| Duplicate Username Validation | Passed |
| User Login | Passed |
| Invalid Password Validation | Passed |
| JWT Authentication | Passed |
| Task Creation | Passed |
| Task Retrieval | Passed |
| Task Filtering | Passed |
| Task Update | Passed |
| Task Deletion | Passed |
| Date Validation | Passed |
| Status Validation | Passed |
| User Ownership Protection | Passed |
| Unauthorized Access Protection | Passed |
| Password Hashing | Passed |
| Database Foreign Keys | Passed |
| Lookup Data Seeding | Passed |

**Total manual test cases: 34/34 passed.**

## Security Considerations

- Passwords are never stored as plain text.
- JWT authentication is required for all task operations.
- Users can only retrieve and manage their own tasks.
- Task ownership is determined using the authenticated UserId claim.
- Attempts to access another user's task return HTTP 400 Bad Request, as required by the assignment.
- Sensitive authentication credentials are excluded from source control.

## Project Objective

This project demonstrates practical knowledge of:

- ASP.NET Core Web API development.
- RESTful API principles.
- JWT authentication and authorization.
- CRUD operations.
- Relational database design.
- Entity Framework Core Code First.
- Dependency injection.
- Service-based architecture.
- DTO-based request and response handling.
- Input validation and exception handling.

## Project Status

Completed — All required functionality has been implemented and manually tested.