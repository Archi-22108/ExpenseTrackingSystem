using System;
using System.Collections.Generic;

class Expense
{
    private int expenseId;
    private string category;
    private double amount;
    private string paymentMode;
    private DateTime expenseDate;
    private string description;
    private string expenseType;

    public Expense(int id, string category, double amount,
                   string paymentMode, DateTime date,
                   string description, string type)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be empty.");

        expenseId = id;
        this.category = category;
        this.amount = amount;
        this.paymentMode = paymentMode;
        expenseDate = date;
        this.description = description;
        expenseType = type;
    }

    public double GetAmount()
    {
        return amount;
    }

    public void DisplayExpense()
    {
        Console.WriteLine("\n----------------------------------------");
        Console.WriteLine("Expense ID     : " + expenseId);
        Console.WriteLine("Category       : " + category);
        Console.WriteLine("Amount         : " + amount);
        Console.WriteLine("Payment Mode   : " + paymentMode);
        Console.WriteLine("Date           : " + expenseDate.ToString("dd-MM-yyyy"));
        Console.WriteLine("Expense Type   : " + expenseType);
        Console.WriteLine("Description    : " + description);
        Console.WriteLine("----------------------------------------");
    }
}

class ExpenseManager
{
    private List<Expense> expenseList = new List<Expense>();

    public void AddExpense(Expense expense)
    {
        expenseList.Add(expense);
    }

    public double CalculateTotal()
    {
        double total = 0;

        foreach (Expense expense in expenseList)
        {
            total += expense.GetAmount();
        }

        return total;
    }

    public double FindHighestExpense()
    {
        double highest = 0;

        foreach (Expense expense in expenseList)
        {
            if (expense.GetAmount() > highest)
            {
                highest = expense.GetAmount();
            }
        }

        return highest;
    }

    public double CalculateAverage()
    {
        if (expenseList.Count == 0)
            return 0;

        return CalculateTotal() / expenseList.Count;
    }

    public void ShowAllExpenses()
    {
        Console.WriteLine("\n========== EXPENSE REPORT ==========");

        foreach (Expense expense in expenseList)
        {
            expense.DisplayExpense();
        }

        Console.WriteLine("\n========== SUMMARY ==========");
        Console.WriteLine("Number of Expenses : " + expenseList.Count);
        Console.WriteLine("Total Expense      : " + CalculateTotal());
        Console.WriteLine("Highest Expense    : " + FindHighestExpense());
        Console.WriteLine("Average Expense    : " + CalculateAverage());
    }
}

class Program
{
    static void Main(string[] args)
    {
        ExpenseManager manager = new ExpenseManager();

        Console.WriteLine("==========================================");
        Console.WriteLine("       EXPENSE TRACKING SYSTEM");
        Console.WriteLine("==========================================");

        try
        {
            Console.Write("Enter Monthly Budget: ");
            double budget = Convert.ToDouble(Console.ReadLine());

            if (budget <= 0)
                throw new ArgumentException("Budget must be greater than zero.");

            Console.Write("\nEnter Number of Expenses: ");
            int count = Convert.ToInt32(Console.ReadLine());

            if (count <= 0)
                throw new ArgumentException(
                    "Number of expenses must be greater than zero.");

            for (int i = 1; i <= count; i++)
            {
                Console.WriteLine("\n========== Expense " + i + " ==========");

                Console.Write("Enter Expense ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Category: ");
                string category = Console.ReadLine();

                Console.Write("Enter Amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("\nPayment Modes:");
                Console.WriteLine("1. Cash");
                Console.WriteLine("2. UPI");
                Console.WriteLine("3. Debit Card");
                Console.WriteLine("4. Credit Card");

                Console.Write("Select Payment Mode: ");
                int paymentChoice = Convert.ToInt32(Console.ReadLine());

                string paymentMode;

                switch (paymentChoice)
                {
                    case 1:
                        paymentMode = "Cash";
                        break;

                    case 2:
                        paymentMode = "UPI";
                        break;

                    case 3:
                        paymentMode = "Debit Card";
                        break;

                    case 4:
                        paymentMode = "Credit Card";
                        break;

                    default:
                        throw new ArgumentException(
                            "Invalid payment mode selected.");
                }

                Console.Write("Enter Date (dd-MM-yyyy): ");
                DateTime date;

                if (!DateTime.TryParse(
                    Console.ReadLine(), out date))
                {
                    throw new FormatException(
                        "Invalid date format.");
                }

                Console.WriteLine("\nExpense Type:");
                Console.WriteLine("1. Personal");
                Console.WriteLine("2. Professional");

                Console.Write("Select Expense Type: ");
                int typeChoice = Convert.ToInt32(Console.ReadLine());

                string expenseType;

                if (typeChoice == 1)
                    expenseType = "Personal";
                else if (typeChoice == 2)
                    expenseType = "Professional";
                else
                    throw new ArgumentException(
                        "Invalid expense type.");

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                Expense newExpense = new Expense(
                    id,
                    category,
                    amount,
                    paymentMode,
                    date,
                    description,
                    expenseType
                );

                manager.AddExpense(newExpense);

                Console.WriteLine("Expense Added Successfully!");
            }

            // Display Report
            manager.ShowAllExpenses();

            // Budget Checking
            double total = manager.CalculateTotal();

            Console.WriteLine("\n========== BUDGET STATUS ==========");

            if (total <= budget)
            {
                Console.WriteLine("Budget Status : Within Budget");
                Console.WriteLine("Remaining Budget : " +
                                  (budget - total));
            }
            else
            {
                Console.WriteLine("Budget Status : Budget Exceeded");
                Console.WriteLine("Extra Amount Spent : " +
                                  (total - budget));
            }
        }

        catch (FormatException ex)
        {
            Console.WriteLine("\nError: Invalid input format.");
            Console.WriteLine("Details: " + ex.Message);
        }

        catch (ArgumentException ex)
        {
            Console.WriteLine("\nError: " + ex.Message);
        }

        catch (Exception ex)
        {
            Console.WriteLine("\nUnexpected Error: " + ex.Message);
        }

        finally
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine(" Thank you for using Expense Tracking System");
            Console.WriteLine("==========================================");
        }

        Console.ReadLine();
    }
}