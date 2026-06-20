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
    public partial class SellerDeshboard : Form
    {
        public SellerDeshboard()
        {
            InitializeComponent();
        }

        private void btnManageUser_Click(object sender, EventArgs e)
        {
            SellMedicineView s = new SellMedicineView();
            s.Show(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CompletedOrders c = new CompletedOrders();
            c.Show(this);
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            UpdateProfileView up = new UpdateProfileView();
            up.Show(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SellerDeshboard_Load(object sender, EventArgs e)
        {

        }
    }
}
