using System;

namespace LibraryManagementSystem
{
    public class BorrowRecord
    {
        public string Username { get; set; }
        public string BookTitle { get; set; }
        public int Days { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;
    }
}
