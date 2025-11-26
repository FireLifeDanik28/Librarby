using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace LibrarySystem.Services
{
    public class FileService
    {
        //zapisuje jsony
        private const string BooksFile = "books.json";
        private const string ReadersFile = "readers.json";
        private const string BorrowRecordsFile = "borrowRecords.json";

        public void SaveData(LibraryService libraryService)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };

                File.WriteAllText(BooksFile, JsonSerializer.Serialize(libraryService.GetBooks(), options));
                File.WriteAllText(ReadersFile, JsonSerializer.Serialize(libraryService.GetReaders(), options));
                File.WriteAllText(BorrowRecordsFile, JsonSerializer.Serialize(libraryService.GetBorrowRecords(), options));

                Console.WriteLine("Dane zostały zapisane.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas zapisywania danych: {ex.Message}");
            }
        }

        public void LoadData(LibraryService libraryService)
        {
            try
            {
                if (File.Exists(BooksFile))
                {
                    var booksJson = File.ReadAllText(BooksFile);
                    var books = JsonSerializer.Deserialize<List<Book>>(booksJson);
                    libraryService.SetBooks(books ?? new List<Book>());
                }

                if (File.Exists(ReadersFile))
                {
                    var readersJson = File.ReadAllText(ReadersFile);
                    var readers = JsonSerializer.Deserialize<List<Reader>>(readersJson);
                    libraryService.SetReaders(readers ?? new List<Reader>());
                }

                if (File.Exists(BorrowRecordsFile))
                {
                    var recordsJson = File.ReadAllText(BorrowRecordsFile);
                    var records = JsonSerializer.Deserialize<List<BorrowRecord>>(recordsJson);
                    libraryService.SetBorrowRecords(records ?? new List<BorrowRecord>());
                }

                Console.WriteLine("Dane zostały wczytane.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas wczytywania danych: {ex.Message}");
            }
        }
    }
}