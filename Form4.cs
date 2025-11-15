using System;
using System.Collections.Generic;
using System.Threading.Tasks;

csharp forms\Form4.cs
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiProyectoForms
{
    public partial class Form4 : Form
    {
        private static readonly HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        private static readonly HttpClient client = new HttpClient(handler);

        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
        }

        private async void Form4_Load(object sender, EventArgs e)
        {
            await CargarDatosClimaAsync();
        }

        private async Task CargarDatosClimaAsync()
        {
            string apiUrl = "https://localhost:7169/WeatherForecast";

            try
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    var pronosticos = JsonConvert.DeserializeObject<List<WeatherForecast>>(jsonString);

                    // Esto ahora va a funcionar:
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = pronosticos;
                }
                else
                {
                    MessageBox.Show("Error al conectar con la API: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la API. \nError: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //...
        }
    }

    public class WeatherForecast
    {
        public DateTime Date { get; set; }
        public int TemperatureC { get; set; }
        public int TemperatureF { get; set; }
        public string Summary { get; set; }
    }
}