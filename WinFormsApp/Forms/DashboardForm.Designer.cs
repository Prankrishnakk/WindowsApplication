namespace WinFormsApp.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem itemsMenu;
        private System.Windows.Forms.ToolStripMenuItem purchasesMenu;
        private System.Windows.Forms.ToolStripMenuItem usersMenu;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button logoutButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            itemsMenu = new ToolStripMenuItem();
            purchasesMenu = new ToolStripMenuItem();
            usersMenu = new ToolStripMenuItem();
            panelContainer = new Panel();
            headerPanel = new Panel();
            titleLabel = new Label();
            logoutButton = new Button();
            menuStrip1.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
      

            menuStrip1.BackColor = Color.FromArgb(45, 45, 48);
            menuStrip1.Font = new Font("Segoe UI", 10F);
            menuStrip1.ForeColor = Color.White;
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { itemsMenu, purchasesMenu, usersMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(11, 13, 0, 13);
            menuStrip1.Size = new Size(1429, 58);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
        

            itemsMenu.ForeColor = Color.White;
            itemsMenu.Name = "itemsMenu";
            itemsMenu.Padding = new Padding(12, 0, 12, 0);
            itemsMenu.Size = new Size(92, 32);
            itemsMenu.Text = " Items";
            itemsMenu.Click += itemsMenu_Click;
          

            purchasesMenu.ForeColor = Color.White;
            purchasesMenu.Name = "purchasesMenu";
            purchasesMenu.Padding = new Padding(12, 0, 12, 0);
            purchasesMenu.Size = new Size(130, 32);
            purchasesMenu.Text = " Purchases";
            purchasesMenu.Click += purchasesMenu_Click;
          
            
            usersMenu.ForeColor = Color.White;
            usersMenu.Name = "usersMenu";
            usersMenu.Padding = new Padding(12, 0, 12, 0);
            usersMenu.Size = new Size(205, 32);
            usersMenu.Text = " User Management";
            usersMenu.Click += usersMenu_Click;
           

            panelContainer.BackColor = Color.White;
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 157);
            panelContainer.Margin = new Padding(4, 5, 4, 5);
            panelContainer.Name = "panelContainer";
            panelContainer.Padding = new Padding(14, 17, 14, 17);
            panelContainer.Size = new Size(1429, 843);
            panelContainer.TabIndex = 2;
        

            headerPanel.BackColor = Color.FromArgb(240, 240, 240);
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(logoutButton);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 58);
            headerPanel.Margin = new Padding(4, 5, 4, 5);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1429, 99);
            headerPanel.TabIndex = 1;
          

            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(45, 45, 48);
            titleLabel.Location = new Point(21, 25);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(184, 45);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Dashboard";
         

            logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutButton.BackColor = Color.FromArgb(220, 53, 69);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(1301, 53);
            logoutButton.Margin = new Padding(4, 5, 4, 5);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(107, 42);
            logoutButton.TabIndex = 2;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = false;
            logoutButton.Click += logoutButton_Click;
         

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1429, 1000);
            Controls.Add(panelContainer);
            Controls.Add(headerPanel);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1133, 796);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += DashboardForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}