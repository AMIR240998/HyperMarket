using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyperMarket
{
    public partial class frmMenu : Form
    {
        public int UserId { get; set; }

        FrmProducts frmProducts;
        frmManageAcount frmManageAcount;
        public frmMenu()
        {
            frmProducts = new FrmProducts();
            frmManageAcount = new frmManageAcount();
            InitializeComponent();
        }

        private void btnShowProducts_Click(object sender, EventArgs e)
        {
            frmProducts.ShowDialog();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            frmManageAcount.UserId = this.UserId;
            frmManageAcount.ShowDialog();
        }
    }
}
