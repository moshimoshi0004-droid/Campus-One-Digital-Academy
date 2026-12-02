using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Campus_One_Digital_Academy_Project
{
    public partial class frmRegistration : Form
    {
        string conString = @"Server=localhost\SQLEXPRESS;Database=Student;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly frmLogin loginForm;
        private bool loggingOut = false;
        private bool isLoading = false;

        public frmRegistration()
        {
            InitializeComponent();
            this.Load += frmRegistration_Load;
            this.FormClosed += frmRegistration_FormClosed;

            btnRegister.Click += btnRegister_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnClear.Click += btnClear_Click;
            btnDelete.Click += btnDelete_Click;
            lnkLogout.LinkClicked += lnkLogout_LinkClicked;
            lnkExit.LinkClicked += lnkExit_LinkClicked;
            cmbRegNo.SelectedIndexChanged += cmbRegNo_SelectedIndexChanged;
        }

        public frmRegistration(frmLogin login) : this()
        {
            loginForm = login;
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            LoadRegNo();
            ClearFields();
        }

        private void lnkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            loggingOut = true;
            this.Hide();
            if (loginForm != null)
            {
                loginForm.ResetForm();
                loginForm.Show();
            }
        }

        private void frmRegistration_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!loggingOut)
            {
                Application.Exit();
            }
        }

        private void Warn(string msg)
        {
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool IsDigits(string s)
        {
            if (string.IsNullOrWhiteSpace(s) || s.Length > 15) return false;
            foreach (char c in s)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private void LoadRegNo()
        {
            isLoading = true;
            cmbRegNo.Items.Clear();

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT regNo FROM Registration ORDER BY regNo", con);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            cmbRegNo.Items.Add(rd["regNo"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private int NextRegNo()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(regNo), 0) + 1 FROM Registration", con);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            dtpDob.Value = DateTime.Today;
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txtHome.Clear();
            txtParentName.Clear();
            txtNic.Clear();
            txtContactNo.Clear();

            try
            {
                cmbRegNo.Text = NextRegNo().ToString();
            }
            catch
            {
                cmbRegNo.Text = "";
            }

            txtFirstName.Focus();
        }

        private bool ValidateInputs(out int regNo, out long mobile, out object home, out long contact)
        {
            regNo = 0;
            mobile = 0;
            home = DBNull.Value;
            contact = 0;

            if (!int.TryParse(cmbRegNo.Text.Trim(), out regNo) || regNo <= 0)
            {
                Warn("Reg No must be a positive number.");
                return false;
            }

            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                Warn("Please enter First Name and Last Name.");
                return false;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked)
            {
                Warn("Please select Gender.");
                return false;
            }

            if (txtAddress.Text.Trim() == "")
            {
                Warn("Please enter Address.");
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (email == "" || email.IndexOf('@') < 1 || email.LastIndexOf('.') < email.IndexOf('@') + 2)
            {
                Warn("Please enter a valid Email.");
                return false;
            }

            if (!IsDigits(txtMobile.Text.Trim()))
            {
                Warn("Mobile Phone must contain digits only.");
                return false;
            }
            mobile = long.Parse(txtMobile.Text.Trim());

            if (txtHome.Text.Trim() != "")
            {
                if (!IsDigits(txtHome.Text.Trim()))
                {
                    Warn("Home Phone must contain digits only.");
                    return false;
                }
                home = long.Parse(txtHome.Text.Trim());
            }

            if (txtParentName.Text.Trim() == "" || txtNic.Text.Trim() == "")
            {
                Warn("Please enter Parent Name and NIC.");
                return false;
            }

            if (!IsDigits(txtContactNo.Text.Trim()))
            {
                Warn("Contact No must contain digits only.");
                return false;
            }
            contact = long.Parse(txtContactNo.Text.Trim());

            return true;
        }

        private void AddParams(SqlCommand cmd, int regNo, long mobile, object home, long contact)
        {
            cmd.Parameters.AddWithValue("@regNo", regNo);
            cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
            cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim());
            cmd.Parameters.AddWithValue("@dob", dtpDob.Value);
            cmd.Parameters.AddWithValue("@gender", rdoMale.Checked ? "Male" : "Female");
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@mobile", mobile);
            cmd.Parameters.AddWithValue("@home", home);
            cmd.Parameters.AddWithValue("@parent", txtParentName.Text.Trim());
            cmd.Parameters.AddWithValue("@nic", txtNic.Text.Trim());
            cmd.Parameters.AddWithValue("@contact", contact);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int regNo, out long mobile, out object home, out long contact))
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();

                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Registration WHERE regNo = @regNo", con);
                    chk.Parameters.AddWithValue("@regNo", regNo);
                    if ((int)chk.ExecuteScalar() > 0)
                    {
                        Warn("This Reg No already exists. Use Update, or click Clear for a new Reg No.");
                        return;
                    }

                    string sql = @"INSERT INTO Registration
                                   (regNo, firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo)
                                   VALUES
                                   (@regNo, @firstName, @lastName, @dob, @gender, @address, @email, @mobile, @home, @parent, @nic, @contact)";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    AddParams(cmd, regNo, mobile, home, contact);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Record Added Succesfully",
                    "Register Student",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadRegNo();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int regNo, out long mobile, out object home, out long contact))
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();

                    string sql = @"UPDATE Registration SET
                                   firstName = @firstName,
                                   lastName = @lastName,
                                   dateOfBirth = @dob,
                                   gender = @gender,
                                   address = @address,
                                   email = @email,
                                   mobilePhone = @mobile,
                                   homePhone = @home,
                                   parentName = @parent,
                                   nic = @nic,
                                   contactNo = @contact
                                   WHERE regNo = @regNo";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    AddParams(cmd, regNo, mobile, home, contact);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Record Updated Succesfully",
                            "Update Student",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        LoadRegNo();
                    }
                    else
                    {
                        Warn("No record found for this Reg No.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbRegNo.Text.Trim(), out int regNo) || regNo <= 0)
            {
                Warn("Please select or enter a valid Reg No to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure, Do you really want to Delete this Record...?",
                "Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Registration WHERE regNo = @regNo", con);
                    cmd.Parameters.AddWithValue("@regNo", regNo);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Record Deleted Succesfully",
                            "Delete Student",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        LoadRegNo();
                        ClearFields();
                    }
                    else
                    {
                        Warn("No record found for this Reg No.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (!int.TryParse(cmbRegNo.Text.Trim(), out int regNo)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Registration WHERE regNo = @regNo", con);
                    cmd.Parameters.AddWithValue("@regNo", regNo);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            txtFirstName.Text = rd["firstName"].ToString();
                            txtLastName.Text = rd["lastName"].ToString();

                            if (rd["dateOfBirth"] != DBNull.Value)
                                dtpDob.Value = Convert.ToDateTime(rd["dateOfBirth"]);

                            string gender = rd["gender"].ToString();
                            rdoMale.Checked = gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
                            rdoFemale.Checked = gender.Equals("Female", StringComparison.OrdinalIgnoreCase);

                            txtAddress.Text = rd["address"].ToString();
                            txtEmail.Text = rd["email"].ToString();
                            txtMobile.Text = rd["mobilePhone"].ToString();
                            txtHome.Text = rd["homePhone"] == DBNull.Value ? "" : rd["homePhone"].ToString();
                            txtParentName.Text = rd["parentName"].ToString();
                            txtNic.Text = rd["nic"].ToString();
                            txtContactNo.Text = rd["contactNo"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}
