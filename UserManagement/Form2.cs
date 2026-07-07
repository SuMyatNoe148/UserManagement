using System;
using System.Windows.Forms;
using UserManagement.Controllers;
using UserManagement.DependencyInjection;

namespace UserManagement
{
    /// <summary>
    /// Register Form - View in MVC pattern
    /// Follows Single Responsibility Principle - only handles UI presentation
    /// </summary>
    public partial class Form2 : Form
    {
        private readonly IRegisterController _controller;

        public Form2()
        {
            InitializeComponent();
            _controller = ServiceLocator.GetRegisterController(this);
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            var result = _controller.Register(username, email, password, confirmPassword);
            if (result.Success)
            {
                MessageBox.Show(
                    "Registration successful! You can now login.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _controller.NavigateToLogin();

                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            _controller.NavigateToLogin();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Do Nothing
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;

            txtPassword.UseSystemPasswordChar = !showPassword;
            txtConfirmPassword.UseSystemPasswordChar = !showPassword;
        }
    }
}
