using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        private string coinName;
        public Form2(string coin)
        {
            InitializeComponent();
            coinName = coin;
            textBox1.Text = coin;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await LoadCoinData();
        }

        private async Task LoadCoinData()
        {
            try
            {
                HttpClient client = new HttpClient();
                string url = "https://api.coingecko.com/api/v3/coins/" + coinName.ToLower();

                var response = await client.GetStringAsync(url);
                var json = JObject.Parse(response);

                double price = (double)json["market_data"]["current_price"]["usd"];
                double marketCap = (double)json["market_data"]["market_cap"]["usd"];
                double change24 = (double)json["market_data"]["price_change_percentage_24h"];

                textBox2.Text = price.ToString("N2");
                textBox3.Text = marketCap.ToString("N0");
                textBox4.Text = change24.ToString("N2") + "%";

                await LoadChart();
            }
            catch
            {
                MessageBox.Show("Coin not found or API error.");
            }
        }

        private async Task LoadChart()
        {
            try
            {
                HttpClient client = new HttpClient();
                string url =
                    $"https://api.coingecko.com/api/v3/coins/{coinName.ToLower()}/market_chart?vs_currency=usd&days=7";

                var response = await client.GetStringAsync(url);
                var json = JObject.Parse(response);

                var prices = json["prices"];

                chart2.Series[0].Points.Clear();

                foreach (var point in prices)
                {
                    double priceValue = (double)point[1];
                    chart2.Series[0].Points.AddY(priceValue);
                }
            }
            catch
            {
                MessageBox.Show("Failed to load chart data.");
            }
        }
    }
}

