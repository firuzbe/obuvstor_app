using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ObuviCompany
{
    public class ProductItemControl : UserControl
    {
        private Product product;
        private User currentUser;
        private PictureBox pictureBoxProduct;
        private Label labelCategory;
        private Label labelName;
        private Label labelDescription;
        private Label labelManufacturer;
        private Label labelSupplier;
        private Label labelOriginalPrice;
        private Label labelFinalPrice;
        private Label labelUnit;
        private Label labelStock;
        private Label labelDiscount;
        private Button buttonAddToCart;

        public ProductItemControl(Product product, User currentUser)
        {
            this.product = product;
            this.currentUser = currentUser;
            InitializeComponent();
            ApplyProductStyle();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 220);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Margin = new Padding(5);

            var mainPanel = new Panel { Dock = DockStyle.Fill };

            // Изображение товара
            pictureBoxProduct = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(150, 150),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            var infoPanel = new Panel
            {
                Location = new Point(170, 10),
                Size = new Size(500, 180)
            };

            // Заголовок
            labelCategory = new Label
            {
                Text = product.Category,
                Location = new Point(0, 0),
                Size = new Size(200, 20),
                Font = AppFonts.TitleFont
            };

            labelName = new Label
            {
                Text = product.Name,
                Location = new Point(210, 0),
                Size = new Size(280, 20),
                Font = AppFonts.TitleFont
            };

            // Артикул
            var labelSKU = new Label
            {
                Text = $"Артикул: {product.SKU}",
                Location = new Point(0, 25),
                Size = new Size(150, 20),
                Font = AppFonts.SmallFont,
                ForeColor = Color.Gray
            };

            // Описание товара
            labelDescription = new Label
            {
                Text = $"Описание товара: {product.Description}",
                Location = new Point(0, 45),
                Size = new Size(480, 40),
                Font = AppFonts.NormalFont
            };

            // Производитель и поставщик
            labelManufacturer = new Label
            {
                Text = $"Производитель: {product.Manufacturer}",
                Location = new Point(0, 85),
                Size = new Size(240, 20),
                Font = AppFonts.NormalFont
            };

            labelSupplier = new Label
            {
                Text = $"Поставщик: {product.Supplier}",
                Location = new Point(250, 85),
                Size = new Size(230, 20),
                Font = AppFonts.NormalFont
            };

            // Цены
            var pricePanel = new Panel
            {
                Location = new Point(0, 110),
                Size = new Size(300, 25)
            };

            labelOriginalPrice = new Label
            {
                Text = $"Цена: {product.Price:C}",
                Location = new Point(0, 0),
                Size = new Size(100, 20),
                Font = AppFonts.NormalFont
            };

            labelFinalPrice = new Label
            {
                Location = new Point(110, 0),
                Size = new Size(120, 20),
                Font = AppFonts.NormalFont,
                ForeColor = AppColors.TextColor
            };

            // Единица измерения и количество
            labelUnit = new Label
            {
                Text = $"Единица измерения: {product.Unit}",
                Location = new Point(0, 135),
                Size = new Size(180, 20),
                Font = AppFonts.NormalFont
            };

            labelStock = new Label
            {
                Text = $"Количество на складе: {product.Quantity}",
                Location = new Point(190, 135),
                Size = new Size(180, 20),
                Font = AppFonts.NormalFont
            };

            // Скидка
            labelDiscount = new Label
            {
                Text = $"Скидка: {product.Discount}%",
                Location = new Point(380, 135),
                Size = new Size(100, 20),
                Font = AppFonts.NormalFont
            };

            // Кнопка добавления в корзину
            buttonAddToCart = new StyledButton
            {
                Text = "В корзину",
                Location = new Point(600, 80),
                Size = new Size(100, 30)
            };
            buttonAddToCart.Click += ButtonAddToCart_Click;

            pricePanel.Controls.Add(labelOriginalPrice);
            pricePanel.Controls.Add(labelFinalPrice);

            infoPanel.Controls.Add(labelCategory);
            infoPanel.Controls.Add(labelName);
            infoPanel.Controls.Add(labelSKU);
            infoPanel.Controls.Add(labelDescription);
            infoPanel.Controls.Add(labelManufacturer);
            infoPanel.Controls.Add(labelSupplier);
            infoPanel.Controls.Add(pricePanel);
            infoPanel.Controls.Add(labelUnit);
            infoPanel.Controls.Add(labelStock);
            infoPanel.Controls.Add(labelDiscount);

            mainPanel.Controls.Add(pictureBoxProduct);
            mainPanel.Controls.Add(infoPanel);
            mainPanel.Controls.Add(buttonAddToCart);
            this.Controls.Add(mainPanel);
        }

        private void ApplyProductStyle()
        {
            string imageDirectory = Path.Combine(Application.StartupPath, "Images");
            string imagePath = Path.Combine(imageDirectory, product.ImagePath);

            if (!string.IsNullOrEmpty(product.ImagePath) && File.Exists(imagePath))
            {
                try
                {
                    pictureBoxProduct.Image = Image.FromFile(imagePath);
                }
                catch
                {
                    pictureBoxProduct.Image = CreatePlaceholderImage();
                }
            }
            else
            {
                pictureBoxProduct.Image = CreatePlaceholderImage();
            }

            if (product.Quantity <= 0)
            {
                this.BackColor = AppColors.OutOfStockColor;
                buttonAddToCart.Enabled = false;
                buttonAddToCart.Text = "Нет в наличии";
            }
            else if (product.Discount > 15)
            {
                this.BackColor = AppColors.HighDiscountColor;
                this.ForeColor = Color.White;
                foreach (Control control in GetAllControls(this))
                {
                    if (control is Label label)
                    {
                        label.ForeColor = Color.White;
                    }
                }
            }

            if (product.Discount > 0)
            {
                var finalPrice = product.Price * (1 - product.Discount / 100m);
                labelOriginalPrice.Font = AppFonts.StrikeThroughFont;
                labelOriginalPrice.ForeColor = AppColors.StrikeThroughColor;
                labelFinalPrice.Text = $"{finalPrice:C}";
                labelDiscount.ForeColor = AppColors.AccentColor;
                labelDiscount.Font = new Font(AppFonts.NormalFont, FontStyle.Bold);
            }
            else
            {
                labelFinalPrice.Visible = false;
            }

            buttonAddToCart.Visible = (currentUser.Role == "Авторизированный клиент");
        }

        private void ButtonAddToCart_Click(object sender, EventArgs e)
        {
            var productsForm = Application.OpenForms.OfType<ProductsForm>().FirstOrDefault();
            if (productsForm != null)
            {
                productsForm.AddProductToCart(product, 1);
                MessageBox.Show("Товар добавлен в корзину!", "Корзина",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private Image CreatePlaceholderImage()
        {
            var bmp = new Bitmap(150, 150);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (var font = new Font("Times New Roman", 10))
                using (var brush = new SolidBrush(Color.DarkGray))
                {
                    var text = "Нет изображения";
                    var size = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        (150 - size.Width) / 2,
                        (150 - size.Height) / 2);
                }
            }
            return bmp;
        }

        private System.Collections.Generic.IEnumerable<Control> GetAllControls(Control control)
        {
            foreach (Control child in control.Controls)
            {
                yield return child;
                foreach (Control descendant in GetAllControls(child))
                    yield return descendant;
            }
        }
    }
}
