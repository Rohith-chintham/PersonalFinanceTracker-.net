using System;
using System.Collections.Generic;
using System.Linq;

List<Transaction> transactions = new();
int nextId = 1;

while (true)
{
    Console.WriteLine("\n--- Personal Finance Tracker ---");
    Console.WriteLine("1. Add Transaction");
    Console.WriteLine("2. View Transactions");
    Console.WriteLine("3. View Summary");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");
    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            AddTransaction();
            break;
        case "2":
            ViewTransactions();
            break;
        case "3":
            ViewSummary();
            break;
        case "4":
            Environment.Exit(0);
            break;
        default:
            Console.WriteLine("Invalid choice! Try again.");
            break;
    }
}

void AddTransaction()
{
    Console.Write("Enter description: ");
    string? desc = Console.ReadLine();

    Console.Write("Enter amount: ");
    decimal amount;
    while (!decimal.TryParse(Console.ReadLine(), out amount))
    {
        Console.Write("Invalid number! Enter amount: ");
    }

    Console.Write("Enter type (Income/Expense): ");
    string? type = Console.ReadLine();
    if (type != "Income") type = "Expense";

    transactions.Add(new Transaction
    {
        Id = nextId++,
        Description = desc ?? "",
        Amount = amount,
        Type = type,
        Date = DateTime.Now
    });

    Console.WriteLine("Transaction added successfully!");
}

void ViewTransactions()
{
    if (!transactions.Any())
    {
        Console.WriteLine("No transactions yet.");
        return;
    }

    foreach (var t in transactions)
    {
        Console.WriteLine(t);
    }
}

void ViewSummary()
{
    decimal income = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
    decimal expense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
    decimal balance = income - expense;

    Console.WriteLine($"\nIncome: {income:C}");
    Console.WriteLine($"Expense: {expense:C}");
    Console.WriteLine($"Balance: {balance:C}");
}
