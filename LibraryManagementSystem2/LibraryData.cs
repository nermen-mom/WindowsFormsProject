using System.Collections.Generic;

namespace LibraryManagementSystem
{
    public static class LibraryData
    {
        public static List<Book> Books = new List<Book>();
        public static List<User> Users = new List<User>();
        public static List<BorrowRecord> BorrowRecords = new List<BorrowRecord>();

        static LibraryData()
        {
            // Users
            Users.Add(new User { Id = 1, Username = "admin", Password = "1234", Role = "Admin" });
            Users.Add(new User { Id = 2, Username = "ahmad", Password = "abcd", Role = "User" });
            Users.Add(new User { Id = 3, Username = "guest", Password = "", Role = "Guest" });

            // Books
            Books.Add(new Book { Title = "C# Basics", Pages = 250 });
            Books.Add(new Book { Title = "Algorithms", Pages = 320 });
            Books.Add(new Book { Title = "Data Structures", Pages = 200 });
        }
    }
}
