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
    public partial class ManageUserType : Form
    {
        public ManageUserType()
        {
            InitializeComponent();
        }

        private void loadUserTypeComm(string searchValue = "")
        {



            try
            {
                string query = "select * from Role";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " where RoleId=" + id + " OR Title LIKE '%" + searchValue + "%'";

                    }
                    else
                    {
                        query += " where Title LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                dgvManageUserType.DataSource = result.Data;
                dgvManageUserType.Refresh();
                dgvManageUserType.ClearSelection();

                this.ResetComm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }


        private void ResetComm()
        {
            txtRoleId.Text = "Auto Generated";
            txtRoleName.Text = "";

        }

        private void ManageUserType_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadUserTypeComm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string roleName = txtRoleName.Text;

                if (string.IsNullOrEmpty(roleName))
                {
                    MessageBox.Show("Enter Category Name");
                    return;
                }


                if (txtRoleId.Text == "Auto Generated")
                {

                    string query1 = "INSERT INTO Role (Title) VALUES ('" + roleName + "')";

                    var result = DbHelper.ExecuteNonResultQuery(query1);

                    if (result.HasError)
                    {
                        MessageBox.Show(result.Message);
                        return;
                    }

                }
                else
                {
                    string query = "UPDATE Role SET " +
                                        "Title='" + roleName + "' " +
                                        "WHERE RoleId=" + txtRoleId.Text;

                    var result = DbHelper.ExecuteNonResultQuery(query);

                    if (result.HasError)
                    {
                        MessageBox.Show(result.Message);
                        return;
                    }

                }

                MessageBox.Show("Saved");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return;
            }
        }

        private void dgvManageUserType_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ResetComm();

                if (e.RowIndex < 0)
                {
                    dgvManageUserType.ClearSelection();
                    return;
                }

                int id = int.Parse(dgvManageUserType.Rows[e.RowIndex].Cells["dgvRoleId"].Value.ToString());

                string query = "select * from Role where RoleId=" + id;

                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                txtRoleId.Text = dt.Rows[0]["RoleId"].ToString();
                txtRoleName.Text = dt.Rows[0]["Title"].ToString();


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadUserTypeComm(txtSearch.Text);
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadUserTypeComm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ResetComm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRoleId.Text == "Auto Generated")
                {
                    MessageBox.Show("Select a row first");
                    return;
                }




                string query3 = "DELETE from Role WHERE RoleId=" + txtRoleId.Text;
                var result3 = DbHelper.ExecuteNonResultQuery(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }



                MessageBox.Show("Deleted Successfully");

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return; }
        }

        private void ManageUserType_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
