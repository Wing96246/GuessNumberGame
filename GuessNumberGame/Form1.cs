using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;

namespace GuessNumberGame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //連線signalr
        HubConnection connection;
        private async void Form1_Load(object sender, EventArgs e)
        {
                        connection = new HubConnectionBuilder().WithUrl("http://localhost:5000/gamehub") // Server URL
        .Build();

            // 等待另一位玩家
            connection.On("WaitPlayer", () =>
            {
                lblStatus.Text = "等待另一位玩家...";
            });

            // 遊戲開始
            connection.On("StartGame", () =>
            {
                lblStatus.Text = "遊戲開始！請猜數字！";
            });

            // 接收猜測結果
            connection.On<string, string>("ReceiveResult", (guess, result) =>
            {
                listBox1.Items.Add($"{guess} → {result}");
            });

            // 遊戲結束
            connection.On<string>("GameOver", (winner) =>
            {
                lblStatus.Text = "遊戲結束！";
                MessageBox.Show(winner == connection.ConnectionId ? "你贏了！" : "你輸了！");
            });

            await connection.StartAsync();

        }
        //加入遊戲
        private async Task btnjoin_Click(object sender, EventArgs e)
        {
           
            await connection.InvokeAsync("JoinGame");
        }

        //猜數字
        private async Task btnguess_Click(object sender, EventArgs e)
        {
            string guess = txtinput.Text;
            if (guess.Length != 3)
            {
                MessageBox.Show("請輸入3位數");
                return;            
            }
            await connection.InvokeAsync("guess", guess);
            txtinput.Clear();
        }
    }
}
