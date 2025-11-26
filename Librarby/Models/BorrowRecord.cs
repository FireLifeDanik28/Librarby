using System;

namespace LibrarySystem.Models
{
    public class BorrowRecord
    {
        public string BookCatalogNumber { get; set; }
        public string ReaderCardNumber { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime DueDate { get; set; }

        public BorrowRecord(string bookCatalogNumber, string readerCardNumber, DateTime borrowDate, DateTime dueDate)
        {
            BookCatalogNumber = bookCatalogNumber;
            ReaderCardNumber = readerCardNumber;
            BorrowDate = borrowDate;
            DueDate = dueDate;
            ReturnDate = null;
        }

        public bool IsOverdue()
        {
            return DateTime.Now > DueDate && ReturnDate == null;
        }

        public override string ToString()
        {
            string status = ReturnDate.HasValue ? "Zwrócono" : "Wypożyczono";
            string overdue = IsOverdue() ? " | PRZETERMINOWANE!" : "";
            string returnInfo = ReturnDate.HasValue ? $" | Data zwrotu: {ReturnDate.Value.ToShortDateString()}" : "";

            return $"{status}: Książka {BookCatalogNumber} -> Czytelnik {ReaderCardNumber} | Data wyp.: {BorrowDate.ToShortDateString()} | Termin: {DueDate.ToShortDateString()}{returnInfo}{overdue}";
        }
    }
}