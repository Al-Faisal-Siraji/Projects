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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PharmacyManagementSystem
{
    public partial class MedicineManage : Form
    {
        public MedicineManage()
        {
            InitializeComponent();
        }

        private void loadUserInfoComm(string searchValue = "")
        {

            if (this.Owner != null)
            {
                this.Owner.Hide();
            }


            try
            {
                string query = @"SELECT 
                    m.MedicineId,
                    m.Name,
                    m.BatchNumber,
                    m.mfDate,
                    m.ExpDate,
                    m.Quantity,
                    m.PricePerUnit,
                    m.PricePerUnitBuying,
                    (SELECT c.CategoryTitle FROM Category c WHERE c.CateId = m.CatagoryId) AS CategoryTitle,
                    (SELECT co.CompanyTitle FROM Company co WHERE co.ComId = m.CompanyId) AS CompanyTitle
                    FROM Medicine m";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " where MedicineId=" + id + " OR Name LIKE '%" + searchValue + "%'";

                    }
                    else
                    {
                        query += " where Name LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                dgvMedicineInfo.DataSource = result.Data;
                dgvMedicineInfo.Refresh();
                dgvMedicineInfo.ClearSelection();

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
            txtName.Text = txtBatchNo.Text = txtQuantity.Text = txtPricePerUnit.Text = txtPricePerBuying.Text = "";
            cmbCompany.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
            dtpMenu.Value = DateTime.Now;

        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm();
        }

        private void txtPricePerUnit_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void loadCompany()
        {
            try
            {
                string query = "select CompanyTitle from Company";
                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                List<string> comList = new List<string>();
                foreach (DataRow row in result.Data.Rows)
                {
                    comList.Add(row["CompanyTitle"].ToString());
                }

                cmbCompany.DataSource = comList;

            }
            catch (Exception ex) {  MessageBox.Show(ex.Message); return;}
        }

        private void loadCategory()
        {
            try
            {
                string query = "SELECT CategoryTitle FROM Category";
                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                
                List<string> categoryList = new List<string>();
                foreach (DataRow row in result.Data.Rows)
                {
                    categoryList.Add(row["CategoryTitle"].ToString());
                }

                
                cmbCategory.DataSource = categoryList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void MedicineManage_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadCompany();
            this.loadCategory();
            this.loadUserInfoComm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string batchNo = txtBatchNo.Text;
                string menuDate = dtpMenu.Value.ToString();
                int quantity = int.Parse(txtQuantity.Text);
                double pricePerUnit = double.Parse(txtPricePerUnit.Text);
                double pricePerBuying = double.Parse(txtPricePerBuying.Text);
                string company = cmbCompany.Text;
                string category = cmbCategory.Text;

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Enter Name");
                    return;
                }

                if (string.IsNullOrEmpty(batchNo))
                {
                    MessageBox.Show("Enter Batch No");
                    return;
                }

                if (string.IsNullOrEmpty(menuDate))
                {
                    MessageBox.Show("Enter Menufacture Date");
                    return;
                }

                if (string.IsNullOrEmpty(txtQuantity.Text.ToString()))
                {
                    MessageBox.Show("Enter Quantity");
                    return;
                }

                if (string.IsNullOrEmpty(pricePerUnit.ToString()))
                {
                    MessageBox.Show("Enter price per unit");
                    return;
                }

                if (string.IsNullOrEmpty(pricePerBuying.ToString()))
                {
                    MessageBox.Show("Enter price per unit buying");
                    return;
                }

                if (string.IsNullOrEmpty(company))
                {
                    MessageBox.Show("Enter Company");
                    return;
                }

                if (string.IsNullOrEmpty(category))
                {
                    MessageBox.Show("Enter Category");
                    return;
                }


                if (txtId.Text == "Auto Generated")
                {
                    string query1 = "select CateId from Category where CategoryTitle='" + category + "'";
                    var result1 = DbHelper.GetQueryData(query1);

                    if (result1.HasError)
                    {
                        MessageBox.Show(result1.Message);
                        return;
                    }

                    string cateId = result1.Data.Rows[0]["CateId"].ToString();

                    string query2 = "select ComId from Company where CompanyTitle='" + company + "'";
                    var result2 = DbHelper.GetQueryData(query2);

                    if (result2.HasError)
                    {
                        MessageBox.Show(result2.Message);
                        return;
                    }

                    string comId = result2.Data.Rows[0]["ComId"].ToString();


                    string query3 = "insert into Medicine values('" + name + "' , '" + batchNo + "' , '" + int.Parse(cateId) + "' , '" + dtpMenu.Value + "' , '" + dtpExp.Value + "' , '" + quantity + "' , '" + pricePerUnit + "' , '" + int.Parse(comId) + "' , '" + pricePerBuying + "')";

                    var result3 = DbHelper.ExecuteNonResultQuery(query3);
                    if (result3.HasError)
                    {
                        MessageBox.Show(result3.Message);
                        return;
                    }

                    MessageBox.Show("Saved");

                }
                else
                {
                    string query1 = "select CateId from Category where CategoryTitle='" + category + "'";
                    var result1 = DbHelper.GetQueryData(query1);

                    if (result1.HasError)
                    {
                        MessageBox.Show(result1.Message);
                        return;
                    }

                    string cateId = result1.Data.Rows[0]["CateId"].ToString();

                    string query2 = "select ComId from Company where CompanyTitle='" + company + "'";
                    var result2 = DbHelper.GetQueryData(query2);

                    if (result2.HasError)
                    {
                        MessageBox.Show(result2.Message);
                        return;
                    }

                    string comId = result2.Data.Rows[0]["ComId"].ToString();

                    string medicineUpdate = "UPDATE Medicine SET " +
                                       "Name='" + name + "', " +
                                       "BatchNumber='" + batchNo + "', " +
                                       "CatagoryId='" + int.Parse(cateId) + "', " +
                                       "mfDate='" + dtpMenu.Value + "', " +
                                       "ExpDate='" + dtpExp.Value + "', " +
                                       "Quantity='" + quantity + "', " +
                                       "PricePerUnit='" + pricePerUnit + "', " +
                                       "CompanyId='" + int.Parse(comId) + "', " +
                                       "PricePerUnitBuying='" + pricePerBuying + "' " +
                                       "WHERE MedicineId=" + txtId.Text;

                    var result3 = DbHelper.ExecuteNonResultQuery(medicineUpdate);

                    if (result3.HasError)
                    {
                        MessageBox.Show(result3.Message);
                        return;
                    }

                    MessageBox.Show("Successfully Updated");


                }




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadUserInfoComm(txtSearch.Text);
        }

        private void btnNew_Click(object sender, EventArgs e)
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

               

                

                string query3 = "DELETE from Medicine WHERE MedicineId=" + txtId.Text;
                var result3 = DbHelper.ExecuteNonResultQuery(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }

               
                MessageBox.Show("Deletd Successfully");





            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void dgvMedicineInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.ResetComm();

                if (e.RowIndex < 0)
                {
                    dgvMedicineInfo.ClearSelection();
                    return;
                }

                int id = int.Parse(dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvMedId"].Value.ToString());

                string query = "select * from Medicine where MedicineId=" + id;

                var result = DbHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                DataTable dt = result.Data;

                txtId.Text = dt.Rows[0]["MedicineId"].ToString();
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtBatchNo.Text = dt.Rows[0]["BatchNumber"].ToString();
                dtpMenu.Value = Convert.ToDateTime(dt.Rows[0]["mfDate"]);
                txtQuantity.Text = dt.Rows[0]["Quantity"].ToString();
                txtPricePerUnit.Text = dt.Rows[0]["PricePerUnit"].ToString();
                txtPricePerBuying.Text = dt.Rows[0]["PricePerUnitBuying"].ToString();
                cmbCompany.SelectedItem = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvCompany"].Value.ToString();
                cmbCategory.SelectedItem = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvCategory"].Value.ToString();
                dtpExp.Value = Convert.ToDateTime(dt.Rows[0]["ExpDate"]);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return;
            }
        }

        private void MedicineManage_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }

        }
    }
}
