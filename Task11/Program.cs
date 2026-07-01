using System;
namespace Task11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter monthly income: ");
            double income = double.Parse(Console.ReadLine());

            Console.Write("Do you have existing loan? (yes/no): ");
            string loanInput = Console.ReadLine().ToLower();
            bool hasLoan = (loanInput == "yes");

            if (age >= 21 && age <= 60 && income >= 400 && !hasLoan)
            {
                Console.WriteLine("You are eligible for the loan.");
            }
            else
            {
                Console.WriteLine("Not Eligible due to:");
                if (age < 21 || age > 60) { Console.WriteLine("- Age out of range."); }
                if (income < 400) { Console.WriteLine("- Income is too low."); }
                if (hasLoan) { Console.WriteLine("- Already has a loan."); }
            }
            Console.ReadKey();
        }
    }
}