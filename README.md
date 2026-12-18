# VoltixStore — Electronics E-Commerce Web Application

VoltixStore is a full-stack electronics e-commerce web application where users can browse products, manage their shopping carts, and place orders. Administrators can manage inventory and orders through a role-based admin panel.

## Technologies Used
* **Backend:** C#, ASP.NET Core Razor Pages, Entity Framework Core
* **Authentication:** ASP.NET Core Identity (Role-based authorization)
* **Database:** Microsoft SQL Server (SSMS 2022)
* **Frontend:** HTML5, CSS3, JavaScript

## Key Features
* **User Authentication:** Registration, login, and secure session management.
* **Product & Order Flow:** Dynamic product listing, product details, cart management, and checkout workflow.
* **Admin Panel:** Protected dashboard for adding, updating, deleting products and tracking orders.
* **Database Architecture:** Relational database management using Entity Framework Core.

## Setup & Installation
1. Clone or download this repository.
2. Update the database connection string in `appsettings.json` to match your local SQL Server instance.
3. Run `Update-Database` in the Package Manager Console to apply migrations and create the database.
4. Open the solution in Visual Studio and run the project.
