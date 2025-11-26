using System;

namespace LibrarySystem.Models
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string CatalogNumber { get; set; }
        public bool IsAvailable { get; set; }

        public Book(string title, string author, int year, string catalogNumber)
        {
            Title = title;
            Author = author;
            Year = year;
            CatalogNumber = catalogNumber;
            IsAvailable = true;
        }

        public override string ToString()
        {
            string status = IsAvailable ? "Dostępna" : "Wypożyczona";
            return $"{Title} - {Author} ({Year}) | Numer: {CatalogNumber} | Status: {status}";
        }
    }
}