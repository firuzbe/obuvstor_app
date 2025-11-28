using System;
using System.Windows.Forms;

namespace ObuviCompany
{
    public partial class LoginForm : Form
    {
        private UserRepository userRepository;

        public LoginForm()
        {
            InitializeComponent();
            userRepository = new UserRepository();
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            var login = textBoxLogin.Text.Trim();
            var password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                labelStatus.Text = "Введите логин и пароль";
                return;
            }

            var user = userRepository.Authenticate(login, password);

            if (user != null && user.Id > 0)
            {
                OpenProductsForm(user);
            }
            else
            {
                labelStatus.Text = "Неверный логин или пароль";
            }
        }

        private void ButtonGuest_Click(object sender, EventArgs e)
        {
            var guestUser = new User
            {
                Id = 0,
                UserName = "Гость",
                FullName = "Гость",
                Role = "Гость"
            };
            OpenProductsForm(guestUser);
        }

        private void OpenProductsForm(User user)
        {
            if (user.Role == "Администратор" || user.Role == "Менеджер")
            {
                var adminForm = new AdminForm(user);
                adminForm.Show();
            }
            else
            {
                var productsForm = new ProductsForm(user);
                productsForm.Show();
            }
            this.Hide();
        }
    }
}