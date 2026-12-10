using System;

class Program
{
    static void Main()
    {
        // Display welcome message
        Console.WriteLine("=======================================");
        Console.WriteLine(" Welcome to the Loan EMI Calculator ");
        Console.WriteLine("=======================================");
        Console.WriteLine();

        // Prompt user for loan details
        Console.WriteLine("Enter the loan principal amount: R");
        double principal = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the annual interest rate (in %): ");
        double annualInterestRate = Convert.ToDouble(Console.ReadLine());

        // Prompt user for loan tenure in months
        Console.Write("Enter the loan tenure in months: ");
        int numberOfMonths = Convert.ToInt32(Console.ReadLine());

        // Prompt user for loan tenure in months
        double monthlyInterestRate = annualInterestRate /12 /100;

        double emi;

        if (monthlyInterestRate == 0)
        {
            emi = principal / numberOfMonths;
        }
        else
        {
            double power = Math.Pow(1 + monthlyInterestRate, numberOfMonths);
            emi = principal * monthlyInterestRate * power / (power - 1);
        }

        // Display the calculated EMI
        Console.WriteLine();
        Console.WriteLine("===============================");
        Console.WriteLine("         LOAN DETAILS");
        Console.WriteLine("===============================");
        Console.WriteLine($"Principal Amount : R{principal:N2}");
        Console.WriteLine($"Interest Rate    : {annualInterestRate}%"); 
        Console.WriteLine($"Loan Period      : {numberOfMonths} months");

        Console.WriteLine("-------------------------------");

        Console.WriteLine($"Monthly EMI      : R{emi:N2}");
        Console.WriteLine("===============================");

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

}