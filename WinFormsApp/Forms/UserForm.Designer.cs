using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp.Forms
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel leftPanel;
        private Panel rightPanel;
        private Label lblUsername, lblRole;
        private TextBox txtUsername;
        private ComboBox cmbRole;
        private Button btnAdd, btnDelete;
        private DataGridView dgvUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            leftPanel = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            rightPanel = new Panel();
            dgvUsers = new DataGridView();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
         

            leftPanel.BackColor = Color.FromArgb(245, 245, 245);
            leftPanel.Controls.Add(lblUsername);
            leftPanel.Controls.Add(txtUsername);
            leftPanel.Controls.Add(lblRole);
            leftPanel.Controls.Add(cmbRole);
            leftPanel.Controls.Add(btnAdd);
            leftPanel.Controls.Add(btnDelete);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(20);
            leftPanel.Size = new Size(350, 444);
            leftPanel.TabIndex = 1;
           

            lblUsername.Location = new Point(20, 20);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(100, 23);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
          

            txtUsername.Location = new Point(20, 45);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 31);
            txtUsername.TabIndex = 1;
      

            lblRole.Location = new Point(20, 85);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(100, 23);
            lblRole.TabIndex = 2;
            lblRole.Text = "Role:";
      


            cmbRole.Items.AddRange(new object[] { "Admin", "User" });
            cmbRole.Location = new Point(20, 110);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(280, 33);
            cmbRole.TabIndex = 3;
        

            btnAdd.Location = new Point(20, 160);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 35);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Save";
         

            btnDelete.Location = new Point(160, 160);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 35);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
          

            rightPanel.BackColor = Color.White;
            rightPanel.Controls.Add(dgvUsers);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(350, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(10);
            rightPanel.Size = new Size(528, 444);
            rightPanel.TabIndex = 0;
          

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.WhiteSmoke;
            dgvUsers.ColumnHeadersHeight = 34;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(10, 10);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 62;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(508, 424);
            dgvUsers.TabIndex = 0;
           

            ClientSize = new Size(878, 444);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Management";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
    }
}
