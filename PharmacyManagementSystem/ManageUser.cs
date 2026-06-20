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
    public partial class ManageUser : Form
    {
        public ManageUser()
        {
            InitializeComponent();
        }

        private void loadUserInfoComm(string searchValue = "")
        {
            try
            {
                string query = @"SELECT 
                                 UserId,
                                 Name,
                                 Email,
                                 Password,
                                 DateCreated,
                                (SELECT Title FROM Role WHERE Role.RoleId = UserInfo.RId) AS Title
                                 FROM UserInfo
                                 WHERE (SELECT Title FROM Role WHERE Role.RoleId = UserInfo.RId) NOT IN ('customer')";

                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " AND (UserId=" + id + " OR Name LIKE '%" + searchValue + "%')";

                    }
                    else
                    {
                        query += " AND Name LIKE '%" + searchValue + "%'";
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

                this.ResetComm();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm();
        }

        private void ResetComm()
        {
            txtId.Text = "Auto Generated";
            txtName.Text = txtEmail.Text = txtPass.Text = "";
            cmbUserType.SelectedIndex = -1;
            CrDate.Value = DateTime.Now;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                string name = txtName.Text;
                string email = txtEmail.Text;
                string pass = txtPass.Text;
                string userType = cmbUserType.Text;
                string crDate = CrDate.Value.ToString();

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

                if (string.IsNullOrEmpty(userType))
                {
                    MessageBox.Show("Select User Type");
                    return;
                }
                if (string.IsNullOrEmpty(crDate))
                {
                    MessageBox.Show("Enter Date");
                    return;
                }

               


                if (txtId.Text == "Auto Generated")
                {
                    string query = "select RoleId from Role where Title='" + userType + "'";
                    var result1 = DbHelper.GetQueryData(query);

                    if (result1.HasError)
                    {
                        MessageBox.Show(result1.Message);
                        return;
                    }

                    string rid = result1.Data.Rows[0]["RoleId"].ToString();

                    string query1 = "insert into UserInfo values('" + name + "' , '" + email + "' , '" + pass + "' , '" + CrDate.Value + "' , '" + int.Parse(rid) + "')";

                    var result = DbHelper.ExecuteNonResultQuery(query1);
                    if (result.HasError)
                    {
                        MessageBox.Show(result.Message);
                        return;
                    }

                    MessageBox.Show("saved");


                }

                else
                {
                    string query = "select RoleId from Role where Title='" + userType + "'";
                    var result1 = DbHelper.GetQueryData(query);

                    if (result1.HasError)
                    {
                        MessageBox.Show(result1.Message);
                        return;
                    }

                    string rid = result1.Data.Rows[0]["RoleId"].ToString();


                    string userUpdate = "UPDATE UserInfo SET " +
                                        "Name='" + name + "', " +
                                        "Email='" + email + "', " +
                                        "Password='" + pass + "', " +
                                        "DateCreated='" + CrDate.Value + "', " +
                                        "RId='" + int.Parse(rid) + "' " +
                                        "WHERE UserId=" + txtId.Text;

                    var result3 = DbHelper.ExecuteNonResultQuery(userUpdate);
                    if (result3.HasError)
                    {
                        MessageBox.Show(result3.Message);
                        return;
                    }
                    MessageBox.Show("Data Updated");
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void loadUserType()
        {
            try
            {
                string query = "SELECT Title FROM Role";
                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }


                List<string> userTypeList = new List<string>();
                foreach (DataRow row in result.Data.Rows)
                {
                    if (row["Title"].ToString().ToLower() == "customer")
                    {
                        continue;
                    }
                    userTypeList.Add(row["Title"].ToString());
                }


                cmbUserType.DataSource = userTypeList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void ManageUser_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadUserInfoComm();
            this.loadUserType();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm(txtSearch.Text);  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ResetComm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtId.Text == "Auto Generated")
                {
                    MessageBox.Show("Select a row first");
                    return;
                }

                

                string query3 = "DELETE from UserInfo WHERE UserId=" + txtId.Text;
                var result3 = DbHelper.ExecuteNonResultQuery(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }

               

                MessageBox.Show("Deleted Successfully");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return ;
            }
        }

        private void dgvUserInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ResetComm();

                if (e.RowIndex < 0)
                {
                    dgvUserInfo.ClearSelection();
                    return;
                }

                int id = int.Parse(dgvUserInfo.Rows[e.RowIndex].Cells["dgID"].Value.ToString());

                string query = "select * from UserInfo where UserId=" + id;

                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                txtId.Text = dt.Rows[0]["UserId"].ToString();
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtPass.Text = dt.Rows[0]["Password"].ToString();
                cmbUserType.SelectedItem = dgvUserInfo.Rows[e.RowIndex].Cells["dgUser"].Value.ToString();
                CrDate.Value = Convert.ToDateTime(dt.Rows[0]["DateCreated"]);

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void ManageUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
