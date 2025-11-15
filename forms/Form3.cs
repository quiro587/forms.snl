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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.dtpFechaNacimiento.ValueChanged += new System.EventHandler(this.dtpFechaNacimiento_ValueChanged);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            CalcularEdad();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Datos guardados correctamente");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox && c.Name != "txtEdad")
                    ((TextBox)c).Clear();
                else if (c is ComboBox)
                    ((ComboBox)c).SelectedIndex = -1;
            }

            lblEdad.Text = "";
        }

        private void dtpFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {
            CalcularEdad();
        }

        private void CalcularEdad()
        {
            DateTime fechaNacimiento = dtpFechaNacimiento.Value;
            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento > hoy.AddYears(-edad)) edad--;
            lblEdad.Text = edad.ToString();
        }
    }
}
