using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;

namespace LibrarySystem.Services
{
    public class LibraryService
    {
        private List<Book> books;
        private List<Reader> readers;
        private List<BorrowRecord> borrowRecords;

        public LibraryService()
        {
            books = new List<Book>();
            readers = new List<Reader>();
            borrowRecords = new List<BorrowRecord>();
        }

        // Operacje na książkach
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public List<Book> GetAllBooks()
        {
            return books;
        }

        public List<Book> GetAvailableBooks()
        {
            return books.Where(b => b.IsAvailable).ToList();
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            return books.Where(b =>
                b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Book FindBookByCatalogNumber(string catalogNumber)
        {
            return books.FirstOrDefault(b => b.CatalogNumber == catalogNumber);
        }

        // Operacje na czytelnikach
        public void AddReader(Reader reader)
        {
            readers.Add(reader);
        }

        public List<Reader> GetAllReaders()
        {
            return readers;
        }

        public Reader FindReaderByCardNumber(string cardNumber)
        {
            return readers.FirstOrDefault(r => r.LibraryCardNumber == cardNumber);
        }

        // Operacje wypożyczeń
        public bool BorrowBook(string bookCatalogNumber, string readerCardNumber)
        {
            var book = FindBookByCatalogNumber(bookCatalogNumber);
            var reader = FindReaderByCardNumber(readerCardNumber);

            if (book == null || reader == null || !book.IsAvailable)
                return false;

            book.IsAvailable = false;
            var borrowDate = DateTime.Now;
            var dueDate = borrowDate.AddDays(30); // 30 dni na zwrot

            var record = new BorrowRecord(bookCatalogNumber, readerCardNumber, borrowDate, dueDate);
            borrowRecords.Add(record);

            return true;
        }

        public bool ReturnBook(string bookCatalogNumber)
        {
            var book = FindBookByCatalogNumber(bookCatalogNumber);
            var record = borrowRecords.FirstOrDefault(r =>
                r.BookCatalogNumber == bookCatalogNumber && r.ReturnDate == null);

            if (book == null || record == null)
                return false;

            book.IsAvailable = true;
            record.ReturnDate = DateTime.Now;

            return true;
        }

        public List<BorrowRecord> GetAllBorrowRecords()
        {
            return borrowRecords;
        }

        public List<BorrowRecord> GetOverdueBooks()
        {
            return borrowRecords.Where(r => r.IsOverdue()).ToList();
        }

        // Gettery dla list (do serializacji)
        public List<Book> GetBooks() => books;
        public List<Reader> GetReaders() => readers;
        public List<BorrowRecord> GetBorrowRecords() => borrowRecords;

        // Settery dla list (do deserializacji)
        public void SetBooks(List<Book> booksList) => books = booksList;
        public void SetReaders(List<Reader> readersList) => readers = readersList;
        public void SetBorrowRecords(List<BorrowRecord> recordsList) => borrowRecords = recordsList;
    }
}