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
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        public static int LoggedInUserId { set; get; }
        public static string LoggedInUserRole; 

        private void LogIn_Load(object sender, EventArgs e)
        {
            if(this.Owner != null)
            {
                this.Owner.Hide();
            }
        }

        private void LogIn_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {

            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Enter ID");
                    return;
                }

                if (string.IsNullOrEmpty(txtPass.Text))
                {
                    MessageBox.Show("Enter Password");
                    return;
                }

               
                if (!int.TryParse(txtId.Text.Trim(), out int userId))
                {
                    MessageBox.Show("User ID must be a number");
                    return;
                }

                string password = txtPass.Text.Trim();

                string query = $@"
                                 SELECT u.UserId, u.Name, u.Email, u.Password, u.RId, r.Title 
                                 FROM UserInfo u
                                 INNER JOIN Role r ON u.RId = r.RoleId
                                 WHERE u.UserId = {userId} AND u.Password = '{password}'";

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                if (result.Data.Rows.Count != 1)
                {
                    MessageBox.Show("Incorrect ID or Password");
                    return;
                }

                LoggedInUserId = Convert.ToInt32(result.Data.Rows[0]["UserId"]);
                LoggedInUserRole = result.Data.Rows[0]["Title"].ToString();


                string userType = LoggedInUserRole.ToLower();

                if (userType == "admin")
                {
                    AdminDeshboard admin1 = new AdminDeshboard();
                    admin1.Show(this);
                }
                else if (userType == "customer")
                {
                    CustomerView c = new CustomerView();
                    c.Show(this);
                }
                else if (userType == "manager")
                {
                    ManagerView m = new ManagerView();
                    m.Show(this);
                }
                else if (userType == "seller")
                {
                    SellerDeshboard s = new SellerDeshboard();
                    s.Show(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }


        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUp sign = new SignUp();
            sign.Show(this);
        }
    }
}
