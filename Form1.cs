using System.Net;
using System.Net.Sockets;
using System.Text;

namespace udpSocket_hw_client
{
    public partial class Form1 : Form
    {
        private UdpClient client;
        private IPEndPoint serverEP;
        private bool connected = false;
        private int port = 5000; // порт сервера

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (connected)
            {
                MessageBox.Show("Ви вже підключені!");
                return;
            }

            try
            {
                string serverIP = txtServerIP.Text;
                serverEP = new IPEndPoint(IPAddress.Parse(serverIP), port);
                client = new UdpClient();
                client.EnableBroadcast = true; // щоб отримувати широкомовні повідомлення

                connected = true;
                txtLog.AppendText("Підключено до сервера!\r\n");

                // Запускаємо прослуховування відповідей сервера
                _ = Task.Run(ReceiveMessages);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private async Task ReceiveMessages()
        {
            while (connected)
            {
                try
                {
                    var result = await client.ReceiveAsync();
                    string msg = Encoding.UTF8.GetString(result.Buffer);

                    Invoke(new Action(() =>
                    {
                        txtLog.AppendText($"Сервер: {msg}\r\n");
                    }));

                    if (msg.Contains("ВИГРАВ!"))
                    {
                        connected = false;
                        MessageBox.Show(msg, "Гра завершена");
                    }
                }
                catch { break; }
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (!connected)
            {
                MessageBox.Show("Спочатку підключіться до сервера");
                return;
            }

            string guess = txtGuess.Text.Trim();
            if (string.IsNullOrWhiteSpace(guess))
            {
                MessageBox.Show("Введіть число!");
                return;
            }

            byte[] data = Encoding.UTF8.GetBytes(guess);
            await client.SendAsync(data, data.Length, serverEP);

            txtLog.AppendText($"Ви: {guess}\r\n");
            txtGuess.Clear();
        }
    }
}
