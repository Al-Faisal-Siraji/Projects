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
    public partial class ValidMedicine : Form
    {
        public ValidMedicine()
        {
            InitializeComponent();
        }

        private void ValidMedicine_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }

            try
            {
                string query = @"
                               SELECT 
                                 m.MedicineId,
                                 m.Name,
                                 m.BatchNumber,
                                 m.mfDate,
                                 m.ExpDate,
                                 m.Quantity,
                                 m.PricePerUnit,
                                 m.PricePerUnitBuying,
                                 c.CategoryTitle,
                                 co.CompanyTitle
                               FROM Medicine m
                               INNER JOIN Category c ON m.CatagoryId = c.CateId
                               INNER JOIN Company co ON m.CompanyId = co.ComId
                               WHERE m.ExpDate > GETDATE();";

                var result = DbHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                dgvValidMedicine.DataSource = result.Data;
                dgvValidMedicine.Refresh();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void ValidMedicine_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
        }
    }
}
