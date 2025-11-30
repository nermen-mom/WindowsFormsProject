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
    public partial class GuestForm : Form
    {
        public GuestForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            listBooks.Items.Clear();
            foreach (var b in LibraryData.Books)
                listBooks.Items.Add($"{b.Title} - {b.Pages} pages");
        }
        private void listBooks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
