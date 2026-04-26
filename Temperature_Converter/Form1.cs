using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperature_Converter
{
    public partial class frmTemp_con : Form
    {
        public frmTemp_con()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                double temperature = double.Parse(txtTemperature.Text);
                double result;

                if (rbtnCelsius.Checked)
                {
                    result = (temperature - 32) * 5 / 9;
                    txtResult.Text = $"{result:0.00} °C";
                }
                else if (rbtnFahrenheit.Checked)
                {
                    result = (temperature * 9 / 5) + 32;
                    txtResult.Text = $"{result:0.00} °F";
                }
            }
            catch (FormatException)
            {
                txtResult.Text = "Please enter a valid number.";
            }
        }
    }
}
