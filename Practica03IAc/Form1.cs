using System;
using System.Windows.Forms;

namespace Practica03IAc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void lbFahrenheit_Click(object sender, EventArgs e) { }
        private void tbCelsius_TextChanged(object sender, EventArgs e) { }
        private void tbFahrenheit_TextChanged(object sender, EventArgs e) { }
        private void tbKelvin_TextChanged(object sender, EventArgs e) { }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    // Conversión desde Celsius
                    float celsius = float.Parse(tbCelsius.Text);
                    tbFahrenheit.Text = ((celsius * 9 / 5) + 32).ToString("F2");
                    tbKelvin.Text = (celsius + 273.15f).ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    // Conversión desde Fahrenheit
                    float fahrenheit = float.Parse(tbFahrenheit.Text);
                    float celsius = (fahrenheit - 32) * 5 / 9;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = (celsius + 273.15f).ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    // Conversión desde Kelvin
                    float kelvin = float.Parse(tbKelvin.Text);
                    float celsius = kelvin - 273.15f;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = ((celsius * 9 / 5) + 32).ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor en Celsius, Fahrenheit o Kelvin.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor ingrese un número válido.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }
    }
}
