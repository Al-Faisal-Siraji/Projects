using SchoolManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PharmacyManagementSystem
{
    public partial class SellMedicineView : Form
    {

        public static int selectedOrderId = -1;
        public SellMedicineView()
        {
            InitializeComponent();
        }

        public static int selectedCustomerId = -1;

        private void LoadPendingOrders(string searchValue="")
        {
            try
            {
                string query = @"
                                 SELECT DISTINCT
                                 o.orderId,
                                 o.orderDate,
                                 o.totalAmount,
                                 o.customerId,
                                 u.Name,
                                 o.status
                                 FROM placeOrder o
                                 INNER JOIN UserInfo u ON o.customerId = u.UserId
                                 WHERE LOWER(o.status) = LOWER('pending')";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " AND (o.customerId=" + id + " OR u.Name LIKE '%" + searchValue + "%')";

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

                dgvPendingOrder.DataSource = result.Data;
                dgvPendingOrder.Refresh();
                dgvPendingOrder.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void SellMedicineView_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.LoadPendingOrders();   
        }

        private void dgvPendingOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                selectedOrderId = Convert.ToInt32(dgvPendingOrder.Rows[e.RowIndex].Cells["dgvOrderId"].Value);

                MessageBox.Show("Selected Order ID: " + selectedOrderId);

             
               
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Please select an order first (double click to view details).");
                return;
            }

            try
            {
                string updateQuery = @"
                                      UPDATE placeOrder
                                      SET status = 'Delivered'
                                      WHERE orderId = " + selectedOrderId + " AND LOWER(status) = 'pending'";

                var result = DbHelper.ExecuteNonResultQuery(updateQuery);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                MessageBox.Show("Order Delivered Successfully!");
                selectedOrderId = -1;
                this.LoadPendingOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.LoadPendingOrders(txtSearch.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.LoadPendingOrders();
        }

        private void SellMedicineView_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            try
            {

                if (selectedOrderId == -1)
                {
                    MessageBox.Show("Please select an order first (double click to view details).");
                    return;
                }

                string detailsQuery = $@"
                                         SELECT 
                                         m.Name,
                                         od.quantity,
                                         od.priceAtSell
                                         FROM OrderDetails od
                                         INNER JOIN Medicine m ON od.MediId = m.MedicineId
                                         WHERE od.ORDERid = {selectedOrderId}
                                         ORDER BY od.orderDetailId";

                var result = DbHelper.GetQueryData(detailsQuery);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }




                panel1.Visible = true;
                dgvOrderDetails.Visible = true;
                dgvOrderDetails.DataSource = result.Data;
                dgvOrderDetails.Refresh();
                dgvOrderDetails.ClearSelection();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
    }
}
