using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ObuviCompany
{
    public partial class ProductsForm : Form
    {
        private User currentUser;
        private ProductRepository productRepository;
        private OrderRepository orderRepository;
        private PickupPointRepository pickupPointRepository;
        private List<CartItem> cartItems;
        private List<PickupPoint> pickupPoints; // чтобы знать id выбранного пункта

        public ProductsForm(User user)
        {
            currentUser = user ?? throw new ArgumentNullException(nameof(user));
            productRepository = new ProductRepository();
            orderRepository = new OrderRepository();
            pickupPointRepository = new PickupPointRepository();
            cartItems = new List<CartItem>();
            pickupPoints = new List<PickupPoint>();

            InitializeComponent();
            
        }

        // Метод, который может вызывать внешний код (ProductItemControl) для добавления товара
        public void AddProductToCart(Product product, int quantity)
        {
            if (product == null) return;
            if (quantity <= 0) return;

            // используем SKU как уникальный артикул
            var existingItem = cartItems.FirstOrDefault(item => item.Product.SKU == product.SKU);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cartItems.Add(new CartItem { Product = product, Quantity = quantity });
            }

            UpdateCartDisplay();
        }

        private void ButtonCheckout_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxPickupPoints.SelectedIndex < 0 || comboBoxPickupPoints.SelectedIndex >= pickupPoints.Count)
            {
                MessageBox.Show("Выберите пункт выдачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedPickup = pickupPoints[comboBoxPickupPoints.SelectedIndex];

            var order = new Order
            {
                OrderDate = DateTime.Now,
                DeliveryDate = DateTime.Now.AddDays(7),
                PickupPointId = selectedPickup.Id,
                ClientName = currentUser.FullName,
                Code = GenerateOrderCode(),
                Status = "Новый"
            };

            foreach (var cartItem in cartItems)
            {
                order.Items.Add(new OrderItem
                {
                    ProductSKU = cartItem.Product.SKU,
                    Quantity = cartItem.Quantity
                });
            }

            try
            {
                orderRepository.CreateOrder(order);
                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cartItems.Clear();
                UpdateCartDisplay();
                LoadOrders(); // обновить список заказов на форме
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateOrderCode()
        {
            var random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        // Загружает и отображает продукты на FlowLayoutPanel
        private void LoadProducts()
        {
            if (flowLayoutProducts == null)
                return; // контрол отсутствует, не падаем

            flowLayoutProducts.Controls.Clear();

            var products = productRepository.GetAllProducts() ?? new List<Product>();

            foreach (var product in products)
            {
                var productControl = new ProductItemControl(product, currentUser);
                flowLayoutProducts.Controls.Add(productControl);
            }
        }



        // Загружает заказы текущего пользователя (фильтрация по user_fullname)
        private void LoadOrders()
        {
            // OrderRepository у нас имеет GetAllOrders(), отфильтруем по текущему пользователю
            var allOrders = orderRepository.GetAllOrders() ?? new List<Order>();

            var myOrders = allOrders
                .Where(o => string.Equals(o.ClientName, currentUser.FullName, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            dataGridViewOrders.DataSource = myOrders.Select(order => new
            {
                Номер = order.Id,
                Дата = (order.OrderDate == DateTime.MinValue) ? "" : order.OrderDate.ToShortDateString(),
                Доставка = (order.DeliveryDate == DateTime.MinValue) ? "" : order.DeliveryDate.ToShortDateString(),
                Статус = order.Status,
                Код = order.Code,
                Сумма = order.Items != null ? order.Items.Sum(i => {
                    var p = productRepository.GetProductBySKU(i.ProductSKU);
                    decimal price = p != null ? p.Price : 0m;
                    return price * i.Quantity;
                }) : 0m
            }).ToList();
        }

        // Загружает пункты выдачи и сохраняет их в pickupPoints
        private void LoadPickupPoints()
        {
            comboBoxPickupPoints.Items.Clear();
            pickupPoints.Clear();

            var points = pickupPointRepository.GetAllPickupPoints() ?? new List<PickupPoint>();
            pickupPoints.AddRange(points);

            foreach (var point in pickupPoints)
            {
                comboBoxPickupPoints.Items.Add(point.Address);
            }

            if (comboBoxPickupPoints.Items.Count > 0)
                comboBoxPickupPoints.SelectedIndex = 0;
        }

        // Обновляет таблицу корзины и итоговую сумму
        private void UpdateCartDisplay()
        {
            dataGridViewCart.DataSource = cartItems.Select(item => new
            {
                Артикул = item.Product.SKU,
                Наименование = item.Product.Name,
                Цена = item.Product.Price,
                Количество = item.Quantity,
                Сумма = item.Product.Price * item.Quantity
            }).ToList();

            decimal total = cartItems.Sum(item => item.Product.Price * item.Quantity);
            labelTotal.Text = $"Итого: {total:C}";
        }

        // Метод настройки интерфейса (вызывается из конструктора)
        // Здесь инициируем загрузку данных
        private void SetupUserInterface()
        {
            // Привязки событий: (предполагается, что кнопка Checkout называется buttonCheckout)
            try
            {
                // если в дизайнере имя кнопки другое — проверьте и измените
                var btn = this.Controls.Find("buttonCheckout", true).FirstOrDefault() as Button;
                if (btn != null)
                    btn.Click += ButtonCheckout_Click;
            }
            catch { /* не критично */ }

            // Загрузить данные
            LoadPickupPoints();
            LoadProducts();
            LoadOrders();
        }
    }
}
