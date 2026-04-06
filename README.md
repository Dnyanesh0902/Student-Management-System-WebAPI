# Student Management System – ASP.NET Core Web API

## 📌 Project Overview

This project is a **Student Management System API** built using **ASP.NET Core Web API**.
It allows users to manage student records with secure authentication using **JWT Tokens**.

The API supports CRUD operations for students and follows a **Layered Architecture** using Controller, Service, and Repository patterns.

---

## 🚀 Features

* Student CRUD APIs
* JWT Authentication
* Password Hashing using BCrypt
* Swagger API Documentation
* Global Exception Handling Middleware
* Logging using Serilog
* SQL Server Database
* Layered Architecture (Controller → Service → Repository)

---

## 🛠 Technologies Used

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* BCrypt Password Hashing
* Swagger (Swashbuckle)
* Serilog Logging
* Docker (for SQL Server)

---

## 📂 Project Structure

```
Student_Management_System
│
├── Controllers
│   ├── AuthController.cs
│   └── StudentController.cs
│
├── Services
│   ├── IStudentService.cs
│   └── StudentService.cs
│
├── Repositories
│   ├── IStudentRepository.cs
│   └── StudentRepository.cs
│
├── Models
│   ├── Student.cs
│   ├── User.cs
│   └── LoginModel.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Middleware
│   └── ExceptionMiddleware.cs
│
└── Program.cs
```

---

## 🗄 Database Schema

### Student Table

| Column      | Type     |
| ----------- | -------- |
| Id          | int      |
| Name        | nvarchar |
| Email       | nvarchar |
| Age         | int      |
| Course      | nvarchar |
| CreatedDate | datetime |

---

## 🔐 Authentication Flow

1. Register User
2. Login User
3. Receive JWT Token
4. Use Token in Authorization Header

Example:

```
Authorization: Bearer YOUR_TOKEN
```

---

## 📡 API Endpoints

### Authentication

**Register**

```
POST /api/auth/register
```

**Login**

```
POST /api/auth/login
```

---

### Student APIs (Protected)

**Get All Students**

```
GET /api/student
```

**Get Student By Id**

```
GET /api/student/{id}
```

**Add Student**

```
POST /api/student
```

**Update Student**

```
PUT /api/student
```

**Delete Student**

```
DELETE /api/student/{id}
```

---

## ▶ How to Run the Project

### 1️⃣ Clone Repository

```
git clone https://github.com/Dnyanesh0902/Student-Management-System-WebAPI.git
```

---

### 2️⃣ Navigate to Project

```
cd Student_Management_System
```

---

### 3️⃣ Run Migrations

```
dotnet ef database update
```

---

### 4️⃣ Run Project

```
dotnet run
```

---

### 5️⃣ Open Swagger

```
https://localhost:7204/swagger
```

---

## 🧪 Testing APIs

Use **Swagger UI** to test APIs.

1. Register a user
2. Login to get JWT token
3. Click **Authorize** in Swagger
4. Add token:

```
Bearer YOUR_TOKEN
```

5. Access Student APIs

---

## 👨‍💻 Author

**Dnyaneshwar Kokate**

Full Stack Developer (ASP.NET Core, Angular)

---
