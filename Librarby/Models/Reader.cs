namespace LibrarySystem.Models
{
    public class Reader
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string LibraryCardNumber { get; set; }

        public Reader(string firstName, string lastName, string libraryCardNumber)
        {
            FirstName = firstName;
            LastName = lastName;
            LibraryCardNumber = libraryCardNumber;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName} | Numer karty: {LibraryCardNumber}";
        }
    }
}