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
   
    public partial class CustomerDetailShow : Form
    {
        public static int cId;
        public CustomerDetailShow()
        {
            InitializeComponent();
        }


        private void loadUserInfoComm(string searchValue = "")
        {
            try
            {
                string userType = "customer";

                string query = @"SELECT 
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.Password,
                    u.DateCreated,
                    r.Title
                 FROM UserInfo u
                 INNER JOIN Role r ON u.RId = r.RoleId
                 WHERE r.Title = '" + userType.ToLower() + "'";

                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " AND (u.UserId=" + id + " OR u.Name LIKE '%" + searchValue + "%')";

                    }
                    else
                    {
                        query += " AND u.Name LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                dgvUserInfo.DataSource = result.Data;
                dgvUserInfo.Refresh();
                dgvUserInfo.ClearSelection();

               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm(txtSearch.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm();
        }

        private void CustomerDetailShow_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadUserInfoComm();
        }

        private void CustomerDetailShow_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            string query = "DELETE from placeOrder WHERE customerId=" + cId;
            var result = DbHelper.ExecuteNonResultQuery(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

        


            string query3 = "DELETE from UserInfo WHERE UserId=" + cId;
            var result3 = DbHelper.ExecuteNonResultQuery(query3);
            if (result3.HasError)
            {
                MessageBox.Show(result3.Message);
                return;
            }

            



            MessageBox.Show("Deleted Successfully");


        }

        private void dgvUserInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            cId = Convert.ToInt32(dgvUserInfo.Rows[e.RowIndex].Cells["dgID"].Value);
            MessageBox.Show("Customer Id " + cId + " selected");
        }
    }
}
