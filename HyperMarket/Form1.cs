using HyperBLL;
using HyperShare;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyperMarket
{
    public partial class frmLogin : Form
    {
        SellerService sellerService;
        public frmLogin()
        {
            InitializeComponent();
            sellerService = new SellerService();
        }

        private void lblsignup_MouseEnter(object sender, EventArgs e)
        {
            lblsignup.ForeColor = Color.White;
        }

        private void lblsignup_MouseLeave(object sender, EventArgs e)
        {
            lblsignup.ForeColor = Color.Black;
        }

        private void btnenter_Click(object sender, EventArgs e)
        {
            if(txtusername.Text != "" && txtpassword.Text != "")
            {
                if (UserDto.userType == UserDto.UserType.Seller)
                {
                    var res = sellerService.ExistSeller(txtusername.Text, txtpassword.Text);
                    MessageBox.Show(res.Message);
                    if (res.IsValid)
                    {
                        frmMenu frmMenu = new frmMenu();
                        frmMenu.ShowDialog();
                    }
                }
                else if(UserDto.userType == UserDto.UserType.Customer)
                {
                    //دنبال خریدار در جدول Customers بگرد
                }
            }
            else
            {
                MessageBox.Show("موارد خواسته شده را کامل کنید");
            }
        }

        private void lblsignup_Click(object sender, EventArgs e)
        {
            FrmSignUp frmSignUp = new FrmSignUp();
            frmSignUp.ShowDialog();
        }

        private void btnenter_MouseEnter(object sender, EventArgs e)
        {
            btnenter.ForeColor = Color.Black;
            btnenter.BackColor = Color.White;
        }

        private void btnenter_MouseLeave(object sender, EventArgs e)
        {
            btnenter.ForeColor = Color.White;
            btnenter.BackColor = Color.Black;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if(pictureBox1.ImageLocation == "EyeShow.jpg")
            {
                pictureBox1.ImageLocation = "EyeHide.jpg";
                txtpassword.PasswordChar = '\0';
            }
            else if(pictureBox1.ImageLocation == "EyeHide.jpg")
            {
                pictureBox1.ImageLocation = "EyeShow.jpg";
                txtpassword.PasswordChar = '*';
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = "EyeShow.jpg";
            txtpassword.PasswordChar = '*';
        }
    }
}
