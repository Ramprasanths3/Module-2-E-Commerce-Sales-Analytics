# E-Commerce Sales Analytics Engine

## 📌 Project Overview

The E-Commerce Sales Analytics Engine is a C# Console Application developed using Modern C# and LINQ. It analyzes customer orders and generates useful business insights without using traditional `foreach` loops or `if` statements.

## 🎯 Features

- Display all delivered orders.
- Find high-value orders (above ₹500).
- Filter orders by product category.
- Calculate total sales revenue.
- Find the highest-value order.
- Group orders by category.
- Count delivered and pending orders.
- Sort orders by amount in descending order.

## 🛠️ Technologies Used

- C#
- .NET
- LINQ (Language Integrated Query)
- Lambda Expressions
- Visual Studio / VS Code

## 📂 Project Structure

```text
ECommerceSalesAnalytics/
│
├── .gitignore
├── README.md
├── ECommerceSalesAnalytics.csproj
├── Program.cs
│
├── Models/
│   └── Order.cs
│
├── Data/
│   └── OrderData.cs
│
└── Services/
    └── OrderAnalytics.cs
```

## ⚙️ Installation and Execution

### Step 1: Clone the Repository

```bash
git clone <your-repository-url>
```

### Step 2: Navigate to Project Folder

```bash
cd ECommerceSalesAnalytics
```

### Step 3: Run the Application

```bash
dotnet run
```

## 📊 Sample Business Insights

| Analytics | Result |
|---|---:|
| Total Orders | 6 |
| Total Revenue | ₹2,635.50 |
| Delivered Orders | 4 |
| Pending Orders | 2 |
| Highest Order | ₹1,200 |
| High-Value Orders | 2 |

## 🧠 LINQ Concepts Covered

- `Where()` – Filtering records
- `Sum()` – Calculating total revenue
- `MaxBy()` – Finding the highest-value order
- `GroupBy()` – Grouping orders by category
- `Count()` – Counting matching records
- `OrderByDescending()` – Sorting orders

## 🎓 Learning Outcomes

- Understand modern C# programming.
- Apply LINQ queries to real-world business data.
- Use lambda expressions for data processing.
- Perform sales analysis using collections.
- Write clean and maintainable code.

## 👨‍💻 Author

Developed as part of **Module 2: Modern C# & .NET**.

---

⭐ If you find this project useful, feel free to star the repository!
