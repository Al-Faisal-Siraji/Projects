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
    public partial class PlaceOrder : Form
    {
        public PlaceOrder()
        {
            InitializeComponent();
        }

        private void ResetComm()
        {
            txtRefNo.Text = txtName.Text = txtBatchNo.Text = txtCategory.Text = txtCompany.Text = txtPricePerUnit.Text = txtQuantity.Text = "";
        }

        private void loadMediInfoComm(string searchValue = "")
        {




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



        private void dgvMedicineInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    dgvMedicineInfo.ClearSelection();
                    return;
                }

                txtName.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvMediName"].Value.ToString();
                txtBatchNo.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvBatchNo"].Value.ToString();
                txtCompany.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvCompany"].Value.ToString();
                txtCategory.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvCategory"].Value.ToString();
                dtpExp.Value = Convert.ToDateTime(dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvExpDate"].Value.ToString());
                txtPricePerUnit.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvPricePerUnitBuying"].Value.ToString();
                txtRefNo.Text = dgvMedicineInfo.Rows[e.RowIndex].Cells["dgvMedId"].Value.ToString();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void PlaceOrder_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadMediInfoComm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int totalAmount = int.Parse(txtQuantity.Text) * int.Parse(txtPricePerUnit.Text);
                int quantity = int.Parse(txtQuantity.Text);
                string payType = rbtnBikash.Checked ? rbtnBikash.Text : rbtnRocket.Checked ? rbtnRocket.Text : rbtnUpay.Checked ? rbtnUpay.Text : "";
                int mediId = int.Parse(txtRefNo.Text);
                decimal price = decimal.Parse(txtPricePerUnit.Text);

                if (string.IsNullOrEmpty(quantity.ToString()))
                {
                    MessageBox.Show("Enter Quantity");
                    return;
                }

                if (string.IsNullOrEmpty(totalAmount.ToString()))
                {
                    MessageBox.Show("Enter total amount");
                    return;
                }

                string query1 = $@"
                                  INSERT INTO placeOrder (customerId, totalAmount, orderDate, status)
                                  VALUES ({LogIn.LoggedInUserId}, {totalAmount}, '{dtpOrder.Value}', 'pending');
                                  SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewOrderId;";

                var result1 = DbHelper.GetQueryData(query1);
                if (result1.HasError)
                {
                    MessageBox.Show(result1.Message);
                    return;
                }

                int orderId = Convert.ToInt32(result1.Data.Rows[0]["NewOrderId"]);


                string insertPaymentQuery = $@"
                                              INSERT INTO Payment (pDate, pAmount, pType, orderID)
                                              VALUES ('{dtpOrder.Value}', {totalAmount}, '{payType}', {orderId})";
              
                
                var result3 = DbHelper.ExecuteNonResultQuery(insertPaymentQuery);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }

                string query4 = $@"
                                  INSERT INTO OrderDetails (ORDERid, MediId, quantity, priceAtSell)
                                  VALUES ({orderId}, {mediId}, {quantity}, {price})";

                var result4 = DbHelper.ExecuteNonResultQuery(query4);
                if (result4.HasError)
                {
                    MessageBox.Show(result4.Message);
                    return;
                }

                MessageBox.Show("Order Placed");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return;
            }

        }

        private void PlaceOrder_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadMediInfoComm(txtSearch.Text);
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadMediInfoComm();
        }
    }
}
