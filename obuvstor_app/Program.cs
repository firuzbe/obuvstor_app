using Npgsql;
using System;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace ObuviCompany
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Сначала проверяем доступность порта
            if (!CheckPortAvailability("172.20.10.3", 5432))
            {
                MessageBox.Show("Порт 5432 на сервере 172.20.10.3 недоступен!\n\n" +
                               "Возможные причины:\n" +
                               "1. Фаервол на Kali Linux блокирует порт\n" +
                               "2. Виртуальная машина не пробрасывает порт\n" +
                               "3. Сетевая конфигурация VM\n\n" +
                               "Проверьте:\n" +
                               "- sudo ufw status\n" +
                               "- sudo iptables -L\n" +
                               "- Настройки сети виртуальной машины",
                               "Порт недоступен",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return;
            }

            // Затем проверяем подключение к БД
            if (!CheckDatabaseConnection())
            {
                return;
            }

            Application.Run(new LoginForm());
        }

        static bool CheckPortAvailability(string host, int port)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var result = client.BeginConnect(host, port, null, null);
                    var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));
                    client.EndConnect(result);
                    return success;
                }
            }
            catch
            {
                return false;
            }
        }

        static bool CheckDatabaseConnection()
        {
            try
            {
                // Покажите какая строка подключения используется
                var dbContext = new DatabaseContext();
                var connectionString = dbContext.GetConnection().ConnectionString;

                using (var connection = dbContext.GetConnection())
                {
                    connection.Open();
                    MessageBox.Show("✅ Успешное подключение к PostgreSQL!\n\n" +
                                   $"Сервер: 172.20.10.2:5432",
                                   "Успех",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка PostgreSQL: {ex.Message}\n\n" +
                               "Проверьте:\n" +
                               "- Правильность логина/пароля\n" +
                               "- Существует ли база данных\n" +
                               "- Настройки аутентификации в pg_hba.conf",
                               "Ошибка БД",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Общая ошибка: {ex.Message}",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return false;
            }
        }
    }
}