using System.Windows.Forms;

namespace ObuviCompany
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxLogin;
        private TextBox textBoxPassword;
        private Button buttonLogin;
        private Button buttonGuest;
        private Label labelStatus;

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
            this.Size = new System.Drawing.Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = AppColors.PrimaryBackground;
            this.Font = AppFonts.NormalFont;
            this.Text = "ООО 'Обувь' - Авторизация";

            // Логин
            var labelLogin = new Label
            {
                Text = "Логин:",
                Location = new System.Drawing.Point(50, 50),
                Size = new System.Drawing.Size(100, 20),
                Font = AppFonts.NormalFont
            };

            textBoxLogin = new StyledTextBox
            {
                Location = new System.Drawing.Point(150, 50),
                Size = new System.Drawing.Size(200, 25)
            };

            // Пароль
            var labelPassword = new Label
            {
                Text = "Пароль:",
                Location = new System.Drawing.Point(50, 90),
                Size = new System.Drawing.Size(100, 20),
                Font = AppFonts.NormalFont
            };

            textBoxPassword = new StyledTextBox
            {
                Location = new System.Drawing.Point(150, 90),
                Size = new System.Drawing.Size(200, 25),
                UseSystemPasswordChar = true
            };

            // Кнопки
            buttonLogin = new StyledButton
            {
                Text = "Войти",
                Location = new System.Drawing.Point(150, 140)
            };
            buttonLogin.Click += ButtonLogin_Click;

            buttonGuest = new StyledButton
            {
                Text = "Войти как гость",
                Location = new System.Drawing.Point(150, 185)
            };
            buttonGuest.Click += ButtonGuest_Click;

            // Статус
            labelStatus = new Label
            {
                Text = "",
                Location = new System.Drawing.Point(50, 220),
                Size = new System.Drawing.Size(300, 20),
                ForeColor = System.Drawing.Color.Red,
                Font = AppFonts.SmallFont
            };

            // Добавление элементов
            this.Controls.AddRange(new Control[]
            {
                labelLogin, textBoxLogin,
                labelPassword, textBoxPassword,
                buttonLogin, buttonGuest,
                labelStatus
            });
        }
    }
}