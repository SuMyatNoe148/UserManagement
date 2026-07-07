using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserManagement.DependencyInjection;
using UserManagement.Models;
using UserManagement.Repositories;

namespace UserManagement.Forms
{
    public partial class Usermanagement : Form
    {
        private readonly IUserRepository _userRepository;
        private int _selectedUserId;
        public Usermanagement()
        {
            InitializeComponent();
            _userRepository = ServiceLocator.UserRepository;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


        private void Usermanagement_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }
        

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show(
                    "Please select a user.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var user = new User
            {
                Id = _selectedUserId,
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            _userRepository.Update(user);

            MessageBox.Show(
                "User updated successfully.");

            LoadUsers();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show(
                    "Please select a user.");

                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to delete this user?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _userRepository.Delete(_selectedUserId);

            LoadUsers();
            MessageBox.Show(
                "User deleted successfully.");


            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            _selectedUserId = 0;

            txtUsername.Clear();

            txtEmail.Clear();
        }
        private void LoadUsers()
        {
            dgvUsers.DataSource = _userRepository
                .GetAll()
                .ToList();
            dgvUsers.Columns["Id"].Visible = false;
            dgvUsers.Columns["PasswordHash"].Visible = false;
            dgvUsers.Columns["Salt"].Visible = false;


        }
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvUsers.Rows[e.RowIndex];

            _selectedUserId =
                Convert.ToInt32(row.Cells["Id"].Value);

            txtUsername.Text =
                row.Cells["Username"].Value.ToString();

            txtEmail.Text =
                row.Cells["Email"].Value.ToString();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
