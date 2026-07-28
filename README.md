# Task Manager

A simple Task Manager Composed of Projects and its related Tasks

## Tech Stack

### Backend
- ASP.NET Core 10 Web API
- Entity Framework Core (Code First)
- SQL Server
- FluentValidation
- AutoMapper
- Clean Architecture
- Repository Pattern

### Frontend
- Angular 17
- Bootstrap 5
- Template Driven Forms
- SweetAlert2 for alerting success, failure, error messages

---

# Features

## Projects

- View all projects
- Create a project
- Edit a project
- Delete a project

## Tasks

- View tasks for a project
- Create a task
- Edit a task
- Delete a task
- Change task status
- Filter tasks by status (API)

---

# Project Structure

Backend

```
TaskManager

Core
-- TaskManager.Domain
-- TaskManager.Application

Infrastructure

-- TaskManager.Persistence

Presentation

-- TaskManager.Presentation
```

Frontend

```
TaskManager.UI

src

-- core
-- features
   --- projects
   --- task-items
--- shared
```

---

# How to Run

## 1. Clone the repository

```bash
git clone https://github.com/MahmoudAlameen/TaskManager.git
```

---

## 2. Backend

Open the solution in Visual Studio.

Update the connection string in 

```
appsettings.json
```

Run the API (click the run button, once the app run it will open swagger page containing all apis ).

if you want to test the global exception handling enter  Id does not exist in db while testing api (get project by id) /api/projects/{id}  , 
it should return 404 with response like that
 {
  "title": "Resource Not Found",
  "status": 404,
  "detail": "Project with id '6' was not found."
}

The database migrations are applied automatically at startup (you do not need to run migration manually).

Swagger

```
http://localhost:5234/swagger/index.html
```

---

## 3. Frontend

Install dependencies
-- go to the TaskManagerFrontend
```bash  / terminal in vs code and run 
npm install
```

Run Angular
--- go to the app folder in vs code terminal or in cmd and run 
```bash
ng serve -o
```

Application URL

```
http://localhost:4200
```

---

# Database

- SQL Server
- Entity Framework Core Code First
- Migrations included

---

# API Endpoints

## Projects

GET

```
/api/projects
```

GET

```
/api/projects/{id}
```

POST

```
/api/projects
```

PUT

```
/api/projects/{id}
```

DELETE

```
/api/projects/{id}
```

GET

```
/api/projects/{projectId}/tasks
```

---

## Task Items

GET

```
/api/task-items
```

GET

```
/api/task-items/{id}
```

GET

```
/api/task-items?status=Done
```

POST

```
/api/task-items
```

PUT

```
/api/task-items/{id}
```

DELETE

```
/api/task-items/{id}
```

---

# Design Decisions

- Implemented  Clean Architecture.
- Used Repository Pattern with Unit of Work.
- Business logic is encapsulated in the Service Layer.
- Entity Framework Core Code First with Fluent API configurations.
- FluentValidation is used for request validation.
- Global exception handling implemented using ProblemDetails.
- AutoMapper is used for mapping between entities and DTOs.
- Dependency Injection is used throughout the application.
- Project and Task logic are separated to make the application easier to evolve into independent services if needed.

---

# Future Improvements

If more time were available, I would add:

- Authentication and Authorization (JWT)
- Pagination
- Searching and Sorting
- Logging using Serilog
- Unit Tests
- Caching
---

# Author

Mahmoud Mohamed Alameen