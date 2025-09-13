using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp.Models;
using WinFormsApp.Repositories;

namespace WinFormsApp.Forms
{
    public partial class PurchaseForm : Form
    {
        private readonly PurchaseRepository _purchaseRepo;
        private readonly ItemRepository _itemRepo;
        private int selectedPurchaseId = 0;

        public PurchaseForm()
        {
            InitializeComponent();

            _purchaseRepo = new PurchaseRepository();
            _itemRepo = new ItemRepository();


            nudPrice.ReadOnly = true;
            nudPrice.Increment = 0;


            cmbItem.SelectedIndexChanged += CmbItem_SelectedIndexChanged;
            dgvPurchases.SelectionChanged += dgvPurchases_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;


            LoadItems();
            LoadPurchases();
            SetupButtonHoverEffects();
            SetButtonStates();
        }

        #region Load & Selection

        private void LoadItems()
        {
            var items = _itemRepo.GetAll();
            cmbItem.DataSource = items;
            cmbItem.DisplayMember = "Name";
            cmbItem.ValueMember = "Id";
            cmbItem.SelectedIndex = -1;
        }

        private void CmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedIndex >= 0)
            {
                var selectedItem = cmbItem.SelectedItem as Item;
                if (selectedItem != null)
                {
                    nudPrice.Value = selectedItem.Price;
                    nudQuantity.Maximum = selectedItem.Number;
                    if (nudQuantity.Value > nudQuantity.Maximum)
                        nudQuantity.Value = nudQuantity.Maximum;
                }
            }
        }

        private void LoadPurchases()
        {
            var purchases = _purchaseRepo.GetAll();
            var purchaseList = purchases.Select(p => new
            {
                Id = p.Id,
                ItemName = _itemRepo.GetById(p.ItemId)?.Name ?? "",
                Quantity = p.Quantity,
                Price = p.Price,
                PurchaseDate = p.PurchaseDate
            }).ToList();

            dgvPurchases.DataSource = purchaseList;

            if (dgvPurchases.Columns["Id"] != null)
                dgvPurchases.Columns["Id"].Visible = false;

            if (dgvPurchases.Rows.Count > 0)
            {
                dgvPurchases.Rows[0].Selected = true;
            }
            else
            {
                ClearForm();
            }
        }

        private void dgvPurchases_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPurchases.SelectedRows.Count > 0)
            {
                var row = dgvPurchases.SelectedRows[0];
                selectedPurchaseId = row.Cells["Id"].Value != null
                    ? Convert.ToInt32(row.Cells["Id"].Value)
                    : 0;

                var purchase = _purchaseRepo.GetById(selectedPurchaseId);
                if (purchase != null)
                {
                    cmbItem.SelectedValue = purchase.ItemId;
                    nudQuantity.Value = Math.Min(purchase.Quantity, nudQuantity.Maximum);
                    nudPrice.Value = purchase.Price;
                    dtpDate.Value = purchase.PurchaseDate;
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            var purchase = new Purchase
            {
                ItemId = (int)cmbItem.SelectedValue,
                Quantity = (int)nudQuantity.Value,
                Price = nudPrice.Value,
                PurchaseDate = dtpDate.Value
            };

            _purchaseRepo.Insert(purchase);
            MessageBox.Show("Purchase added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPurchases();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPurchaseId == 0 || !ValidateForm()) return;

            var purchase = new Purchase
            {
                Id = selectedPurchaseId,
                ItemId = (int)cmbItem.SelectedValue,
                Quantity = (int)nudQuantity.Value,
                Price = nudPrice.Value,
                PurchaseDate = dtpDate.Value
            };

            _purchaseRepo.Update(purchase);
            MessageBox.Show("Purchase updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPurchases();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPurchaseId == 0) return;

            var result = MessageBox.Show("Are you sure you want to delete this purchase?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _purchaseRepo.Delete(selectedPurchaseId);
                MessageBox.Show("Purchase deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPurchases();
            }
        }

        private bool ValidateForm()
        {
            if (cmbItem.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an item.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbItem.Focus();
                return false;
            }

            var selectedItem = cmbItem.SelectedItem as Item;
            if (selectedItem == null)
            {
                MessageBox.Show("Selected item is invalid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbItem.Focus();
                return false;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudQuantity.Focus();
                return false;
            }


            int alreadyPurchasedQty = _purchaseRepo.GetAll()
                .Where(p => p.ItemId == selectedItem.Id && p.Id != selectedPurchaseId)
                .Sum(p => p.Quantity);

            int availableStock = selectedItem.Number - alreadyPurchasedQty;

            if (nudQuantity.Value > availableStock)
            {
                MessageBox.Show($"Quantity cannot exceed available stock ({availableStock}).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudQuantity.Focus();
                return false;
            }

            return true;
        }


        private void ClearForm()
        {
            selectedPurchaseId = 0;
            cmbItem.SelectedIndex = -1;
            nudQuantity.Value = 1;
            nudPrice.Value = 0;
            dtpDate.Value = DateTime.Today;
            SetButtonStates();
        }

        private void SetButtonStates()
        {
            bool hasSelection = selectedPurchaseId > 0;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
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

        #endregion
    }
}
