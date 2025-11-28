using System.Drawing;
using System.Windows.Forms;

namespace ObuviCompany
{
    partial class ProductsForm
    {
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel flowLayoutProducts;
        private DataGridView dataGridViewOrders;
        private DataGridView dataGridViewCart;
        private ComboBox comboBoxPickupPoints;
        private Label labelTotal;
        private Button buttonCheckout;
        private Label labelPickupPoint;
        private Label labelOrders;
        private Label labelCart;
        private Panel panelMain;
        private SplitContainer splitContainerMain;
        private Panel panelProducts;
        private Panel panelBottom;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Text = "Каталог обуви - " + currentUser.FullName;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Основной контейнер
            this.splitContainerMain = new SplitContainer();
            this.splitContainerMain.Dock = DockStyle.Fill;
            this.splitContainerMain.Orientation = Orientation.Horizontal;
            this.splitContainerMain.SplitterDistance = 400;
            this.splitContainerMain.FixedPanel = FixedPanel.Panel2;

            // Верхняя панель - продукты
            this.panelProducts = new Panel();
            this.panelProducts.Dock = DockStyle.Fill;
            this.panelProducts.BorderStyle = BorderStyle.FixedSingle;

            this.flowLayoutProducts = new FlowLayoutPanel();
            this.flowLayoutProducts.Dock = DockStyle.Fill;
            this.flowLayoutProducts.AutoScroll = true;
            this.flowLayoutProducts.Padding = new Padding(10);
            this.flowLayoutProducts.BackColor = Color.White;

            // Нижняя панель
            this.panelBottom = new Panel();
            this.panelBottom.Dock = DockStyle.Fill;

            // Создаем вкладки для нижней панели
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // Вкладка корзины
            TabPage tabCart = new TabPage();
            tabCart.Text = "Корзина";
            tabCart.Padding = new Padding(5);

            // Вкладка заказов
            TabPage tabOrders = new TabPage();
            tabOrders.Text = "Мои заказы";
            tabOrders.Padding = new Padding(5);

            // Элементы для вкладки корзины
            this.dataGridViewCart = new DataGridView();
            this.dataGridViewCart.Dock = DockStyle.Top;
            this.dataGridViewCart.Height = 200;
            this.dataGridViewCart.ReadOnly = true;
            this.dataGridViewCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Panel cartControlsPanel = new Panel();
            cartControlsPanel.Dock = DockStyle.Fill;
            cartControlsPanel.Padding = new Padding(5);

            this.labelPickupPoint = new Label();
            this.labelPickupPoint.Text = "Пункт выдачи:";
            this.labelPickupPoint.Location = new Point(10, 10);
            this.labelPickupPoint.Size = new Size(80, 20);

            this.comboBoxPickupPoints = new ComboBox();
            this.comboBoxPickupPoints.Location = new Point(100, 10);
            this.comboBoxPickupPoints.Size = new Size(300, 25);
            this.comboBoxPickupPoints.DropDownStyle = ComboBoxStyle.DropDownList;

            this.buttonCheckout = new Button();
            this.buttonCheckout.Text = "Оформить заказ";
            this.buttonCheckout.Location = new Point(420, 10);
            this.buttonCheckout.Size = new Size(120, 25);
            this.buttonCheckout.BackColor = Color.LightGreen;
            this.buttonCheckout.Name = "buttonCheckout";

            this.labelTotal = new Label();
            this.labelTotal.Text = "Итого: 0 руб.";
            this.labelTotal.Location = new Point(560, 10);
            this.labelTotal.Size = new Size(200, 25);
            this.labelTotal.Font = new Font("Arial", 10, FontStyle.Bold);
            this.labelTotal.ForeColor = Color.DarkBlue;

            // Элементы для вкладки заказов
            this.dataGridViewOrders = new DataGridView();
            this.dataGridViewOrders.Dock = DockStyle.Fill;
            this.dataGridViewOrders.ReadOnly = true;
            this.dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Сборка вкладки корзины
            cartControlsPanel.Controls.Add(this.labelPickupPoint);
            cartControlsPanel.Controls.Add(this.comboBoxPickupPoints);
            cartControlsPanel.Controls.Add(this.buttonCheckout);
            cartControlsPanel.Controls.Add(this.labelTotal);

            SplitContainer cartSplit = new SplitContainer();
            cartSplit.Dock = DockStyle.Fill;
            cartSplit.Orientation = Orientation.Horizontal;
            cartSplit.SplitterDistance = 200;
            cartSplit.Panel1.Controls.Add(this.dataGridViewCart);
            cartSplit.Panel2.Controls.Add(cartControlsPanel);

            tabCart.Controls.Add(cartSplit);

            // Сборка вкладки заказов
            tabOrders.Controls.Add(this.dataGridViewOrders);

            // Добавление вкладок
            tabControl.TabPages.Add(tabCart);
            tabControl.TabPages.Add(tabOrders);

            // Сборка основной структуры
            this.panelProducts.Controls.Add(this.flowLayoutProducts);
            this.splitContainerMain.Panel1.Controls.Add(this.panelProducts);
            this.splitContainerMain.Panel2.Controls.Add(tabControl);

            this.Controls.Add(this.splitContainerMain);

            // Вызов метода настройки интерфейса после инициализации компонентов
            this.Load += (s, e) => { SetupUserInterface(); };
        }
    }
}