using SchoolManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ResetComm()
        {
            txtId.Text = "Auto Generated";
            txtName.Text = txtEmail.Text = txtPass.Text = "";
            CrDate.Value = DateTime.Now;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                string name = txtName.Text;
                string email = txtEmail.Text;
                string pass = txtPass.Text;
                string crDate = CrDate.Value.ToString();
                string UserType = "customer";

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Enter Name");
                    return;
                }

                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Enter Email");
                    return;
                }

                if (string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Enter Password");
                    return;
                }
                if (string.IsNullOrEmpty(crDate))
                {
                    MessageBox.Show("Enter Date");
                    return;
                }

               

                string query2 = "select RoleId from Role where Title='" + UserType.ToLower() + "'";

                var result2 = DbHelper.GetQueryData(query2);
                if (result2.HasError)
                {
                    MessageBox.Show(result2.Message);
                    return;
                }

                string rid = result2.Data.Rows[0]["RoleId"].ToString();

                string query3 = @"INSERT INTO UserInfo (Name, Email, Password, DateCreated, RId)
                                  OUTPUT INSERTED.UserId
                                  VALUES('" + name + "', '" + email + "', '" + pass + "', '" + CrDate.Value + "', " + rid + ")";


                var result3 = DbHelper.GetQueryData(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }


                string userId = result3.Data.Rows[0]["UserId"].ToString();
                txtId.Text = userId;

                MessageBox.Show("Sign Up Successful and your Id is " + userId);



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            this.ResetComm();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void SignUp_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }

        }
    }
}
