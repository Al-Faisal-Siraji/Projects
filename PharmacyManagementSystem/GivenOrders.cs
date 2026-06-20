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
    public partial class GivenOrders : Form
    {
        public GivenOrders()
        {
            InitializeComponent();
        }

        private void loadGivenOrdersComm(string searchValue = "")
        {

            if (this.Owner != null)
            {
                this.Owner.Hide();
            }


            try
            {
                string query = @"
                                 SELECT 
                                 po.orderId,
                                 po.orderDate,
                                 po.totalAmount,
                                 po.status,
                                 od.MediId,
                                 m.Name,
                                 od.quantity,
                                 od.priceAtSell
                                 FROM placeOrder po
                                 INNER JOIN OrderDetails od ON po.orderId = od.ORDERid
                                 INNER JOIN Medicine m ON od.MediId = m.MedicineId
                                 WHERE po.customerId = " + LogIn.LoggedInUserId;

                if (!string.IsNullOrEmpty(searchValue))
                {
                    int id;
                    if (int.TryParse(searchValue, out id))
                    {
                        query += " AND (po.orderId = " + id + " OR od.MediId = " + id + ")";

                    }
                    else
                    {
                        query += " AND m.Name LIKE '%" + searchValue + "%'";
                    }
                }

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                dgvGivenOrders.DataSource = result.Data;
                dgvGivenOrders.Refresh();
                dgvGivenOrders.ClearSelection();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }

        private void GivenOrders_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            this.loadGivenOrdersComm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.loadGivenOrdersComm(txtSearch.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.loadGivenOrdersComm();
        }

        private void GivenOrders_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
