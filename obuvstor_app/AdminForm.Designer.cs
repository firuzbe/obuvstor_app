using System.Windows.Forms;

namespace ObuviCompany
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControlMain;
        private Label labelUserName;
        private DataGridView dataGridViewUsers;
        private DataGridView dataGridViewProducts;
        private DataGridView dataGridViewOrders;
        private DataGridView dataGridViewReports;
        private Button buttonAddUser;
        private Button buttonEditUser;
        private Button buttonDeleteUser;
        private Button buttonAddProduct;
        private Button buttonEditProduct;
        private Button buttonDeleteProduct;
        private ComboBox comboBoxReports;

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
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = AppColors.PrimaryBackground;
            this.Font = AppFonts.NormalFont;
            this.Text = $"ООО 'Обувь' - Администрирование - {currentUser.Role}";

            // Заголовок с ФИО пользователя
            labelUserName = new Label
            {
                Text = currentUser.FullName,
                Location = new System.Drawing.Point(700, 10),
                Size = new System.Drawing.Size(280, 25),
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Font = AppFonts.TitleFont,
                ForeColor = AppColors.AccentColor
            };

            // Основной TabControl
            tabControlMain = new TabControl
            {
                Location = new System.Drawing.Point(10, 40),
                Size = new System.Drawing.Size(970, 600)
            };

            this.Controls.Add(labelUserName);
            this.Controls.Add(tabControlMain);
        }

        private void SetupUserInterface()
        {
            if (currentUser.Role == "Администратор")
            {
                CreateUsersTab();
            }

            CreateProductsTab();
            CreateOrdersTab();
            CreateReportsTab();
        }

        private void CreateUsersTab()
        {
            var tabUsers = new TabPage("Пользователи");
            tabControlMain.TabPages.Add(tabUsers);

            dataGridViewUsers = new DataGridView
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(800, 400),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            StyleDataGridView(dataGridViewUsers);

            buttonAddUser = new StyledButton { Text = "Добавить", Location = new System.Drawing.Point(20, 440) };
            buttonEditUser = new StyledButton { Text = "Редактировать", Location = new System.Drawing.Point(150, 440) };
            buttonDeleteUser = new StyledButton { Text = "Удалить", Location = new System.Drawing.Point(280, 440) };

            buttonAddUser.Click += ButtonAddUser_Click;
            buttonEditUser.Click += ButtonEditUser_Click;
            buttonDeleteUser.Click += ButtonDeleteUser_Click;

            tabUsers.Controls.AddRange(new Control[] {
                dataGridViewUsers, buttonAddUser, buttonEditUser, buttonDeleteUser
            });

            LoadUsers();
        }

        private void CreateProductsTab()
        {
            var tabProducts = new TabPage("Управление товарами");
            tabControlMain.TabPages.Add(tabProducts);

            dataGridViewProducts = new DataGridView
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(800, 400),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            StyleDataGridView(dataGridViewProducts);

            buttonAddProduct = new StyledButton { Text = "Добавить", Location = new System.Drawing.Point(20, 440) };
            buttonEditProduct = new StyledButton { Text = "Редактировать", Location = new System.Drawing.Point(150, 440) };
            buttonDeleteProduct = new StyledButton { Text = "Удалить", Location = new System.Drawing.Point(280, 440) };

            buttonAddProduct.Click += ButtonAddProduct_Click;
            buttonEditProduct.Click += ButtonEditProduct_Click;
            buttonDeleteProduct.Click += ButtonDeleteProduct_Click;

            tabProducts.Controls.AddRange(new Control[] {
                dataGridViewProducts, buttonAddProduct, buttonEditProduct, buttonDeleteProduct
            });

            LoadProducts();
        }

        private void CreateOrdersTab()
        {
            var tabOrders = new TabPage("Заказы");
            tabControlMain.TabPages.Add(tabOrders);

            dataGridViewOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true
            };
            StyleDataGridView(dataGridViewOrders);

            tabOrders.Controls.Add(dataGridViewOrders);
            LoadOrders();
        }

        private void CreateReportsTab()
        {
            var tabReports = new TabPage("Отчеты");
            tabControlMain.TabPages.Add(tabReports);

            comboBoxReports = new ComboBox
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxReports.Items.AddRange(new string[]
            {
                "Отчет по продажам",
                "Отчет по остаткам",
                "Статистика продаж"
            });
            comboBoxReports.SelectedIndexChanged += ComboBoxReports_SelectedIndexChanged;

            dataGridViewReports = new DataGridView
            {
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(800, 400),
                ReadOnly = true
            };
            StyleDataGridView(dataGridViewReports);

            tabReports.Controls.Add(comboBoxReports);
            tabReports.Controls.Add(dataGridViewReports);

            if (comboBoxReports.Items.Count > 0)
                comboBoxReports.SelectedIndex = 0;
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = AppColors.PrimaryBackground;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AppColors.SecondaryBackground,
                ForeColor = AppColors.TextColor,
                Font = AppFonts.TitleFont
            };
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DefaultCellStyle.Font = AppFonts.NormalFont;
        }
    }
}