# SchoolHub

SchoolHub is a school management system built with .NET. It helps manage
students, teachers, grades, attendance, enrollments, and user accounts,
with role-based access for each type of user.

## Features
- Student and teacher management
- Grades and attendance tracking
- Course enrollments
- User authentication with roles (for example, admin, teacher, student)

## Tech Stack
- C#
- .NET
- Entity Framework Core
- SQL Server

## Getting Started

### Prerequisites
- .NET SDK
- SQL Server (local or remote instance)

### Installation
1. Clone the repository:
   `git clone https://github.com/angel-hernandez-dev/SchoolHub.git`
2. Open the project folder:
   `cd SchoolHub`
3. Update the connection string in `appsettings.json` so it points to
   your SQL Server instance.
4. Create the database:
   `dotnet ef database update`
5. Run the project:
   `dotnet run`

## Database
The relational database stores students, teachers, courses, grades,
attendance records, enrollments, and users with their roles. It is
managed with Entity Framework Core.

## What I Learned
- Designing a relational database and modeling its relationships
- Implementing role-based access control
- Structuring a .NET project with Entity Framework Core

## Author
Angel Miguel Hernandez Lora
GitHub: [angel-hernandez-dev](https://github.com/angel-hernandez-dev)
