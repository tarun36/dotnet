# TechVibe E-Commerce Application

A modern ASP.NET Core MVC e-commerce application with a professional admin panel for managing banners, menus, and content.

## 🚀 Getting Started

### Prerequisites

- **Visual Studio 2022** OR **VS Code**
- **.NET 8.0 SDK**
- **SQL Server LocalDB** (usually included with Visual Studio)

---

## 🎯 Setup with Visual Studio 2022

### 1. Clone and Open Project

```bash
git clone [repository-url]
```

- Open **Visual Studio 2022**
- Select **"Open a project or solution"**
- Navigate to `Group5ECommerceApp/Group5ECommerceApp.sln`
- Click **Open**

### 2. Restore Packages

- Visual Studio will automatically restore NuGet packages
- If not, right-click solution → **"Restore NuGet Packages"**

### 3. Setup Database

- Open **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console)
- Run these commands:

```powershell
Update-Database
```

**Note**: The database already includes seed data for menus and banners.

### 4. Run the Application

- Press **F5** or click **"Start Debugging"**
- Or press **Ctrl+F5** for "Start Without Debugging"

### 5. Access the Application

- **Frontend**: `https://localhost:7xxx` (port will be shown in browser)
- **Admin Panel**: `https://localhost:7xxx/Admin`

---

## 💻 Setup with VS Code

### 1. Clone and Open Project

```bash
git clone [repository-url]
cd Group5ECommerceApp
code .
```

### 2. Install Required Extensions

- **C# Dev Kit** (recommended)
- **C#** extension by Microsoft

### 3. Restore Packages

```bash
dotnet restore
```

### 4. Setup Database

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```

**Note**: The database already includes seed data for menus and banners.

### 5. Run the Application

```bash
dotnet run
```

- Or press **Ctrl+F5** if using C# Dev Kit

### 6. Access the Application

- **Frontend**: `https://localhost:7xxx` (check terminal for exact port)
- **Admin Panel**: `https://localhost:7xxx/Admin`

---

## ⚡ Quick Commands Reference

### Database Commands

```bash
# Update database (includes seed data)
dotnet ef database update

# Create new migration (if schema changes)
dotnet ef migrations add MigrationName

# Remove last migration
dotnet ef migrations remove
```

### Seed Data

The application includes pre-seeded data:

- **Menus**: Home, Shop(old html), Shop(To Do) with Top/Bottom navigation types
- **Banners**: Welcome banner with slider position

### Development Commands

```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Run with hot reload
dotnet watch run
```

---

## 🌐 Application URLs

Once running, access:

- **🏠 Homepage**: `https://localhost:7xxx`
- **⚙️ Admin Dashboard**: `https://localhost:7xxx/Admin`
