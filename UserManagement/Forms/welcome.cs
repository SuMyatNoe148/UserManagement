using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserManagement.Models;

namespace UserManagement.Forms
{
    public partial class welcome : Form
    {
        private readonly User _user;
        public welcome(User user)
        {
            InitializeComponent();
            _user = user;

            LoadUserInformation();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();

            loginForm.Show();

            this.Close();
        }

        private void welcome_Load(object sender, EventArgs e)
        {

        }
        private void LoadUserInformation()
        {
            lblWelcome.Text = $"Welcome, {_user.Username}";
            lblEmail.Text = $"Email: {_user.Email}";
            lblCreatedAt.Text =
                $"Account Created: {_user.CreatedAt:dd/MM/yyyy}";
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            var userManagementForm = new Usermanagement();

            userManagementForm.ShowDialog();
        }
    }
}
