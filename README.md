# Expense Manager Web Application

This is a simple expense management web application built with **.NET 8 Web API** (backend) and **React** (frontend). It allows users to add expenses, calculate category-specific tax automatically, and filter expenses.

---

## Features

- Add and list expenses
- Tax calculated based on category and rules:
  - Travel, Meals, Supplies, Other (each with unique tax logic)
- Filter expenses by category
- In-memory storage (no DB)
- RESTful API with Swagger docs
- Validation and error handling
- Unit & integration tests
- Global exception handling
- Basic logging via ILogger<T> in place

---

## Tax Calculation Rules

Each expense category has its own tax logic (see `/Services/TaxCalculators/`):
- **Travel**: 8% standard, 6% if "domestic", capped at $75 if > $1000, +$5 on weekends.
- **Meals**: 10% standard, 7% if "lunch", 0% if amount < $20, 12% in December.
- **Supplies**: 5% base, 6% if "office", 4% if "bulk", capped at $30.
- **Other**: 12% standard, 0% if "charity", minimum $2 if amount < $50, +$3 after 6pm.

---

## Testing

3 Unit Tests:
- Meals, Travel, Other tax logic

1 Integration Test:
- Create & retrieve expense via API

Run all tests:
```bash
dotnet test
```

---

## How to Run

### Backend (.NET 8)
```bash
cd Assignment_ExpenseManager
dotnet run
```
Visit Swagger docs at: https://localhost:7225/swagger/index.html

### Frontend (React)
```bash
cd frontend
npm install
npm start
```
Runs on: https://localhost:3000

---

## API Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST   | /api/expenses        | Create new expense |
| GET    | /api/expenses        | List all expenses (optional filter by category) |


---

## Tech Stack
- **Backend**: ASP.NET Core 8 Web API
- **Frontend**: React JS
- **Testing**: xUnit, TestHost
- **Middleware**: Global error handling
- **Docs**: Swagger/OpenAPI



## Folder Structure
```
Expense Manager/
Assignment-ExpenseManager/
├── Controllers/
├── Dtos/
├── Middleware/
├── Models/
├── Repositories/
├── Services/
│   └── TaxCalculators/
├── Validators/
├── Program.cs
├── ExpenseManager.Tests/
├── IntegrationTests/
├── UnitTests/
expense-manager-frontend/
├── src/
├── package.json
├── App.js
├── ExpenseForm.js
├── ExpenseList.js
```

---

## Author
**Paulius Tamelis**