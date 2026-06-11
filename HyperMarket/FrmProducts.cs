using HyperBLL;
using HyperDAL;
using HyperDAL.Entity;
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

namespace HyperMarket
{
    public partial class FrmProducts : Form
    {
        public FrmProducts()
        {
            InitializeComponent();
        }
        HyperMarketDbContext db = new HyperMarketDbContext();
        private void FrmProducts_Load(object sender, EventArgs e)
        {
            var products = GetProducts();
            if(products != null)
            {
                int CuontAll = products.Count;
                var pages = (CuontAll / 20) + 1;
                for (int i = 0; i < pages; i++)
                {
                    Button button = new Button
                    {
                        Text = (i + 1).ToString(),
                        AutoSize = true,
                    };
                    button.Click += Button_Click;
                    flowLayoutPanel2.Controls.Add(button);
                }
                ShowProducts(1);
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            var btn = sender as Button;
            ShowProducts(int.Parse(btn.Text));
        }

        private void ShowProducts(int pagenumber)
        {
            var product = GetProducts();
            var products = product.Skip((pagenumber - 1) * 20).Take(20).ToList();
            foreach (var pro in products)
            {
                UC_Products uc = new UC_Products();
                uc.ProductProperty = pro;
                flowLayoutPanel1.Controls.Add(uc);
            }
        }

        private List<ProductDto> GetProducts()
        {
            ProductService productService = new ProductService();
            var result = productService.GetProduct();
            if(result.IsValid)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
    }
}
