using System;

public class Transaction
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = "Expense"; // Expense or Income

    public override string ToString()
    {
        return $"{Id}. [{Type}] {Description} - {Amount:C} ({Date.ToShortDateString()})";
    }
}
