using System;

namespace Lab3Library
{
    public class Book
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int PageCount { get; private set; }
        public decimal DailyLateFee { get; private set; }
        public bool IsAvailable { get; private set; }

        // The constructor gives each new book its initial values.
        public Book(string title, string author, int pageCount, decimal dailyLateFee)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", "title");
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author is required.", "author");
            if (pageCount <= 0)
                throw new ArgumentOutOfRangeException("pageCount");
            if (dailyLateFee < 0)
                throw new ArgumentOutOfRangeException("dailyLateFee");

            Title = title;
            Author = author;
            PageCount = pageCount;
            DailyLateFee = dailyLateFee;
            IsAvailable = true;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("Pages: " + PageCount);
            Console.WriteLine("Daily late fee: " + DailyLateFee.ToString("F2"));
            Console.WriteLine("Available: " + IsAvailable);
        }

        // Return false if the book has already been borrowed.
        public bool BorrowBook()
        {
            if (!IsAvailable)
                return false;

            IsAvailable = false;
            return true;
        }

        // Return false if the book is already available.
        public bool ReturnBook()
        {
            if (IsAvailable)
                return false;

            IsAvailable = true;
            return true;
        }

        public decimal CalculateLateFee(int daysLate)
        {
            if (daysLate < 0)
                throw new ArgumentOutOfRangeException("daysLate");

            return daysLate * DailyLateFee;
        }
    }
}
