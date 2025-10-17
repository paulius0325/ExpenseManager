import React, { useState } from "react";

// React form component for creating a new expense
const ExpenseForm = ({ onExpenseCreated }) => {
    const [formData, setFormData] = useState({
        amount: "",
        date: "",
        category: "Travel",
        description: "",
    });

    // Handles form field changes
    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    // Submits the form and sends POST request to backend
    const handleSubmit = async (e) => {
        e.preventDefault();

        const body = {
            ...formData,
            amount: parseFloat(formData.amount), // Convert amount to number
        };

        // Basic client-side validation
        if (formData.amount <= 0) {
            alert("Amount must be greater than 0");
            return;
        }

        try {
            const response = await fetch("/api/expenses", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(body),
            });

            if (!response.ok) {
                const errorData = await response.json();

                // Handle validation error details (ModelState errors)
                if (response.status === 400 && errorData.errors) {
                    const messages = Object.values(errorData.errors).flat().join("\n");
                    alert("Validation error:\n" + messages);
                } else {
                    alert("Error: " + (errorData.message || "Failed to create expense"));
                }
                return;
            }

            const created = await response.json();
            onExpenseCreated(created); // Notify parent to refresh list
            setFormData({ amount: "", date: "", category: "Travel", description: "" }); // reset form
        } catch (err) {
            alert("Error: " + err.message); // show real error
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <input type="number" name="amount" placeholder="Amount" value={formData.amount} onChange={handleChange} required />
            <input type="date" name="date" value={formData.date} onChange={handleChange} required />
            <select name="category" value={formData.category} onChange={handleChange}>
                <option value="Travel">Travel</option>
                <option value="Meals">Meals</option>
                <option value="Supplies">Supplies</option>
                <option value="Other">Other</option>
            </select>
            <input type="text" name="description" placeholder="Description" value={formData.description} onChange={handleChange} required />
            <button type="submit">Add Expense</button>
        </form>
    );
};

export default ExpenseForm;