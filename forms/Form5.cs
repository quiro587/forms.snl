using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiProyectoForms
{
    // 1. Nombre cambiado a Form5
    public partial class Form5 : Form
    {
        private static readonly HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        private static readonly HttpClient client = new HttpClient(handler);

        // 2. Constructor cambiado a Form5
        public Form5()
        {
            InitializeComponent();

            // Conectamos el evento Load
            this.Load += new System.EventHandler(this.Form5_Load);
        }

        // 3. Método Load cambiado a Form5_Load
        private async void Form5_Load(object sender, EventArgs e)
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

                    // Esto funcionará porque el diseñador de Form5 está limpio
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
    }

    // --- Esta es la clase que define la estructura de tus datos ---
    // (Asegúrate de que esta clase no esté definida en otro lugar)
    
}