# Inventory Management System

A simple **Inventory Management System** built using **ASP.NET Core Web API** and **SQL Server** to manage products efficiently.
This project demonstrates backend development skills including API design, database integration, and CRUD operations.

---

## 🚀 Features

* Add new products
* View all products
* Update product information
* Delete products
* Manage product quantity
* Store product images
* RESTful API structure

---

## 🛠️ Technologies Used

* **ASP.NET Core Web API**
* **C#**
* **Entity Framework Core**
* **SQL Server**
* **HTML / CSS / JavaScript (for frontend)**
* **Visual Studio**

---

## 🗄️ Database Structure

### Products Table

| Column      | Type     | Description     |
| ----------- | -------- | --------------- |
| Id          | int      | Primary Key     |
| Name        | string   | Product name    |
| Description | string   | Product details |
| Price       | decimal  | Product price   |
| Quantity    | int      | Available stock |
| ImageUrl    | string   | Product image   |
| CreatedAt   | datetime | Creation date   |

---

## ⚙️ Setup Instructions

1. Clone the repository

```
git clone https://github.com/your-username/inventory-management-system.git
```

2. Open the project in **Visual Studio**

3. Configure the **Connection String** in `appsettings.json`

4. Run the project

5. Test the API using **Swagger** or **Postman**

---

## 📡 API Endpoints

| Method | Endpoint           | Description        |
| ------ | ------------------ | ------------------ |
| GET    | /api/products      | Get all products   |
| GET    | /api/products/{id} | Get product by ID  |
| POST   | /api/products      | Create new product |
| PUT    | /api/products/{id} | Update product     |
| DELETE | /api/products/{id} | Delete product     |

---

## 📌 Future Improvements

* Add authentication (JWT)
* Add product categories
* Implement pagination
* Improve frontend UI
* Deploy the project online

---

## 👨‍💻 Author

**Youssef Ali**
Backend Developer (.NET)
Passionate about building scalable web applications and learning new technologies.

---

⭐ If you like this project, feel free to give it a star!
