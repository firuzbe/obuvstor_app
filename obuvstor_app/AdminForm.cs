using System;
using System.Collections.Generic;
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
            InitializeComponent(); // Должен быть первым!

            currentUser = user;
            userRepository = new UserRepository();
            productRepository = new ProductRepository();
            orderRepository = new OrderRepository();

            InitializeAdminData();
        }

        private void ButtonAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Функция добавления пользователя", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers?.SelectedRows?.Count > 0)
                {
                    MessageBox.Show("Функция редактирования пользователя", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите пользователя для редактирования", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers?.SelectedRows?.Count > 0)
                {
                    var result = MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show("Пользователь удален", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Выберите пользователя для удаления", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Функция добавления товара", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonEditProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewProducts?.SelectedRows?.Count > 0)
                {
                    MessageBox.Show("Функция редактирования товара", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите товар для редактирования", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewProducts?.SelectedRows?.Count > 0)
                {
                    var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show("Товар удален", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для удаления", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboBoxReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxReports?.SelectedIndex >= 0)
                {
                    switch (comboBoxReports.SelectedIndex)
                    {
                        case 0:
                            LoadSalesReport();
                            break;
                        case 1:
                            LoadStockReport();
                            break;
                        case 2:
                            LoadStatisticsReport();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                if (dataGridViewUsers == null)
                {
                    MessageBox.Show("Таблица пользователей не инициализирована", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (userRepository == null)
                {
                    userRepository = new UserRepository();
                }

                var users = userRepository.GetAllUsers() ?? new List<User>();

                dataGridViewUsers.Rows.Clear();

                foreach (var user in users)
                {
                    if (user != null)
                    {
                        dataGridViewUsers.Rows.Add(
                            user.Id,
                            user.Login ?? string.Empty,
                            user.Role ?? string.Empty
                        );
                    }
                }

                // Обновляем отображение
                dataGridViewUsers.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Устанавливаем пустой источник данных при ошибке
                dataGridViewUsers.Rows.Clear();
            }
        }

        private void LoadProducts()
        {
            try
            {
                if (dataGridViewProducts == null)
                {
                    MessageBox.Show("Таблица товаров не инициализирована", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (productRepository == null)
                {
                    productRepository = new ProductRepository();
                }

                var products = productRepository.GetAllProducts();

                // Защита от null
                dataGridViewProducts.DataSource = products ?? new List<Product>();

                // Обновляем отображение
                dataGridViewProducts.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Устанавливаем пустой источник данных при ошибке
                dataGridViewProducts.DataSource = new List<Product>();
            }
        }

        private void LoadOrders()
        {
            try
            {
                if (dataGridViewOrders == null)
                {
                    MessageBox.Show("Таблица заказов не инициализирована", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (orderRepository == null)
                {
                    orderRepository = new OrderRepository();
                }

                var orders = orderRepository.GetAllOrders() ?? new List<Order>();

                var orderData = orders.Select(order => new
                {
                    Номер = order?.Id ?? 0,
                    Клиент = order?.ClientName ?? "Неизвестный клиент",
                    Дата = order?.OrderDate.ToShortDateString() ?? DateTime.Now.ToShortDateString(),
                    Статус = order?.Status ?? "Неизвестен",
                    Код = order?.Code ?? "Нет кода"
                }).ToList();

                dataGridViewOrders.DataSource = orderData;
                dataGridViewOrders.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                dataGridViewOrders.DataSource = new List<object>();
            }
        }

        private void LoadSalesReport()
        {
            try
            {
                if (dataGridViewReports == null) return;

                var orders = orderRepository?.GetAllOrders() ?? new List<Order>();
                var reportData = orders.SelectMany(order =>
                {
                    var items = order?.Items ?? new List<OrderItem>();
                    return items.Select(item => new
                    {
                        НомерЗаказа = order?.Id ?? 0,
                        Товар = item?.ProductSKU ?? "Неизвестный товар",
                        Количество = item?.Quantity ?? 0,
                        Дата = order?.OrderDate.ToShortDateString() ?? DateTime.Now.ToShortDateString(),
                        Статус = order?.Status ?? "Неизвестен"
                    });
                }).ToList();

                dataGridViewReports.DataSource = reportData;
                dataGridViewReports.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета продаж: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (dataGridViewReports != null)
                    dataGridViewReports.DataSource = new List<object>();
            }
        }

        private void LoadStockReport()
        {
            try
            {
                if (dataGridViewReports == null) return;

                var products = productRepository?.GetAllProducts() ?? new List<Product>();
                var reportData = products.Select(p => new
                {
                    Артикул = p?.SKU ?? "Неизвестный артикул",
                    Наименование = p?.Name ?? "Неизвестный товар",
                    Категория = p?.Category ?? "Без категории",
                    Количество = 0, // Здесь нужно использовать реальное количество со склада
                    Цена = p?.Price ?? 0
                }).ToList();

                dataGridViewReports.DataSource = reportData;
                dataGridViewReports.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета остатков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (dataGridViewReports != null)
                    dataGridViewReports.DataSource = new List<object>();
            }
        }

        private void LoadStatisticsReport()
        {
            try
            {
                if (dataGridViewReports == null) return;

                var orders = orderRepository?.GetAllOrders() ?? new List<Order>();
                var products = productRepository?.GetAllProducts() ?? new List<Product>();

                var statistics = products.Select(product => new
                {
                    Товар = product?.Name ?? "Неизвестный товар",
                    Продано = orders.SelectMany(o => o?.Items ?? new List<OrderItem>())
                                  .Where(i => i?.ProductSKU == product?.SKU)
                                  .Sum(i => i?.Quantity ?? 0),
                    Остаток = 0, // Здесь нужно использовать реальные остатки
                    ОбщаяВыручка = orders.SelectMany(o => o?.Items ?? new List<OrderItem>())
                                       .Where(i => i?.ProductSKU == product?.SKU)
                                       .Sum(i => (i?.Quantity ?? 0) * (product?.Price ?? 0))
                }).ToList();

                dataGridViewReports.DataSource = statistics;
                dataGridViewReports.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистического отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (dataGridViewReports != null)
                    dataGridViewReports.DataSource = new List<object>();
            }
        }

        private void InitializeAdminData()
        {
            try
            {
                // Проверяем инициализацию всех критических компонентов
                if (dataGridViewUsers == null || dataGridViewProducts == null ||
                    dataGridViewOrders == null || dataGridViewReports == null ||
                    comboBoxReports == null)
                {
                    throw new InvalidOperationException("Не все компоненты формы инициализированы корректно");
                }

                // Загружаем данные
                LoadUsers();
                LoadProducts();
                LoadOrders();

                // Инициализируем комбобокс отчетов
                if (comboBoxReports.Items.Count == 0)
                {
                    comboBoxReports.Items.AddRange(new object[] {
                        "Отчет по продажам",
                        "Отчет по остаткам",
                        "Статистический отчет"
                    });
                }

                if (comboBoxReports.Items.Count > 0)
                    comboBoxReports.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации данных администратора: {ex.Message}", "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Можно добавить логирование ошибки
                // Logger.Error(ex, "Ошибка инициализации AdminForm");
            }
        }

        // Дополнительный метод для обновления всех данных
        public void RefreshAllData()
        {
            try
            {
                LoadUsers();
                LoadProducts();
                LoadOrders();

                // Обновляем текущий отчет
                ComboBoxReports_SelectedIndexChanged(comboBoxReports, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик события загрузки формы (на случай дополнительной инициализации)
        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }
    }
}