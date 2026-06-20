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
    public partial class CompletedOrders : Form
    {
        public CompletedOrders()
        {
            InitializeComponent();
        }

        public static int selectedCompletedOrderId = -1;

        private void loadCompletedOrders(string searchValue = "")
        {
            try
            {
                string query = @"SELECT o.orderId, 
                                        o.customerId, 
                                        u.Name, 
                                        o.totalAmount, 
                                        o.orderDate
                                 FROM placeOrder o
                                 JOIN UserInfo u ON o.customerId = u.UserId
                                 WHERE o.Status = 'Delivered'";   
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

                dgvCompletedOrders.DataSource = result.Data;
                dgvCompletedOrders.Refresh();
                dgvCompletedOrders.ClearSelection();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void CompletedOrders_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            this.loadCompletedOrders();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.loadCompletedOrders(txtSearch.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.loadCompletedOrders();
        }

       

        private void dgvCompletedOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCompletedOrderId = Convert.ToInt32(dgvCompletedOrders.Rows[e.RowIndex].Cells["dgvCompletedOrderId"].Value);
                MessageBox.Show("Selected ID: " + selectedCompletedOrderId);
            }
        }

        private void CompletedOrders_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }

        }
    }
}
