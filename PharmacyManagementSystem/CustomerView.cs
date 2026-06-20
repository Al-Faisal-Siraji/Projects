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
    public partial class CustomerView : Form
    {
        public CustomerView()
        {
            InitializeComponent();
        }

        private void CustomerView_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
        }

        private void CustomerView_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnOrderPlace_Click(object sender, EventArgs e)
        {
            PlaceOrder p = new PlaceOrder();
            p.Show(this);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            UpdateProfileView up = new UpdateProfileView();
            up.Show(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGivenOrders_Click(object sender, EventArgs e)
        {
            GivenOrders p = new GivenOrders();
            p.Show(this);
        }
    }
}
