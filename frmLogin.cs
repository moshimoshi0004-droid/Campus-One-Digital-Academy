using System;
using System.Windows.Forms;

namespace Campus_One_Digital_Academy_Project
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public void ResetForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "Admin" && password == "Campusone@123")
            {
                txtPassword.Clear();
                this.Hide();
                frmRegistration regForm = new frmRegistration(this);
                regForm.Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Login credentials, please check Username and Password and try again",
                    "Invalid login Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure, Do you really want to Exit...?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void grpLogin_Enter(object sender, EventArgs e)
        {

        }
    }
}