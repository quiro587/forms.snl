using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms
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

                double numero1 = double.Parse(txtNumero1.Text);
                double numero2 = double.Parse(txtNumero2.Text);
                double resultado = 0;
                bool operacionValida = true;

                string operacion = cmbOperacion.SelectedItem.ToString();

                switch (operacion)
                {
                    case "Suma":
                        resultado = numero1 + numero2;
                        break;
                    case "Resta":
                        resultado = numero1 - numero2;
                        break;
                    case "Multiplicación":
                        resultado = numero1 * numero2;
                        break;
                    case "División":
                        if (numero2 != 0)
                            resultado = numero1 / numero2;
                        else
                        {
                            MessageBox.Show("No se puede dividir entre 0");
                            operacionValida = false;
                        }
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
