# Company System — Company Management (MVC) 🏢

A backend-focused **Company Management System** built with **ASP.NET Core (MVC)** following Clean Architecture principles. This repository is a portfolio-ready project demonstrating real-world backend development, role-based access, and MVC views for administrative workflows.

**Live demo:** [http://c0mpanymvc.runasp.net/](http://c0mpanymvc.runasp.net/)
**Repository:** [https://github.com/Alsayedkabeil/Company.System](https://github.com/Alsayedkabeil/Company.System)

---

## 🚀 Quick summary

This project provides core company management capabilities: employee registration, department assignment, role-based authorization, and administrative views. The application focuses on producing clean, testable backend code while offering a simple MVC-based user interface for management tasks.

Ideal for showcasing backend skills during interviews, code reviews, and portfolio presentations.

---

## 🔧 Key Features

* Employee CRUD (Create / Read / Update / Delete)
* Department management
* Role-based access control (Admin / Manager / Employee)
* Authentication & Authorization (JWT + Identity or Cookie-based for MVC)
* MVC Views for admin workflows (Employee registration, listing, editing)
* RESTful APIs for integration with other clients
* Secure configuration handling (no secrets in source control)

---

## 🧱 Architecture & Design

The project follows **Clean Architecture** and SOLID principles:

* **Presentation Layer:** Company.Pro.API / Company.Pro.PL (MVC endpoints & Views)
* **Application Layer:** Use-cases, DTOs, and interfaces
* **Domain Layer:** Core entities and business rules
* **Infrastructure Layer:** EF Core, persistence, authentication providers

### Patterns used

* Repository Pattern
* Unit of Work
* Specification Pattern
* Dependency Injection

---

## 🛠️ Technology Stack

* **Framework:** ASP.NET Core (recommended: .NET 6/7/8)
* **ORM:** Entity Framework Core
* **Database:** SQL Server (example)
* **Auth:** ASP.NET Identity (Cookie or JWT)
* **Frontend:** Razor MVC Views
* **Tools:** Git, GitHub, Postman

---

## 📁 Project structure

```
Company.System/
├── Company.Pro.API         # MVC API project (entry)
├── Company.Pro.PL          # Presentation (Views)
├── Company.Pro.Application # Application logic (use-cases)
├── Company.Pro.Domain      # Domain entities & value objects
├── Company.Pro.Infrastructure # EF Core, Repositories, Migrations
└── tests/                  # Unit & integration tests
```

---

## ⚙️ Getting started (local)

### Prerequisites

* .NET SDK (recommended version in global.json)
* SQL Server (or LocalDB)
* Git

### Run locally

1. Clone the repo:

```bash
git clone https://github.com/Alsayedkabeil/Company.System.git
cd Company.System
```

2. Copy configuration:

```bash
cp appsettings.example.json appsettings.json
# or create appsettings.json manually from example
```

3. Update connection string in `appsettings.json` with your DB credentials. Use placeholders like `your_server`, `your_db`, `your_user`, `your_password`.

4. Apply EF Core migrations and seed sample data:

```bash
# from the Infrastructure or API project directory
dotnet ef database update
# (optional) run any seeder included in the project
```

5. Run the project:

```bash
cd Company.Pro.API
dotnet run
```

Open the app in your browser at `https://localhost:{port}` or the configured BaseUrl.

---

## 🔐 Configuration & Secrets

* **Never** commit real secrets or keys. Use environment variables or user secrets.
* Example environment variables:

```
ConnectionStrings__DefaultConnection=Server=your_server;Database=your_db;User Id=your_user;Password=your_password;
JwtOptions__SecretKey=your_jwt_secret_key_min_32_chars
```

---

## 💾 Database & Seeding

* The project includes EF Core migrations. To add migrations:

```bash
dotnet ef migrations add <MigrationName> -p Company.Pro.Infrastructure -s Company.Pro.API
```

* To update database:

```bash
dotnet ef database update -p Company.Pro.Infrastructure -s Company.Pro.API
```

* If the solution includes a data seeder, run it after migrations to load demo employees, departments, and roles.

---

## 🧪 Testing

* Unit tests and integration tests (if present) are located in the `tests/` folder.
* Run all tests:

```bash
dotnet test
```

---

## 🔁 Git workflow & Branching

Recommended workflow used in this project:

* `dev` branch → active development
* `master` branch → stable production-ready code

Basic flow:

```bash
git checkout dev
# work and commit
git checkout master
git merge dev
git push
```

---

## 🚀 Deployment / Demo

A free demo is available at: [http://c0mpanymvc.runasp.net/](http://c0mpanymvc.runasp.net/)
(Hosted on a free ASP.NET hosting platform — suitable for demos; *do not use for sensitive data*.)

---

## 🧾 What this project demonstrates (for recruiters)

* Practical backend engineering with ASP.NET Core
* Clean Architecture applied to a real domain
* Role-based auth and secure configuration
* Building maintainable MVC applications that integrate with APIs

---

## 📌 Short description for CV (one-liner)

**Company Management System** — Backend-focused ASP.NET Core MVC application demonstrating employee, department, and role management with secure authentication and clean architecture.

---

## 🔖 GitHub Tagline (choose one)

* `Company Management MVC | ASP.NET Core · EF Core · Identity`
* `Backend-focused Company Management System (MVC) — Clean Architecture`

Set these under the repository **About → Description** and add topics:

```
aspnet-core, mvc, ef-core, identity, clean-architecture, backend
```

---

## 📞 Contact / Author

**Alsayed Kabeil** — Backend .NET Developer
GitHub: [https://github.com/Alsayedkabeil](https://github.com/Alsayedkabeil)

---

## ✅ Next steps I can help with

* Add a polished `LICENSE` file (MIT recommended)
* Create a short CV project paragraph (tailored for job applications)
* Generate a LinkedIn post for this project (English & Arabic)

If you want any of these, tell me which and I’ll prepare them now.
