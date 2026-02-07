using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AdrianCruz_03c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (rbCelcius.Checked)
            {
                txtCelcius.Enabled = true;
                txtFarenheith.Enabled = false;
                txtKelvin.Enabled = false;
                float celcius = float.Parse(txtCelcius.Text);
                float farenheith = (celcius * 9.0f / 5.0f) + 32;
                txtFarenheith.Text = farenheith.ToString();
                float kelvin = celcius + 273;
                txtKelvin.Text = kelvin.ToString();

                //  MessageBox.Show("Celcius","Temperatura Seleccionada",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else if (rbFarenheith.Checked)
            {
                txtCelcius.Enabled = false;
                txtFarenheith.Enabled = true;
                txtKelvin.Enabled = false;
                float farenheith = float.Parse(txtFarenheith.Text);
                float celcius = (farenheith - 32) * 5.0f / 9.0f;
                txtCelcius.Text = celcius.ToString();
                float kelvin = celcius + 273;
                txtKelvin.Text = kelvin.ToString();
                //  MessageBox.Show("Farenheith", "Temperatura Seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (rbKelvin.Checked)
            {
                txtCelcius.Enabled = false;
                txtFarenheith.Enabled = false;
                txtKelvin.Enabled = true;
                float kelvin = float.Parse(txtKelvin.Text);
                float celcius = kelvin - 273;
                txtCelcius.Text = celcius.ToString();
                float farenheith = (celcius * 9.0f / 5.0f) + 32;
                txtFarenheith.Text = farenheith.ToString();
                //  MessageBox.Show("Kelvin", "Temperatura Seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtCelcius.Text = null;
            txtFarenheith.Clear();
            txtKelvin.Clear();
            txtCelcius.Enabled = true;
            txtFarenheith.Enabled = true;
            txtKelvin.Enabled = true;

        }
    }
}
