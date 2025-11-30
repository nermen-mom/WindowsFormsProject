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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            
            var user = LibraryData.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password && u.Role == role);

            if (user == null)
            {
                MessageBox.Show("Login data is incorrect.");
                return;
            }

       
            if (user.Role == "Admin")
            {
                var f = new AdminForm();
                f.Show();
            }
            else if (user.Role == "User")
            {
                var f = new UserForm(user);
                f.Show();
            }
            else // Guest
            {
                var f = new GuestForm();
                f.Show();
            }

            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Complete the fields (username and role)).");
                return;
            }

            int newId = LibraryData.Users.Count > 0 ? LibraryData.Users.Max(u => u.Id) + 1 : 1;
            LibraryData.Users.Add(new User { Id = newId, Username = username, Password = password, Role = role });
            MessageBox.Show("Registration completed successfully.");
        }
    }
}
