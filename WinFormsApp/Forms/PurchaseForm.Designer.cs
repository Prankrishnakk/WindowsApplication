using System;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsApp.Forms
{
    partial class PurchaseForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel leftPanel;
        private Panel rightPanel;
        private ComboBox cmbItem;
        private NumericUpDown nudQuantity;
        private NumericUpDown nudPrice;
        private DateTimePicker dtpDate;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvPurchases;
        private Label lblItem;
        private Label lblQuantity;
        private Label lblPrice;
        private Label lblDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            leftPanel = new Panel();
            lblItem = new Label();
            cmbItem = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            rightPanel = new Panel();
            dgvPurchases = new DataGridView();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).BeginInit();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(245, 245, 245);
            leftPanel.Controls.Add(lblItem);
            leftPanel.Controls.Add(cmbItem);
            leftPanel.Controls.Add(lblQuantity);
            leftPanel.Controls.Add(nudQuantity);
            leftPanel.Controls.Add(lblPrice);
            leftPanel.Controls.Add(nudPrice);
            leftPanel.Controls.Add(lblDate);
            leftPanel.Controls.Add(dtpDate);
            leftPanel.Controls.Add(btnAdd);
            leftPanel.Controls.Add(btnUpdate);
            leftPanel.Controls.Add(btnDelete);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(20);
            leftPanel.Size = new Size(350, 544);
            leftPanel.TabIndex = 1;
            // 
            // lblItem
            // 
            lblItem.AutoSize = true;
            lblItem.Location = new Point(20, 20);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(52, 25);
            lblItem.TabIndex = 0;
            lblItem.Text = "Item:";
            // 
            // cmbItem
            // 
            cmbItem.Location = new Point(20, 45);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(280, 33);
            cmbItem.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 85);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(84, 25);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(20, 110);
            nudQuantity.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(280, 31);
            nudQuantity.TabIndex = 3;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 150);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(53, 25);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price:";
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Location = new Point(20, 175);
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(280, 31);
            nudPrice.TabIndex = 5;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 215);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(53, 25);
            lblDate.TabIndex = 6;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(20, 240);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(280, 31);
            dtpDate.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 300);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 35);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Save";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(120, 300);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 35);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(220, 300);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 35);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.White;
            rightPanel.Controls.Add(dgvPurchases);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(350, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(10);
            rightPanel.Size = new Size(528, 544);
            rightPanel.TabIndex = 0;
            // 
            // dgvPurchases
            // 
            dgvPurchases.AllowUserToAddRows = false;
            dgvPurchases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchases.BackgroundColor = Color.White;
            dgvPurchases.ColumnHeadersHeight = 34;
            dgvPurchases.Dock = DockStyle.Fill;
            dgvPurchases.Location = new Point(10, 10);
            dgvPurchases.MultiSelect = false;
            dgvPurchases.Name = "dgvPurchases";
            dgvPurchases.ReadOnly = true;
            dgvPurchases.RowHeadersWidth = 62;
            dgvPurchases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchases.Size = new Size(508, 524);
            dgvPurchases.TabIndex = 0;
            // 
            // PurchaseForm
            // 
            ClientSize = new Size(878, 544);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Name = "PurchaseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Purchase Entry";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            rightPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).EndInit();
            ResumeLayout(false);
        }
    }
}
