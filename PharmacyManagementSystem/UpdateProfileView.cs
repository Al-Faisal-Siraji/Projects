using SchoolManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class UpdateProfileView : Form
    {
        public UpdateProfileView()
        {
            InitializeComponent();
        }

        private void Refresh()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            txtDate.Text = "";
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpdateProfileView_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.Owner != null)
                {
                    this.Owner.Hide();
                }

                string query = "select * from UserInfo where UserId =" + LogIn.LoggedInUserId;

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                txtName.Text = result.Data.Rows[0]["Name"].ToString();
                txtEmail.Text = result.Data.Rows[0]["Email"].ToString();
                txtPass.Text = result.Data.Rows[0]["Password"].ToString();
                txtDate.Text = result.Data.Rows[0]["DateCreated"].ToString();

            }

            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.Refresh(); 
        }

        private void UpdateProfileView_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string email = txtEmail.Text;
                string password = txtPass.Text;
                string date = txtDate.Text;

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Enter Name ");
                    return;
                }
                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Enter Email");
                    return;
                }
                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Enter Password");
                    return;
                }
                if (string.IsNullOrEmpty(date))
                {
                    MessageBox.Show(date);
                    return;
                }

                string query = "UPDATE UserInfo SET " +
                                        "Name='" + name + "', " +
                                        "Email='" + email + "', " +
                                        "Password='" + password + "', " +
                                        "DateCreated='" + Convert.ToDateTime(date) + "' " +
                                        "WHERE UserId=" + LogIn.LoggedInUserId;

                var result = DbHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }


                MessageBox.Show("Updated Successfully");


            }
            catch ( Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }




        }
    }
}
