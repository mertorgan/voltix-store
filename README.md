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

## Screenshots
<img width="882" height="906" alt="image" src="https://github.com/user-attachments/assets/147c0a19-dcbf-4b5d-9758-32bf458df7e0" />
<img width="1341" height="915" alt="image" src="https://github.com/user-attachments/assets/632b3fa1-e6ff-4bad-88e3-f59990fbd6f8" />
<img width="1352" height="911" alt="image" src="https://github.com/user-attachments/assets/3a6b6352-2b00-4fb9-91e4-4fad5184fb03" />
<img width="1340" height="909" alt="image" src="https://github.com/user-attachments/assets/7109b60c-06b6-43c0-928d-6d4e3674bb95" />
<img width="1373" height="906" alt="image" src="https://github.com/user-attachments/assets/471c480e-c68d-490c-9a17-59c81949af04" />



## Setup & Installation
1. Clone or download this repository.
2. Update the database connection string in `appsettings.json` to match your local SQL Server instance.
3. Run `Update-Database` in the Package Manager Console to apply migrations and create the database.
4. Open the solution in Visual Studio and run the project.
