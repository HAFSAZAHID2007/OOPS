using InventoryBillingSystem.Admin;
using InventoryBillingSystem.Admin_Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryBillingSystem.Winforms
{
    public partial class LoginForm : Form
    {
        private AdminService adminService =
            new AdminService();
        public LoginForm()
        {
            InitializeComponent(); cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Staff");

            cmbRole.SelectedIndex = 0;

            btnLogin.Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AdminModel admin = new AdminModel();

            admin.Username = txtUsername.Text.Trim();
            admin.Password = txtPassword.Text;
            admin.Role = cmbRole.Text;

            if (admin.Username == "" || admin.Password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            bool result = adminService.Login(admin);

            if (result == true)
            {
                MessageBox.Show("Login Successful!");

                this.Hide();

                if (admin.Role == "Admin")
                {
                    AdminDashboard dashboard =
                        new AdminDashboard();

                    dashboard.ShowDialog();
                }
                else if (admin.Role == "staff")
                {
                    BillingForm billing =
                        new BillingForm();

                    billing.ShowDialog();
                }

                this.Show();

                txtPassword.Clear();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
