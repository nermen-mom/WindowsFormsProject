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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            LoadBooks();
            LoadUsers();

        }


        private void LoadBooks()
        {
            listBooks.Items.Clear();
            foreach (var b in LibraryData.Books)
                listBooks.Items.Add($"{b.Title} - {b.Pages} pages");
        }

        private void LoadUsers()
        {
            listUsers.Items.Clear();
            foreach (var u in LibraryData.Users)
                listUsers.Items.Add($"{u.Username} ({u.Role})");
        }

        private void listUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !int.TryParse(txtPages.Text, out int pages))
            {
                MessageBox.Show("Enter correct information for the book.");
                return;
            }

            LibraryData.Books.Add(new Book { Title = txtTitle.Text.Trim(), Pages = pages });
            LoadBooks();
            txtTitle.Clear();
            txtPages.Clear();
        }

        private void listBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = listBooks.SelectedIndex;
            if (idx >= 0 && idx < LibraryData.Books.Count)
            {
                var b = LibraryData.Books[idx];
                txtTitle.Text = b.Title;
                txtPages.Text = b.Pages.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int idx = listBooks.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Select a book to edit.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !int.TryParse(txtPages.Text, out int pages))
            {
                MessageBox.Show("Enter correct data.");
                return;
            }

            LibraryData.Books[idx].Title = txtTitle.Text.Trim();
            LibraryData.Books[idx].Pages = pages;
            LoadBooks();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int idx = listBooks.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Select a book to delete.");
                return;
            }

            LibraryData.Books.RemoveAt(idx);
            LoadBooks();
        }
    }
}
