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
    public partial class AdminDeshboard : Form
    {
        public AdminDeshboard()
        {
            InitializeComponent();
        }

        private void AdminDeshboard_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
        }

        private void AdminDeshboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void btnManageUser_Click(object sender, EventArgs e)
        {
            ManageUser obj = new ManageUser();
            obj.Show(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerDetailShow frm = new CustomerDetailShow();
            frm.Show(this);
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            OrderDetailsShow obj = new OrderDetailsShow();
            obj.Show(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CompanyManageView com = new CompanyManageView();
            com.Show(this);
        }

        private void btnManageCatagoryandCompany_Click(object sender, EventArgs e)
        {
            ManageCategoryandCompanyView cate = new ManageCategoryandCompanyView();
            cate.Show(this);
        }

        private void btnMediManage_Click(object sender, EventArgs e)
        {
            MedicineManage m = new MedicineManage();
            m.Show(this);
        }

        private void btnUserType_Click(object sender, EventArgs e)
        {
            ManageUserType mnu = new ManageUserType();
            mnu.Show(this);
        }
    }
}
