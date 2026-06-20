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
    public partial class CompanyManageView : Form
    {
        public CompanyManageView()
        {
            InitializeComponent();
        }
        private void loadCompanyInfoComm(string searchValue = "")
        {



            try
            {
                string query = "select * from Company";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " where ComId=" + id + " OR CompanyTitle LIKE '%" + searchValue + "%'";

                    }
                    else
                    {
                        query += " where CompanyTitle LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                dgvCompanyInfo.DataSource = result.Data;
                dgvCompanyInfo.Refresh();
                dgvCompanyInfo.ClearSelection();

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
            txtComId.Text = "Auto Generated";
            txtComName.Text = "";

        }
        private void CompanyManageView_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadCompanyInfoComm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadCompanyInfoComm(txtSearch.Text);
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadCompanyInfoComm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ResetComm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string comName = txtComName.Text;

                if (string.IsNullOrEmpty(comName))
                {
                    MessageBox.Show("Enter Category Name");
                    return;
                }


                if (txtComId.Text == "Auto Generated")
                {

                    string query1 = "INSERT INTO Company (CompanyTitle) VALUES ('" + comName + "')";

                    var result = DbHelper.ExecuteNonResultQuery(query1);

                    if (result.HasError)
                    {
                        MessageBox.Show(result.Message);
                        return;
                    }

                }
                else
                {
                    string query = "UPDATE Company SET " +
                                        "CompanyTitle='" + comName + "' " +
                                        "WHERE ComId=" + txtComId.Text;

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

        private void dgvCompanyInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ResetComm();

                if (e.RowIndex < 0)
                {
                    dgvCompanyInfo.ClearSelection();
                    return;
                }

                int id = int.Parse(dgvCompanyInfo.Rows[e.RowIndex].Cells["dgvComId"].Value.ToString());

                string query = "select * from Company where ComId=" + id;

                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                txtComId.Text = dt.Rows[0]["ComId"].ToString();
                txtComName.Text = dt.Rows[0]["CompanyTitle"].ToString();


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtComId.Text == "Auto Generated")
                {
                    MessageBox.Show("Select a row first");
                    return;
                }




                string query3 = "DELETE from Company WHERE ComId=" + txtComId.Text;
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

        private void CompanyManageView_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
