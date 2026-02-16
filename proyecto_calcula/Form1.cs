using Microsoft.VisualBasic.Devices;
using System;
using System.Data;
using System.Linq.Expressions;

namespace proyecto_calcula

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button20_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button_number8_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
        private void texto(object sender, EventArgs e)
        {

        }

        private void MouseDown(object sender, MouseEventArgs e)
        {
            // 1. Convertir sender a Button
            Button botonPresionado = sender as Button;

            // 2. Verificar que la conversión fue exitosa y obtener el texto
            if (botonPresionado != null)
            {
                string textoBoton = botonPresionado.Text;
                Texto.Text += textoBoton;
            }
        }
        private void button_delete_MouseDown(object sender, MouseEventArgs e)
        {
            if (Texto.Text != null)
            {
                Texto.Text = Texto.Text.Remove(Texto.Text.Length - 1);
            }
        }
        private void button_deleteall_MouseDown(object sender, MouseEventArgs e)
        {
            Texto.Text = "";
        }
        private void button_equal_MouseDown(object sender, MouseEventArgs e)
        {

            try
            {
                var result = new DataTable().Compute(Texto.Text, "");

                Texto.Text = result.ToString();

            }
            catch (System.Data.SyntaxErrorException)
            {
                MessageBox.Show("Escriba una operacion valida.", "ERROR");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void Texto_TextChanged(object sender, EventArgs e)
        {

        }
    }
}