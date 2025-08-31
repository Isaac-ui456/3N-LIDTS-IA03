using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3N_LIDTS_IA03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Cargar opciones del ComboBox
            cmbUnidad.Items.Add("Celsius");
            cmbUnidad.Items.Add("Fahrenheit");
            cmbUnidad.Items.Add("Kelvin");
            cmbUnidad.SelectedIndex = 0; // Selecciona Celsius por defecto

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtValor.Text))
            {
                MessageBox.Show("Ingrese un valor numérico.");
                return;
            }

            if (!double.TryParse(txtValor.Text, out double valor))
            {
                MessageBox.Show("Valor inválido. Ingrese un número válido.");
                return;
            }

            double celsius = 0;

            // Convertir a Celsius según la unidad seleccionada
            switch (cmbUnidad.SelectedItem.ToString())
            {
                case "Celsius":
                    celsius = valor;
                    break;
                case "Fahrenheit":
                    celsius = FahrenheitToCelsius(valor);
                    break;
                case "Kelvin":
                    celsius = KelvinToCelsius(valor);
                    break;
            }

            // Mostrar resultados
            txtCelsius.Text = celsius.ToString("F2");
            txtFahrenheit.Text = CelsiusToFahrenheit(celsius).ToString("F2");
            txtKelvin.Text = CelsiusToKelvin(celsius).ToString("F2");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtValor.Clear();
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
            cmbUnidad.SelectedIndex = 0;
        }

        // Métodos de conversión
        private double CelsiusToFahrenheit(double c) => (c * 9 / 5) + 32;
        private double CelsiusToKelvin(double c) => c + 273.15;
        private double FahrenheitToCelsius(double f) => (f - 32) * 5 / 9;
        private double KelvinToCelsius(double k) => k - 273.15;
    }
}
