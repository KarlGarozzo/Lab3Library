using System;
using System.Globalization;

namespace Lab3Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Use a fixed culture so the demonstration always shows 1.50.
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Sample data for this lab, not bibliographic reference data.
            Book firstBook = new Book("Learning CSharp", "Alex Martin", 200, 0.50m);
            Book secondBook = new Book("My First Console App", "Sam Taylor", 120, 0.25m);

            Console.WriteLine("=== LAB 3 - LIBRARY ===");
            firstBook.DisplayInfo();

            Console.WriteLine("\n=== BORROWING ===");
            Console.WriteLine("First attempt: " + firstBook.BorrowBook());
            Console.WriteLine("Second attempt: " + firstBook.BorrowBook());
            Console.WriteLine("Available: " + firstBook.IsAvailable);

            Console.WriteLine("\n=== LATE FEE ===");
            int daysLate = 3;
            decimal lateFee = firstBook.CalculateLateFee(daysLate);
            Console.WriteLine("Days late: " + daysLate);
            Console.WriteLine("Late fee: " + lateFee.ToString("F2"));

            Console.WriteLine("\n=== RETURNING ===");
            Console.WriteLine("First return: " + firstBook.ReturnBook());
            Console.WriteLine("Second return: " + firstBook.ReturnBook());
            Console.WriteLine("Available: " + firstBook.IsAvailable);

            Console.WriteLine("\n=== SECOND BOOK ===");
            secondBook.DisplayInfo();

            Console.WriteLine("\n=== INVALID INPUT ===");
            try
            {
                firstBook.CalculateLateFee(-1);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Days late cannot be negative.");
            }
        }
    }
}
