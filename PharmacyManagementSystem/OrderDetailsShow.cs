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
    public partial class OrderDetailsShow : Form
    {
        public OrderDetailsShow()
        {
            InitializeComponent();
        }

        public static int Orderid;

        private void loadOrderInfoComm(string searchValue = "")
        {

           

            try
            {
                string query = @"
                               SELECT 
                                 o.orderId,
                                 o.orderDate,
                                 o.totalAmount,
                                 u.Name AS CustomerName,
                                 m.Name AS MedicineName,
                                 m.BatchNumber,
                                 c.CategoryTitle,
                                 co.CompanyTitle,
                                 od.quantity,
                                 od.priceAtSell,
                                (od.quantity * od.priceAtSell) AS LineTotal,
                                p.pType AS PaymentType,
                                p.pAmount AS PaymentAmount
                               FROM placeOrder o
                                      INNER JOIN UserInfo u ON o.customerId = u.UserId
                                      INNER JOIN OrderDetails od ON o.orderId = od.ORDERid
                                      INNER JOIN Medicine m ON od.MediId = m.MedicineId
                                      INNER JOIN Category c ON m.CatagoryId = c.CateId
                                      INNER JOIN Company co ON m.CompanyId = co.ComId
                                      INNER JOIN Payment p ON o.orderId = p.orderID";


                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " AND (o.orderId=" + id + " OR u.Name LIKE '%" + searchValue + "%')";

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

                dgvOrderDetailsShow.DataSource = result.Data;
                dgvOrderDetailsShow.Refresh();
                dgvOrderDetailsShow.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }


        private void OrderDetailsShow_Load(object sender, EventArgs e)
        {

            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.loadOrderInfoComm();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadOrderInfoComm(txtSearch.Text);
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            this.loadOrderInfoComm();
        }

        private void dgvOrderDetailsShow_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Orderid = Convert.ToInt32(dgvOrderDetailsShow.Rows[e.RowIndex].Cells["orderId"].Value);

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string query1 = "DELETE from placeOrder WHERE orderId=" + Orderid;

                var result1 = DbHelper.ExecuteNonResultQuery(query1);
                if (result1.HasError)
                {
                    MessageBox.Show(result1.Message);
                    return;
                }

                string query2 = "DELETE from OrderDetails WHERE ORDERid=" + Orderid;

                var result2 = DbHelper.ExecuteNonResultQuery(query2);
                if (result2.HasError)
                {
                    MessageBox.Show(result2.Message);
                    return;
                }

                string query3 = "DELETE from Payment WHERE orderID=" + Orderid;

                var result3 = DbHelper.ExecuteNonResultQuery(query3);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }

                MessageBox.Show("Deleted Order");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return;
            }

        }

        private void OrderDetailsShow_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
