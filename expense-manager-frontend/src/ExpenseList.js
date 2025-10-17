import React, { useEffect, useState } from "react";

// React component for listing expenses, with optional category filtering
const ExpenseList = ({ newExpense }) => {
    const [expenses, setExpenses] = useState([]);
    const [filter, setFilter] = useState("");

    // Fetch expenses on mount and when filter changes
    useEffect(() => {
        const fetchExpenses = async () => {
            const url = filter ? `/api/expenses?category=${filter}` : "/api/expenses";
            try {
                const response = await fetch(url);
                if (!response.ok) throw new Error("Failed to fetch");
                const data = await response.json();
                setExpenses(data);
            } catch (error) {
                console.error("Error fetching expenses:", error);
            }
        };

        fetchExpenses();
    }, [filter]);

    // Manual refresh handler
    const handleRefresh = async () => {
        const url = filter ? `/api/expenses?category=${filter}` : "/api/expenses";
        try {
            const response = await fetch(url);
            if (!response.ok) throw new Error("Failed to fetch");
            const data = await response.json();
            setExpenses(data);
        } catch (error) {
            console.error("Error refreshing expenses:", error);
        }
    };

    return (
        <div>
            <h3>Expenses</h3>

            <select value={filter} onChange={(e) => setFilter(e.target.value)}>
                <option value="">All Categories</option>
                <option>Travel</option>
                <option>Meals</option>
                <option>Supplies</option>
                <option>Other</option>
            </select>
            <button onClick={handleRefresh}>Refresh</button>

            <ul>
                {expenses.length === 0 && <li>No expenses found.</li>}
                {expenses.map((e) => (
                    <li key={e.id}>
                        <strong>{e.category}</strong> | ${e.amount} | Tax: ${e.taxAmount} | {new Date(e.date).toLocaleDateString()} | {e.description}
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default ExpenseList;