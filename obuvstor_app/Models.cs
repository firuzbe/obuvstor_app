using System;
using System.Collections.Generic;
using Npgsql;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace ObuviCompany
{
    // Модели данных
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int Quantity { get; set; }
        public int Discount { get; set; }
        public string ImagePath { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public string ClientName { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductSKU { get; set; }
        public int Quantity { get; set; }
    }

    public class PickupPoint
    {
        public int Id { get; set; }
        public string Address { get; set; }
    }

    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }

    // Стили
    public static class AppColors
    {
        public static Color PrimaryBackground = Color.White;
        public static Color SecondaryBackground = Color.FromArgb(127, 255, 0);
        public static Color AccentColor = Color.FromArgb(0, 250, 154);
        public static Color HighDiscountColor = Color.FromArgb(46, 139, 87);
        public static Color OutOfStockColor = Color.FromArgb(173, 216, 230);
        public static Color StrikeThroughColor = Color.Red;
        public static Color TextColor = Color.Black;
    }

    public static class AppFonts
    {
        public static Font HeaderFont = new Font("Times New Roman", 14, FontStyle.Bold);
        public static Font TitleFont = new Font("Times New Roman", 12, FontStyle.Bold);
        public static Font NormalFont = new Font("Times New Roman", 10, FontStyle.Regular);
        public static Font SmallFont = new Font("Times New Roman", 9, FontStyle.Regular);
        public static Font StrikeThroughFont = new Font("Times New Roman", 10, FontStyle.Strikeout);
    }

    // Контролы
    public class StyledButton : Button
    {
        public StyledButton()
        {
            this.BackColor = AppColors.AccentColor;
            this.ForeColor = Color.White;
            this.Font = AppFonts.NormalFont;
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(120, 35);
            this.Cursor = Cursors.Hand;
        }
    }

    public class StyledTextBox : TextBox
    {
        public StyledTextBox()
        {
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Font = AppFonts.NormalFont;
            this.Size = new Size(200, 25);
        }
    }

    // Контекст базы данных
    public class DatabaseContext
    {
        private string connectionString;

        public DatabaseContext()
        {
            connectionString = ConfigurationManager.ConnectionStrings["obuvstor_db"]?.ConnectionString
                ?? "Host=172.20.10.3;Database=obuvstor_db;Username=postgres;Password=;";
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }

    // Репозитории
    public class UserRepository
    {
        private DatabaseContext db = new DatabaseContext();

        public User Authenticate(string login, string password)
        {
            User user = null;
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT id, login, password, role, fullname FROM users WHERE login=@login AND password=@pass", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                UserName = reader["login"].ToString(),
                                Password = reader["password"].ToString(),
                                Role = reader["role"].ToString(),
                                FullName = reader["fullname"].ToString()
                            };
                        }
                    }
                }
            }
            return user;
        }

        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT id, login, role, fullname FROM users", conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                UserName = reader["login"].ToString(),
                                Role = reader["role"].ToString(),
                                FullName = reader["fullname"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void AddUser(User user)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("INSERT INTO users (login,password,role,fullname) VALUES (@login,@pass,@role,@fullname)", conn))
                {
                    cmd.Parameters.AddWithValue("@login", user.UserName);
                    cmd.Parameters.AddWithValue("@pass", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@fullname", user.FullName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(User user)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("UPDATE users SET login=@login,password=@pass,role=@role,fullname=@fullname WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@login", user.UserName);
                    cmd.Parameters.AddWithValue("@pass", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@fullname", user.FullName);
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteUser(int userId)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM users WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class ProductRepository
    {
        private DatabaseContext db = new DatabaseContext();

        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM products", conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Product
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                SKU = reader["sku"].ToString(),
                                Name = reader["name"].ToString(),
                                Category = reader["category"].ToString(),
                                Description = reader["description"].ToString(),
                                Manufacturer = reader["manufacturer"].ToString(),
                                Supplier = reader["supplier"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                Unit = reader["unit"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"]),
                                Discount = Convert.ToInt32(reader["discount"]),
                                ImagePath = reader["image_path"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public Product GetProductBySKU(string sku)
        {
            Product product = null;
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM products WHERE sku=@sku", conn))
                {
                    cmd.Parameters.AddWithValue("@sku", sku);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                SKU = reader["sku"].ToString(),
                                Name = reader["name"].ToString(),
                                Category = reader["category"].ToString(),
                                Description = reader["description"].ToString(),
                                Manufacturer = reader["manufacturer"].ToString(),
                                Supplier = reader["supplier"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                Unit = reader["unit"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"]),
                                Discount = Convert.ToInt32(reader["discount"]),
                                ImagePath = reader["image_path"].ToString()
                            };
                        }
                    }
                }
            }
            return product;
        }

        public void AddProduct(Product product)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(
                    "INSERT INTO products (sku,name,category,description,manufacturer,supplier,price,unit,quantity,discount,image_path) " +
                    "VALUES (@sku,@name,@category,@description,@manufacturer,@supplier,@price,@unit,@quantity,@discount,@image)", conn))
                {
                    cmd.Parameters.AddWithValue("@sku", product.SKU);
                    cmd.Parameters.AddWithValue("@name", product.Name);
                    cmd.Parameters.AddWithValue("@category", product.Category);
                    cmd.Parameters.AddWithValue("@description", product.Description);
                    cmd.Parameters.AddWithValue("@manufacturer", product.Manufacturer);
                    cmd.Parameters.AddWithValue("@supplier", product.Supplier);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@unit", product.Unit);
                    cmd.Parameters.AddWithValue("@quantity", product.Quantity);
                    cmd.Parameters.AddWithValue("@discount", product.Discount);
                    cmd.Parameters.AddWithValue("@image", product.ImagePath ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(Product product)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(
                    "UPDATE products SET sku=@sku,name=@name,category=@category,description=@description," +
                    "manufacturer=@manufacturer,supplier=@supplier,price=@price,unit=@unit,quantity=@quantity,discount=@discount,image_path=@image " +
                    "WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@sku", product.SKU);
                    cmd.Parameters.AddWithValue("@name", product.Name);
                    cmd.Parameters.AddWithValue("@category", product.Category);
                    cmd.Parameters.AddWithValue("@description", product.Description);
                    cmd.Parameters.AddWithValue("@manufacturer", product.Manufacturer);
                    cmd.Parameters.AddWithValue("@supplier", product.Supplier);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@unit", product.Unit);
                    cmd.Parameters.AddWithValue("@quantity", product.Quantity);
                    cmd.Parameters.AddWithValue("@discount", product.Discount);
                    cmd.Parameters.AddWithValue("@image", product.ImagePath ?? "");
                    cmd.Parameters.AddWithValue("@id", product.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int productId)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM products WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProductQuantity(string sku, int newQuantity)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("UPDATE products SET quantity=@qty WHERE sku=@sku", conn))
                {
                    cmd.Parameters.AddWithValue("@qty", newQuantity);
                    cmd.Parameters.AddWithValue("@sku", sku);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class OrderRepository
    {
        private DatabaseContext db = new DatabaseContext();

        public List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM orders", conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Order
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OrderDate = Convert.ToDateTime(reader["order_date"]),
                                DeliveryDate = Convert.ToDateTime(reader["delivery_date"]),
                                PickupPointId = Convert.ToInt32(reader["pickup_point_id"]),
                                ClientName = reader["user_fullname"].ToString(),
                                Code = reader["pickup_code"].ToString(),
                                Status = reader["status"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void CreateOrder(Order order)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int orderId;
                        using (NpgsqlCommand cmd = new NpgsqlCommand(
                            "INSERT INTO orders (order_date,delivery_date,pickup_point_id,user_fullname,pickup_code,status,total) " +
                            "VALUES (@od,@dd,@pp,@client,@code,@status,@total) RETURNING id", conn))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.AddWithValue("@od", order.OrderDate);
                            cmd.Parameters.AddWithValue("@dd", order.DeliveryDate);
                            cmd.Parameters.AddWithValue("@pp", order.PickupPointId);
                            cmd.Parameters.AddWithValue("@client", order.ClientName);
                            cmd.Parameters.AddWithValue("@code", order.Code);
                            cmd.Parameters.AddWithValue("@status", order.Status);
                            cmd.Parameters.AddWithValue("@total", 0);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var item in order.Items)
                        {
                            using (NpgsqlCommand cmd = new NpgsqlCommand(
                                "INSERT INTO order_items (order_id, product_sku, quantity) VALUES (@oid,@sku,@qty)", conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.AddWithValue("@oid", orderId);
                                cmd.Parameters.AddWithValue("@sku", item.ProductSKU);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.ExecuteNonQuery();
                            }

                            using (NpgsqlCommand cmd = new NpgsqlCommand(
                                "UPDATE products SET quantity = quantity - @qty WHERE sku=@sku", conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@sku", item.ProductSKU);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateOrderStatus(int orderId, string status)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("UPDATE orders SET status=@status WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class PickupPointRepository
    {
        private DatabaseContext db = new DatabaseContext();

        public List<PickupPoint> GetAllPickupPoints()
        {
            var list = new List<PickupPoint>();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM pickup_points", conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PickupPoint
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Address = reader["address"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public PickupPoint GetPickupPointById(int id)
        {
            PickupPoint point = null;
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM pickup_points WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            point = new PickupPoint
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Address = reader["address"].ToString()
                            };
                        }
                    }
                }
            }
            return point;
        }
    }
}
