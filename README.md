# Task Manager - Technical Assessment Solution

This application was built as a solution for a technical assessment. It implements a task management application following a clean architecture using .NET 9, React (TypeScript), CQRS, DDD, and is fully containerized with Docker.

## Architecture

The solution is organized into several distinct projects for a clear separation of concerns:

***Backend/src/Domain:** Contains the entities, business rules, and domain events.
***Backend/src/Application:** Implements the application logic using the CQRS pattern with MediatR and validation with FluentValidation.
***Backend/src/Infrastructure:** Manages data persistence with Entity Framework Core.
***Backend/src/API:** Exposes a REST API to interact with the application.
***Frontend:** A reactive user interface built with React and TypeScript.

## Prerequisites

*   Docker Desktop installed and running.
*   .NET 9 SDK (required for the EF Core migration command).
*   Node.js and npm (to run the frontend).

##  How to Launch the Project

The complete backend environment (API + Database) is containerized with Docker for easy setup.

### 1. Clone the Repository
```bash
git clone https://github.com/ImadRhaz/Hahn-DotNet-Technical-Challenge.git
cd Hahn-DotNet-Technical-Challenge
```

### 2. Launch the Backend Environment with Docker
From the project root, run the following command. This will build the API image and start the containers.

```bash
docker-compose up --build
```
Wait for the logs to stabilize and for the API and database to indicate they have started.

### 3. Apply the Database Migration
Important: The first time you launch the application, the database will be empty. You must apply the migration to create the necessary tables.

Open a new terminal and, from the project root, run the command:

```bash
dotnet ef database update --project Backend/src/API --startup-project Backend/src/API
```

### 4. Launch the Frontend
Open a third terminal to run the user interface.

```bash
# Navigate to the frontend directory
cd Frontend

# Install dependencies (only required the first time)
npm install

# Start the development server
npm start
```

## Accessing the Application

* Frontend / Main Application: http://localhost:3000
* Backend API Swagger UI (Documentation): http://localhost:8080/swagger

---


