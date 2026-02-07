# Student Management API (ASP.NET Core)

## 📌 Overview

This project is a **Student Management REST API** built using **ASP.NET Core Web API**.  
It implements full **CRUD (Create, Read, Update, Delete)** functionality using **in-memory data storage**, without relying on a database or service layer.

The primary goal of this project is to demonstrate **core Web API fundamentals**, clean controller logic, and proper RESTful API design.

---

## ⚙️ Tech Stack

- ASP.NET Core Web API  
- C#  
- RESTful APIs  
- In-memory data handling  
- Swagger / Scalar OpenAPI  

---

## ✨ Features

- Create, retrieve, update, and delete student records  
- In-memory storage using a static collection  
- RESTful routing with appropriate HTTP verbs  
- Proper HTTP status codes and responses  
- OpenAPI documentation for easy API testing  

---

## 📂 Project Structure

Dotnet_API_01
│
├── Controllers
│ └── StudentController.cs
│
├── Models
│ └── Student.cs
│
├── Program.cs
└── Dotnet_API_01.csproj


---

## 🔌 API Endpoints

| Method | Endpoint              | Description                  |
|-------:|-----------------------|------------------------------|
| GET    | `/api/student`        | Get all students             |
| GET    | `/api/student/{id}`   | Get student by ID            |
| POST   | `/api/student`        | Add a new student            |
| PUT    | `/api/student/{id}`   | Update an existing student   |
| DELETE | `/api/student/{id}`   | Delete a student             |

---

## 🧪 Sample Request (POST)

```json
{
  "name": "John Doe",
  "section": "A",
  "marks": 90
}
▶️ How to Run the Project
Using .NET CLI
Navigate to the project folder (where .csproj exists)

Run the application:

dotnet run
Open browser and navigate to:

https://localhost:<port>/swagger
⚠️ Important Notes
This application uses in-memory storage

All data is lost when the application restarts

The design is intended for learning and prototyping, not production use

🧠 Concepts Demonstrated
ASP.NET Core Web API fundamentals

Controller-based architecture

RESTful API principles

Model binding and routing

HTTP status codes and responses

In-memory data management

🔮 Future Enhancements
Introduce Service and Repository layers

Add DTOs and model validation

Integrate database using Entity Framework Core

Implement global exception handling and logging

👤 Author
Ananya Kumar Dhal
.NET Full-Stack Developer @ Mindtree
