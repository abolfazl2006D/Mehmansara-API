# Mehmansara API 🏨

A RESTful Web API for hotel and guesthouse management, reservation handling, and online payments, built with **ASP.NET Core** and **Entity Framework Core**.

## 🚀 Overview

Mehmansara API is a backend application designed to manage guesthouse operations, including room management, user authentication, booking processes, and payment handling.

The project focuses on building a secure, maintainable, and scalable backend architecture using modern .NET technologies.

## ✨ Features

- **Authentication & Authorization:** JWT-based authentication with role-based access control.
- **User Management:** User registration, login, and profile management.
- **Room Management:** Create, update, retrieve, and manage rooms.
- **Booking System:** Room reservations and booking management.
- **Payment Integration:** Zarinpal payment gateway integration.
- **Commission Management:** Automatic calculation and tracking of a 30% commission.
- **Secure Password Storage:** Password hashing using BCrypt.
- **Admin Dashboard:** Administrative operations and management.
- **Database Management:** Entity Framework Core migrations.
- **API Documentation:** Swagger / OpenAPI support.
- **Rate Limiting:** Protection against excessive API requests.
- **Input Validation & Exception Handling:** Improved API reliability and error management.

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| C# | Programming Language |
| ASP.NET Core Web API | Backend Framework |
| Entity Framework Core | ORM |
| SQL Server | Database |
| JWT | Authentication |
| BCrypt | Password Hashing |
| Zarinpal | Payment Gateway |
| Swagger / OpenAPI | API Documentation |
| Visual Studio | Development Environment |

## 📁 Project Structure

```text
Mehmansara/
├── Controllers/
├── Data/
├── Dtos/
├── Migrations/
├── Models/
├── Properties/
├── Services/
│   └── Interfaces/
├── Program.cs
└── appsettings.json

PasswordHashGenerator/
Mehmansara.slnx
```

## ⚙️ Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server
- Visual Studio 2022 or later

### Installation

1. Clone the repository:

```bash
git clone https://github.com/abolfazl2006D/Mehmansara-API.git
```

2. Navigate to the project directory:

```bash
cd Mehmansara-API
```

3. Configure your database connection string in `appsettings.json`.

4. Apply Entity Framework Core migrations:

```bash
dotnet ef database update --project Mehmansara/Mehmansara.csproj
```

5. Run the application:

```bash
dotnet run --project Mehmansara/Mehmansara.csproj
```

6. Open Swagger in your browser to explore and test the API endpoints.

## 💳 Payment Information

The project includes Zarinpal payment gateway integration and commission management.

Development payment simulation is available for testing payment workflows. Live payment processing requires valid Zarinpal merchant credentials and callback configuration.

## 🔐 Security

- JWT authentication
- Role-based authorization
- BCrypt password hashing
- API rate limiting
- Input validation
- Centralized exception handling

**Important:** Never commit real passwords, API keys, JWT secrets, or payment credentials to the repository.

## 🎯 Project Goals

This project was developed to practice and demonstrate backend development skills, including:

- RESTful API design
- Clean separation of responsibilities
- Database design and relationships
- Authentication and authorization
- Payment processing workflows
- Secure backend development
- Working with external services

## 👨‍💻 Author

**Abolfazl Delavar**

GitHub: [@abolfazl2006D](https://github.com/abolfazl2006D)

---

⭐ If you find this project interesting, feel free to explore the repository!
