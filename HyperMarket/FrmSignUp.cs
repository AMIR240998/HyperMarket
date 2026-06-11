using HyperBLL;
using HyperShare;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HyperMarket
{
    public partial class FrmSignUp : Form
    {
        SellerService sellerService;
        public FrmSignUp()
        {
            InitializeComponent();
            sellerService = new SellerService();
        }

        private async void btnsave_Click(object sender, EventArgs e)
        {
            if(UserDto.userType == UserDto.UserType.Seller)
            {
                SellerDto sellerDto = new SellerDto()
                {
                    FirstName = txtname.Text,
                    LastName = txtlastname.Text,
                    Email = txtemail.Text,
                    UserName = txtusername.Text,
                    Password = txtpassword.Text,
                };
                if (sellerDto.IsValid)
                {
                    var CheckRetry = sellerService.CheckExistUsername(sellerDto.UserName);
                    if (CheckRetry.IsValid)
                    {
                        var result = await sellerService.InsertAsync(sellerDto);
                        if (result.IsValid)
                        {
                            MessageBox.Show(result.Message, "ثبت");
                            sellerDto.Id = result.Data;
                            frmMenu frmMenu = new frmMenu();
                            frmMenu.ShowDialog();
                        }
                        else
                            MessageBox.Show(result.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("متاسفانه این نام کاربری قبلا انتخاب شده است");
                        txtusername.Clear();
                    }
                }
                else
                {
                    MessageBox.Show(sellerDto.ErrorMessage, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if(UserDto.userType == UserDto.UserType.Customer)
            {
                MessageBox.Show("Test");
            }
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            CheckLanguageTextBox(txtemail);
        }



        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            CheckLanguageTextBox(txtusername);
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            CheckLanguageTextBox(txtpassword);
        }

        private void CheckLanguageTextBox(TextBox text)
        {
            foreach (char item in text.Text)
            {
                if (item >= 'آ' && item <= 'ی')
                {
                    MessageBox.Show("لطفا از زبان فارسی استفاده نکنید");
                    text.Clear();
                }
            }
        }
    }
}
