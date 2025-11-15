using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BibliotecaOperaciones;

namespace MiProyectoForms
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
           
            cmbOperacion.Items.Clear();
            cmbOperacion.Items.Add("Suma");
            cmbOperacion.Items.Add("Resta");
            cmbOperacion.Items.Add("Multiplicación");
            cmbOperacion.Items.Add("División");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
                             
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbOperacion.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione una operación válida");
                    return;
                }

                int numero1 = int.Parse(txtNumero1.Text);
                int numero2 = int.Parse(txtNumero2.Text);
                int resultado = 0;
                bool operacionValida = true;

                string operacion = cmbOperacion.SelectedItem.ToString();

                switch (operacion)
                {
                    case "Suma":
                        var suma = new Suma();
                        resultado = suma.Sumar(numero1, numero2);
                        break;

                    case "Resta":
                        var resta = new Resta();
                        resultado = resta.Restar(numero1, numero2);
                        break;

                    case "Multiplicación":
                        var mult = new Multiplicacion();
                        resultado = mult.Multiplicar(numero1, numero2);
                        break;

                    case "División":
                        var div = new Division();
                        resultado = div.Dividir(numero1, numero2);
                        break;

                    default:
                        MessageBox.Show("Seleccione una operación válida");
                        operacionValida = false;
                        break;
                }

                if (operacionValida)
                    lblResultado.Text = "Resultado: " + resultado.ToString();
                else
                    lblResultado.Text = "Resultado: ";
            }
            catch
            {
                MessageBox.Show("Por favor, ingrese números válidos");
                lblResultado.Text = "Resultado: ";
            }
        }


        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
