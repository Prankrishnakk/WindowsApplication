using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp.Models;
using WinFormsApp.Repositories;

namespace WinFormsApp.Forms
{
    public partial class UserForm : Form
    {
        private readonly UserRepository _userRepo;
        private int selectedUserId = 0;

        public UserForm()
        {
            InitializeComponent();

            _userRepo = new UserRepository();

           
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;

            
            LoadUsers();
            SetupButtonHoverEffects();
            SetButtonStates();
        }

        #region Load & Selection

        private void LoadUsers()
        {
            var users = _userRepo.GetAll();
            var userList = users.Select(u => new
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role
            }).ToList();

            dgvUsers.DataSource = userList;

          
            if (dgvUsers.Columns["Id"] != null)
                dgvUsers.Columns["Id"].Visible = false;

            dgvUsers.ClearSelection();
            ClearForm();
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var row = dgvUsers.SelectedRows[0];
                selectedUserId = row.Cells["Id"].Value != null
                    ? Convert.ToInt32(row.Cells["Id"].Value)
                    : 0;

                var user = _userRepo.GetById(selectedUserId);
                if (user != null)
                {
                    txtUsername.Text = user.Username;
                    cmbRole.SelectedItem = user.Role;
                }
            }
            else
            {
                ClearForm();
            }

            SetButtonStates();
        }

        #endregion

        #region Buttons & Validation

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            var user = new User
            {
                Username = txtUsername.Text.Trim(),
                Role = cmbRole.SelectedItem.ToString()
            };

            _userRepo.Insert(user);
            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0) return;

            var result = MessageBox.Show("Are you sure you want to delete this user?",
                                         "Confirm Delete",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _userRepo.Delete(selectedUserId);
                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (cmbRole.SelectedIndex < 0)
            {
                MessageBox.Show("Select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedUserId = 0;
            txtUsername.Text = "";
            cmbRole.SelectedIndex = -1;
            SetButtonStates();
        }

        private void SetButtonStates()
        {
            btnDelete.Enabled = selectedUserId > 0;
        }

        private void SetupButtonHoverEffects()
        {
            btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(34, 142, 58);
            btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = Color.FromArgb(40, 167, 69);

            btnDelete.MouseEnter += (s, e) => btnDelete.BackColor = Color.FromArgb(200, 35, 51);
            btnDelete.MouseLeave += (s, e) => btnDelete.BackColor = Color.FromArgb(220, 53, 69);
        }

        #endregion

     
    }
}
