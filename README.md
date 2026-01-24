# Grocery List Organizer – ASP.NET Core MVC

A full-stack web application that allows users to create, manage, and organize grocery lists with secure authentication and role-based access.

## 🔹 Features
- User registration & login (ASP.NET Identity)
- Create, edit, delete grocery items
- Role-based authorization (Admin/User)
- SQL Server database with Entity Framework Core
- Clean MVC architecture

## 🔹 Tech Stack
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server / LocalDB
- Razor Views
- Bootstrap

## 📸 Screenshots

### Login
![Login Page](GroceryListOrganizerProject/screenshots/login.png)

### Register
![Reigstration Page](GroceryListOrganizerProject/screenshots/register.png)

### Grocery Dashboard
![Grocery Dashboard](GroceryListOrganizerProject/screenshots/dashboard.png)

### Add Grocery Item
![Add Items](GroceryListOrganizerProject/screenshots/additem.png)

### Edit Grocery Item
![Edit Items](GroceryListOrganizerProject/screenshots/edititem.png)

### Remove Grocery Item
![Remove Items](GroceryListOrganizerProject/screenshots/removeitem.png)

## 🔹 How to Run Locally
```bash
dotnet restore
dotnet ef database update
dotnet run
