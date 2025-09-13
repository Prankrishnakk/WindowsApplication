using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp.Forms
{
    public partial class DashboardForm : Form
    {
        private ToolStripMenuItem activeMenuItem = null;

        public DashboardForm()
        {
            InitializeComponent();
            SetupMenuStyles();

            this.FormClosing += DashboardForm_FormClosing;

    
            logoutButton.MouseEnter += (s, e) => logoutButton.BackColor = Color.FromArgb(200, 35, 51);
            logoutButton.MouseLeave += (s, e) => logoutButton.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void SetupMenuStyles()
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.MouseEnter += (s, e) =>
                {
                    if (s is ToolStripMenuItem mi && mi != activeMenuItem)
                        mi.BackColor = Color.FromArgb(70, 70, 73);
                };
                item.MouseLeave += (s, e) =>
                {
                    if (s is ToolStripMenuItem mi && mi != activeMenuItem)
                        mi.BackColor = Color.Transparent;
                };
            }
        }

        private void SetActiveMenuItem(ToolStripMenuItem menuItem)
        {
            if (activeMenuItem != null)
            {
                activeMenuItem.BackColor = Color.Transparent;
                activeMenuItem.ForeColor = Color.White;
            }

            activeMenuItem = menuItem;
            activeMenuItem.BackColor = Color.FromArgb(0, 120, 215);
            activeMenuItem.ForeColor = Color.White;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
         

            LoadFormInPanel(new ItemForm());
            SetActiveMenuItem(itemsMenu);
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Utils.Session.Username = null;
                Utils.Session.Role = null;

                new LoginForm().Show();
                this.Hide();
            }
        }

        private void LoadFormInPanel(Form form)
        {
            panelContainer.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.BackColor = Color.White;

            panelContainer.Controls.Add(form);
            form.Show();

            titleLabel.Text = $"Dashboard - {form.GetType().Name.Replace("Form", "")}";
        }

        private void itemsMenu_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ItemForm());
            SetActiveMenuItem(itemsMenu);
        }

        private void purchasesMenu_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new PurchaseForm());
            SetActiveMenuItem(purchasesMenu);
        }

        private void usersMenu_Click(object sender, EventArgs e)
        {
            if (Utils.Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Access denied. Only Admins can access User Management.",
                    "Permission Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            LoadFormInPanel(new UserForm());
            SetActiveMenuItem(usersMenu);
        }

 
        private void DashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                e.Cancel = true;
        }
    }
}
