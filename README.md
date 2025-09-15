# ?? RestApiDemo: A Modern ASP.NET Core REST API

Welcome to **RestApiDemo**! This is a robust and scalable RESTful API built with the latest .NET technologies. It serves as a backend for a simple Point of Sale (POS) or e-commerce system, managing products, categories, customers, and sales.

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=asp.net&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=.net&logoColor=white)

---

##  Features

This API provides a solid foundation for a sales management application with the following features:

* **??? Product Management:** Full CRUD operations for products, including details like name, price, and associated category.
* **?? Category Management:** Organize products with categories, also with full CRUD functionality.
* **?? Customer Management:** Keep track of your customers with create, read, update, and delete operations.
* **?? Sales Tracking:** Record sales transactions, linking customers to the products they've purchased.
* **?? Dashboard:** A home controller to display a summary dashboard with key metrics.

---

##  Tech Stack

This project is built using a modern .NET stack, ensuring high performance and maintainability.

* **Framework:** ASP.NET Core
* **Language:** C#
* **Database:** Entity Framework Core with migrations for database management. The database provider can be configured (e.g., SQL Server, PostgreSQL, SQLite).
* **Architecture:** Follows a service-oriented architecture to separate business logic from the API controllers.
* **Frontend:** Includes basic MVC views using Razor for simple testing and interaction with the API.

---

## ?? Getting Started

To get a local copy up and running, follow these simple steps.

### Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
* A code editor like [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
* A database server (e.g., SQL Server, PostgreSQL, or even SQLite for easy setup)

### Installation

1.  **Clone the repository:**
    ```sh
    git clone [https://github.com/sengbuntheng/restapidemo.git](https://github.com/sengbuntheng/restapidemo.git)
    cd restapidemo
    ```

2.  **Configure your database connection:**
    * Open `RestApiDemo/appsettings.json`.
    * Modify the `ConnectionStrings` section to point to your database.

3.  **Apply database migrations:**
    * Open a terminal in the `RestApiDemo` project folder.
    * Run the following command to create and update your database schema:
        ```sh
        dotnet ef database update
        ```

4.  **Run the application:**
    * You can run the project from your IDE or use the .NET CLI:
        ```sh
        dotnet run --project RestApiDemo
        ```

The API will now be running and accessible at `http://localhost:<port>`.

---

## Endpoints

Here are the primary endpoints available in the API:

### Products

* `GET /Product`: Get a list of all products.
* `GET /Product/Details/{id}`: Get a specific product by its ID.
* `POST /Product/Create`: Create a new product.
* `PUT /Product/Edit/{id}`: Update an existing product.
* `DELETE /Product/Delete/{id}`: Delete a product.

### Categories

* `GET /Category`: Get all categories.
* `POST /Category/Create`: Create a new category.
* And more for details, edit, and delete.

### Customers

* `GET /Customers`: Get all customers.
* `POST /Customers/Create`: Create a new customer.
* And more for details, edit, and delete.

### Sales

* `GET /Sales`: View sales records.
* `POST /Sales/Create`: Create a new sale.

---

##  Contributing

Contributions make the open-source community an amazing place to learn, inspire, and create. Any contributions you make are **greatly appreciated**.

If you have a suggestion that would make this better, please fork the repo and create a pull request. You can also simply open an issue with the tag "enhancement".

1.  Fork the Project
2.  Create your Feature Branch (`git checkout -b feature/AmazingFeature`)
3.  Commit your Changes (`git commit -m 'Add some AmazingFeature'`)
4.  Push to the Branch (`git push origin feature/AmazingFeature`)
5.  Open a Pull Request

---
