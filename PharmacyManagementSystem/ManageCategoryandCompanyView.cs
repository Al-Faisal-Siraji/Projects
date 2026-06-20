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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PharmacyManagementSystem
{
    public partial class ManageCategoryandCompanyView : Form
    {
        public ManageCategoryandCompanyView()
        {
            InitializeComponent();
        }

        private void loadCateInfoComm(string searchValue = "")
        {

          

            try
            {
                string query = "select * from Category";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " where CateId=" + id + " OR CategoryTitle LIKE '%" + searchValue + "%'";

                    }
                    else
                    {
                        query += " where CategoryTitle LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                dgvCateInfo.DataSource = result.Data;
                dgvCateInfo.Refresh();
                dgvCateInfo.ClearSelection();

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
            txtId.Text = "Auto Generated";
            txtCateName.Text = "";

        }

        private void ManageCategoryandCompanyView_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadCateInfoComm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadCateInfoComm(txtSearch.Text);
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadCateInfoComm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string cateName = txtCateName.Text;

                if (string.IsNullOrEmpty(cateName))
                {
                    MessageBox.Show("Enter Category Name");
                    return;
                }


                if (txtId.Text == "Auto Generated")
                {

                    string query1 = "INSERT INTO Category (CategoryTitle) VALUES ('" + cateName + "')";

                    var result = DbHelper.ExecuteNonResultQuery(query1);

                    if (result.HasError)
                    {
                        MessageBox.Show(result.Message);
                        return;
                    }

                }
                else
                {
                    string query = "UPDATE Category SET " +
                                        "CategoryTitle='" + cateName + "' " +
                                        "WHERE CateId=" + txtId.Text;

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

        private void dgvCateInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ResetComm();

                if (e.RowIndex < 0)
                {
                    dgvCateInfo.ClearSelection();
                    return;
                }

                int id = int.Parse(dgvCateInfo.Rows[e.RowIndex].Cells["dgvCateId"].Value.ToString());

                string query = "select * from Category where CateId=" + id;

                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                txtId.Text = dt.Rows[0]["CateId"].ToString();
                txtCateName.Text = dt.Rows[0]["CategoryTitle"].ToString();
               

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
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

               


                string query3 = "DELETE from Category WHERE CateId=" + txtId.Text;
                var result3 = DbHelper.ExecuteNonResultQuery(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }

              

                MessageBox.Show("Deleted Successfully");

            }
            catch(Exception ex) {  MessageBox.Show(ex.Message); return;}

        }

        private void ManageCategoryandCompanyView_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
