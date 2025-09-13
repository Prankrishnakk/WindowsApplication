using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp.Models;
using WinFormsApp.Repositories;

namespace WinFormsApp.Forms
{
    public partial class ItemForm : Form
    {
        private readonly ItemRepository itemRepository;
        private int selectedItemId = 0;

        public ItemForm()
        {
            InitializeComponent();
            itemRepository = new ItemRepository();
            SetupButtonHoverEffects();
        }

        private void SetupButtonHoverEffects()
        {
            btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(34, 142, 58);
            btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = Color.FromArgb(40, 167, 69);

            btnUpdate.MouseEnter += (s, e) => btnUpdate.BackColor = Color.FromArgb(0, 105, 217);
            btnUpdate.MouseLeave += (s, e) => btnUpdate.BackColor = Color.FromArgb(0, 123, 255);

            btnDelete.MouseEnter += (s, e) => btnDelete.BackColor = Color.FromArgb(200, 35, 51);
            btnDelete.MouseLeave += (s, e) => btnDelete.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void ItemForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            LoadItems();
            SetButtonStates();
        }

        private void LoadDepartments()
        {
            var defaultDepartments = new List<string> { "Electronics","Stationery","Groceries", "Maintenance" };
            cbDepartment.DataSource = defaultDepartments;
            cbDepartment.SelectedIndex = -1;
            cbDepartment.DropDownStyle = ComboBoxStyle.DropDown; 
        }

        private void LoadItems()
        {
            try
            {
                var items = itemRepository.GetAll();
                var itemsGrid = items.Select(item => new
                {
                    item.Id,
                    item.Name,
                    item.Department,
                    Price = item.Price.ToString("C"),
                    Cost = item.Cost.ToString("C"),
                    item.Number
                }).ToList();

                dgvItems.DataSource = itemsGrid;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading items: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                var row = dgvItems.SelectedRows[0];
                selectedItemId = Convert.ToInt32(row.Cells["Id"].Value);
                var item = itemRepository.GetById(selectedItemId);
                if (item != null)
                {
                    txtItemName.Text = item.Name;
                    cbDepartment.Text = item.Department;
                    nudPrice.Value = item.Price;
                    nudCost.Value = item.Cost;
                    nudNumber.Value = item.Number;
                }
            }
            else
            {
                ClearForm();
            }
            SetButtonStates();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Please enter an item name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(cbDepartment.Text))
            {
                MessageBox.Show("Please enter/select a department.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbDepartment.Focus();
                return false;
            }
            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Price must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return false;
            }
            if (nudCost.Value <= 0)
            {
                MessageBox.Show("Cost must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCost.Focus();
                return false;
            }
            if (nudNumber.Value <= 0)
            {
                MessageBox.Show("Number must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudNumber.Focus();
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            selectedItemId = 0;
            txtItemName.Clear();
            cbDepartment.SelectedIndex = -1;
            nudPrice.Value = 0;
            nudCost.Value = 0;
            nudNumber.Value = 0;
            SetButtonStates();
        }

        private void SetButtonStates()
        {
            bool hasSelection = selectedItemId > 0;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            string deptName = cbDepartment.Text.Trim();
            var departments = cbDepartment.DataSource as List<string>;
            if (!departments.Contains(deptName))
            {
                departments.Add(deptName);
                cbDepartment.DataSource = null;
                cbDepartment.DataSource = departments;
            }

            var item = new Item
            {
                Name = txtItemName.Text.Trim(),
                Department = deptName,
                Price = nudPrice.Value,
                Cost = nudCost.Value,
                Number = (int)nudNumber.Value
            };

            itemRepository.Insert(item);
            LoadItems();
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0) return;
            if (!ValidateForm()) return;

            var item = new Item
            {
                Id = selectedItemId,
                Name = txtItemName.Text.Trim(),
                Department = cbDepartment.Text.Trim(),
                Price = nudPrice.Value,
                Cost = nudCost.Value,
                Number = (int)nudNumber.Value
            };

            itemRepository.Update(item);
            LoadItems();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0) return;

            var result = MessageBox.Show("Are you sure to delete?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                itemRepository.Delete(selectedItemId);
                LoadItems();
                ClearForm();
            }
        }
    }
}
