using LibraryManagementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem2
{
    public partial class UserForm : Form
    {
        private User currentUser;
        public UserForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadBooks();
            LoadBorrowed();
        }

        private void LoadBooks()
        {
            listBooks.Items.Clear();
            foreach (var b in LibraryData.Books)
                listBooks.Items.Add($"{b.Title} - {b.Pages} pages");
        }

        private void LoadBorrowed()
        {
            listBorrowed.Items.Clear();
            var records = LibraryData.BorrowRecords.Where(r => r.Username == currentUser.Username);
            foreach (var r in records)
                listBorrowed.Items.Add($"{r.BookTitle} - {r.Days} days - {r.BorrowDate.ToShortDateString()}");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            int idx = listBooks.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Choose a book to borrow.");
                return;
            }

            if (numDays.Value <= 0)
            {
                MessageBox.Show("Choose the correct duration.");
                return;
            }

            var book = LibraryData.Books[idx];
            LibraryData.BorrowRecords.Add(new BorrowRecord
            {
                Username = currentUser.Username,
                BookTitle = book.Title,
                Days = (int)numDays.Value
            });

            MessageBox.Show("The borrowing process was completed..");
            LoadBorrowed();
        }
    }
}
