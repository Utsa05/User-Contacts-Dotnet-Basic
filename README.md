# 📱 User Contact - .NET Basic API

A simple and clean **ASP.NET Core Web API** project demonstrating basic CRUD operations using a structured architecture.

---

## 🚀 Tech Stack

- Framework: ASP.NET Core  
- Language: C#  
- ORM: Entity Framework Core  
- Database: In-Memory Database (for development/testing)

---

## 📂 Project Structure

The project follows a clean and scalable architecture:

```
UserContactAPI/
│
├── Models/        # Domain models (Entities)
├── DTOs/          # Data Transfer Objects
├── Data/          # DbContext and database configuration
├── Interfaces/    # Contracts (interfaces)
├── Services/      # Business logic layer
├── Controllers/   # API endpoints
└── Program.cs     # Application entry point
```

---

## ⚙️ Getting Started

### 1️⃣ Create Project

```bash
dotnet new webapi -n UserContactAPI
cd UserContactAPI
```

---

### 2️⃣ Install Required Packages

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.InMemory
dotnet add package Microsoft.AspNetCore.Mvc
```

---

### 3️⃣ Restore Dependencies

```bash
dotnet restore
```

---

### 4️⃣ Run the Project

```bash
dotnet run
```

👉 API will run on:
```
http://localhost:5000
or
https://localhost:5001
```

---

## 🧱 Core Features

- Clean Architecture (Layered)
- Dependency Injection
- CRUD Operations
- DTO-based data handling
- In-Memory database support

---

## 🛠 Example Configuration

### DbContext Registration

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UserDb"));
```

---

## 📌 API Endpoints (Example)

| Method | Endpoint         | Description       |
|--------|----------------|---------------------|
| GET    | /api/user       | Get all users      |
| GET    | /api/user/{id}  | Get user by ID     |
| GET    | /api/user/Search?name=""             | 
| POST   | /api/user       | Create user        |
| PUT    | /api/user/{id}  | Update user        |
| DELETE | /api/user/{id}  | Delete user        |

---

## 📖 Learning Purpose

This project is ideal for:
- Beginners learning .NET Web API
- Understanding layered architecture
- Practicing CRUD operations

---

## 🤝 Contributing

Feel free to fork this repo and improve it. Pull requests are welcome!

---

## 📄 License

This project is open-source and available under the MIT License.
