using System;

namespace Lab3Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("My First Book", "Alex Martin", 100);

            book.DisplayInfo();

            Console.WriteLine("\nAfter borrowing:");
            book.BorrowBook();
            book.DisplayInfo();

            Console.WriteLine("\nAfter returning:");
            book.ReturnBook();
            book.DisplayInfo();
        }
    }
}
