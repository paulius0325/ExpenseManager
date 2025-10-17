import './App.css';
import React, { useState } from "react";
import ExpenseForm from "./ExpenseForm";
import ExpenseList from "./ExpenseList";

function App() {
    const [newExpense, setNewExpense] = useState(null);

  return (
      <div className="App">
          <h1>Expense Manager</h1>
          <ExpenseForm onExpenseCreated={setNewExpense} />
          <ExpenseList newExpense={newExpense} />
      </div>
  );
}

export default App;
