using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiProyectoForms
{
    public partial class Form4 : Form
    {
        // --- 3. MEJORA: HttpClient estático ---
        // Se crea una sola vez y se reutiliza
        private static readonly HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        private static readonly HttpClient client = new HttpClient(handler);
        // ------------------------------------

        public Form4()
        {
            InitializeComponent();
            // Asegura la suscripción al Load si el diseñador no lo hizo
            this.Load += Form4_Load;
        }

        private async void Form4_Load(object sender, EventArgs e)
        {
            // Llamada al método que carga los datos de la API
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
        } // <-- ¡EL ERROR ESTABA ACÁ! FALTABA ESTA LLAVE Y SOBRABA UN CATCH

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //...
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    // --- 2. CLASE AÑADIDA ---
    // Esta clase debe coincidir con el JSON que devuelve tu API
    public class WeatherForecast
    {
        public DateTime Date { get; set; }
        public int TemperatureC { get; set; }
        public int TemperatureF { get; set; }
        public string Summary { get; set; }
    }
}