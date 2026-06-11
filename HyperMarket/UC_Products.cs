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
    public partial class UC_Products : UserControl
    {
        public UC_Products()
        {
            InitializeComponent();
        }
        public ProductDto ProductProperty { get; set; }
        private void UC_Products_Load(object sender, EventArgs e)
        {
            if (ProductProperty != null)
            {
                lblname.Text = ProductProperty.Title;
                lblproductsitem.Text = ProductProperty.Number.ToString();
                lblprice.Text = ProductProperty.Price.ToString("#,#");
                if (!string.IsNullOrEmpty(ProductProperty.Picture) && File.Exists(ProductProperty.Picture))
                    pictureBox1.ImageLocation = ProductProperty.Picture;
                else
                    pictureBox1.ImageLocation = @"D:\pictures\NoImage.png";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //اضافه کردن محصول به لیست سفارشات مشتری
        }
    }
}
