namespace WinFormsApp.Forms
{
    partial class ItemForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel leftPanel;
        private Panel rightPanel;
        private TextBox txtItemName;
        private ComboBox cbDepartment;
        private NumericUpDown nudPrice;
        private NumericUpDown nudCost;
        private NumericUpDown nudNumber;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvItems;
        private Label lblItemName, lblDepartment, lblPrice, lblCost, lblNumber;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            leftPanel = new Panel();
            lblItemName = new Label();
            txtItemName = new TextBox();
            lblDepartment = new Label();
            cbDepartment = new ComboBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblCost = new Label();
            nudCost = new NumericUpDown();
            lblNumber = new Label();
            nudNumber = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            rightPanel = new Panel();
            dgvItems = new DataGridView();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNumber).BeginInit();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(245, 245, 245);
            leftPanel.Controls.Add(lblItemName);
            leftPanel.Controls.Add(txtItemName);
            leftPanel.Controls.Add(lblDepartment);
            leftPanel.Controls.Add(cbDepartment);
            leftPanel.Controls.Add(lblPrice);
            leftPanel.Controls.Add(nudPrice);
            leftPanel.Controls.Add(lblCost);
            leftPanel.Controls.Add(nudCost);
            leftPanel.Controls.Add(lblNumber);
            leftPanel.Controls.Add(nudNumber);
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
            // lblItemName
            // 
            lblItemName.Location = new Point(20, 20);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(100, 23);
            lblItemName.TabIndex = 0;
            lblItemName.Text = "Item Name:";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(20, 45);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(280, 31);
            txtItemName.TabIndex = 1;
            // 
            // lblDepartment
            // 
            lblDepartment.Location = new Point(20, 85);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(142, 23);
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "Department:";
            // 
            // cbDepartment
            // 
            cbDepartment.Location = new Point(20, 110);
            cbDepartment.Name = "cbDepartment";
            cbDepartment.Size = new Size(280, 33);
            cbDepartment.TabIndex = 3;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(20, 150);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(100, 23);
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
            // lblCost
            // 
            lblCost.Location = new Point(20, 215);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(100, 23);
            lblCost.TabIndex = 6;
            lblCost.Text = "Cost:";
            // 
            // nudCost
            // 
            nudCost.DecimalPlaces = 2;
            nudCost.Location = new Point(20, 240);
            nudCost.Name = "nudCost";
            nudCost.Size = new Size(280, 31);
            nudCost.TabIndex = 7;
            // 
            // lblNumber
            // 
            lblNumber.Location = new Point(20, 280);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(100, 23);
            lblNumber.TabIndex = 8;
            lblNumber.Text = "Number:";
            // 
            // nudNumber
            // 
            nudNumber.Location = new Point(20, 305);
            nudNumber.Name = "nudNumber";
            nudNumber.Size = new Size(280, 31);
            nudNumber.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 360);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 35);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Save";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(120, 360);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 35);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(220, 360);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 35);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.White;
            rightPanel.Controls.Add(dgvItems);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(350, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(10);
            rightPanel.Size = new Size(528, 544);
            rightPanel.TabIndex = 0;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = SystemColors.Control;
            dgvItems.ColumnHeadersHeight = 34;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Location = new Point(10, 10);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersWidth = 62;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(508, 524);
            dgvItems.TabIndex = 0;
            dgvItems.SelectionChanged += dgvItems_SelectionChanged;
            // 
            // ItemForm
            // 
            ClientSize = new Size(878, 544);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Name = "ItemForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Item Creation";
            Load += ItemForm_Load;
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNumber).EndInit();
            rightPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
        }
    }
}
