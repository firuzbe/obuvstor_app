using System;
using System.Linq;
using System.Windows.Forms;

namespace ObuviCompany
{
    public partial class AdminForm : Form
    {
        private User currentUser;
        private UserRepository userRepository;
        private ProductRepository productRepository;
        private OrderRepository orderRepository;

        public AdminForm(User user)
        {
            currentUser = user;
            userRepository = new UserRepository();
            productRepository = new ProductRepository();
            orderRepository = new OrderRepository();

            InitializeComponent();
            InitializeAdminData(); // Изменили название метода
        }

        private void ButtonAddUser_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления пользователя", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonEditUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                MessageBox.Show("Функция редактирования пользователя", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ButtonDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MessageBox.Show("Пользователь удален", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ButtonAddProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления товара", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonEditProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                MessageBox.Show("Функция редактирования товара", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ButtonDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MessageBox.Show("Товар удален", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ComboBoxReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxReports.SelectedIndex)
            {
                case 0: LoadSalesReport(); break;
                case 1: LoadStockReport(); break;
                case 2: LoadStatisticsReport(); break;
            }
        }

        private void LoadUsers()
        {
            var users = userRepository.GetAllUsers();
            dataGridViewUsers.DataSource = users;
        }

        private void LoadProducts()
        {
            var products = productRepository.GetAllProducts();
            dataGridViewProducts.DataSource = products;
        }

        private void LoadOrders()
        {
            var orders = orderRepository.GetAllOrders();
            dataGridViewOrders.DataSource = orders.Select(order => new
            {
                Номер = order.Id,
                Клиент = order.ClientName,
                Дата = order.OrderDate.ToShortDateString(),
                Статус = order.Status,
                Код = order.Code
            }).ToList();
        }

        private void LoadSalesReport()
        {
            var orders = orderRepository.GetAllOrders();
            var reportData = orders.SelectMany(order => order.Items.Select(item => new
            {
                НомерЗаказа = order.Id,
                Товар = item.ProductSKU,
                Количество = item.Quantity,
                Дата = order.OrderDate.ToShortDateString(),
                Статус = order.Status
            })).ToList();

            dataGridViewReports.DataSource = reportData;
        }

        private void LoadStockReport()
        {
            var products = productRepository.GetAllProducts();
            var reportData = products.Select(p => new
            {
                Артикул = p.SKU,
                Наименование = p.Name,
                Категория = p.Category,
                Количество = 0,
                Цена = p.Price
            }).ToList();

            dataGridViewReports.DataSource = reportData;
        }

        private void LoadStatisticsReport()
        {
            var orders = orderRepository.GetAllOrders();
            var products = productRepository.GetAllProducts();

            var statistics = products.Select(product => new
            {
                Товар = product.Name,
                Продано = orders.SelectMany(o => o.Items)
                              .Where(i => i.ProductSKU == product.SKU)
                              .Sum(i => i.Quantity),
                Остаток = 0,
                ОбщаяВыручка = orders.SelectMany(o => o.Items)
                                   .Where(i => i.ProductSKU == product.SKU)
                                   .Sum(i => i.Quantity * product.Price)
            }).ToList();

            dataGridViewReports.DataSource = statistics;
        }

        // Изменили название метода чтобы избежать конфликта
        private void InitializeAdminData()
        {
            LoadUsers();
            LoadProducts();
            LoadOrders();

            if (comboBoxReports.Items.Count > 0)
                comboBoxReports.SelectedIndex = 0;
        }
    }
}