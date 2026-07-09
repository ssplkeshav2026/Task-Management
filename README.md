# Task-Management

# Task Management System

A Task Management System built using **ASP.NET Core MVC**, **Entity Framework Core**, and **ASP.NET Core Identity**. This project is being developed to learn authentication, authorization, CRUD operations, and role-based access control in ASP.NET Core.


##  Project Status

-- Project is currently under development.

Completed so far:

- ASP.NET Core MVC project setup
- Entity Framework Core configuration
- ASP.NET Core Identity configuration
- SQL Server integration
- Custom ApplicationUser class
- Database Seeder (DbSeeder)
- User Registration
- User Login
- Identity Authentication
- ViewModels
- Project, Task, and Status models


#  Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity

---

#  Installed NuGet Packages

```powershell
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Microsoft.EntityFrameworkCore.Design
Microsoft.AspNetCore.Identity.EntityFrameworkCore

#  Project Structure

TaskManagementSystem
│
├── Controllers
│   └── HomeController
│
├── Data
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
│
├── Models
│   ├── ApplicationUser.cs
│   ├── Project.cs
│   ├── ProjectTask.cs
│   ├── TaskProgressStatus.cs
│   └── ErrorViewModel.cs
│
├── ViewModels
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── ProjectViewModel.cs
│   ├── TaskCreateViewModel.cs
│   └── TaskStatusUpdateViewModel.cs
│
├── Services
│
├── Views
│
├── Program.cs
└── appsettings.json


# Authentication

Implemented using ASP.NET Core Identity.

### Features

- User Registration
- User Login
- Logout
- Password Hashing
- Identity Authentication

---

# 👥 Roles

Current Roles

- Admin
- User

Roles are automatically created using **DbSeeder**.

---

#  Database Seeder

A DbSeeder class has been implemented to:

- Create default roles
- Create default admin user
- Assign Admin role to the default user

Default Admin Account

Email : admin@gmail.com
Password : Admin@123
Role : Admin

# Models
Current models available:
- ApplicationUser
- Project
- ProjectTask
- TaskProgressStatus


#  ViewModels
- LoginViewModel
- RegisterViewModel
- ProjectViewModel
- TaskCreateViewModel
- TaskStatusUpdateViewModel

ViewModels are used to transfer data between Controllers and Views.

# Database

Database Provider
- SQL Server

ORM
- Entity Framework Core

## Apply Migration
add-migration dbinit
Update-Database


## 1. HomeController

Implemented the following actions:

- Login (GET & POST)
- Logout
- AccessDenied

## 2. Controller

Created ProjectController.
Created DashboardController.
Created HomeController

## 3. IService

Created IProjectService
Created IUserService

## 4. Service

Implemented IProjectService.
Implemented IUserService.

## 5. Dependency Injection Registration

Registered services inside Program.cs.

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();

# Project Structure

Controllers
│
├── HomeController
├── DashboardController
└── ProjectController

Services
│
├── IUserService
├── UserService
├── IProjectService
└── ProjectService




# Controllers
Created TasksController.


## IService
Created ITaskService

## Service
Implemented ITaskService.

# DbSeeder
Add Member

##  Dependency Injection Registration

Registered services inside Program.cs.

builder.Services.AddScoped<ITaskService, TaskService>();

#Views

   Views
    └── Home
        ├── Login.cshtml
        └── Register.cshtml



# Views Structure

Views
│
├── Home
│   └── AccessDenied.cshtml
│
├── Projects
│   ├── Create.cshtml
│   ├── Delete.cshtml
│   ├── Details.cshtml
│   ├── Edit.cshtml
│   └── Index.cshtml
│
├── Tasks
│   ├── Create.cshtml
│   ├── Delete.cshtml
│   ├── Edit.cshtml
│   ├── Index.cshtml
│   └── MyTasks.cshtml
│
├── Dashboard
│   └── Members.cshtml
│
└── Shared
    └── Layout.cshtml

## Added navigation links in the Navbar

- Dashboard
- Projects
- Tasks
- Members
-My Tasks
-Login
-Logout
-Register

## Added Exception handling and ModelState Error  in Contollers are:
-HomeController
-DashboardController
-ProjectsController
-TasksController