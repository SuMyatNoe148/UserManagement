using System;
using System.Windows.Forms;
using UserManagement.Controllers;
using UserManagement.DependencyInjection;

namespace UserManagement
{
    /// <summary>
    /// Login Form - View in MVC pattern
    /// Follows Single Responsibility Principle - only handles UI presentation
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly ILoginController _controller;

        public Form1()
        {
            InitializeComponent();
            _controller = ServiceLocator.GetLoginController(this);
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEMail.Text.Trim();
            string password = txtPassword.Text;

            var result = _controller.Login(email, password);

            if (result.Success)
            {
                MessageBox.Show($"Welcome {result.User.Username}!", "Login Successful",
                        MessageBoxButtons.OK,MessageBoxIcon.Information);

                _controller.NavigateToWelcome(result.User);
            }
            else
            {
                MessageBox.Show(result.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _controller.NavigateToRegister();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
