using HyperBLL;
using HyperShare;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyperMarket
{
    public partial class frmManageAcount : Form
    {

        public int UserId { get; set; }

        //UserService userService;
        frmLogin frmLogin;
        public frmManageAcount()
        {
            //userService = new UserService();
            frmLogin = new frmLogin();
            InitializeComponent();
        }

        private void frmManageAcount_Load(object sender, EventArgs e)
        {
            //var result = userService.GetUser(this.UserId);
            //if (result.IsValid)
            //{
            //    txtname.Text = result.Data.First().FirstName;
            //    txtlastname.Text = result.Data.First().LastName;
            //    txtemail.Text = result.Data.First().Email;
            //    txtusername.Text = result.Data.First().UserName;
            //    txtpassword.Text = result.Data.First().Password;
            //}
            //else
            //{
            //    MessageBox.Show("متاسفانه کاربر یافت نشد");
            //    this.Close();
            //}
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //var a = MessageBox.Show("آیا از حذف حساب خود مطمئن هستید؟","حذف",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            //if(a == DialogResult.Yes)
            //{
            //    var result = userService.Delete(this.UserId);
            //    if(result.IsValid)
            //    {
            //        MessageBox.Show(result.Message);
            //        frmLogin.ShowDialog();
            //    }
            //}
        }
    }
}
