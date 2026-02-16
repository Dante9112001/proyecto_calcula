using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto_calcula
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            new Form3().Show();
        }
        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
           new Form2().Show();
        }
        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            new Form1().Show();
        }

    }
}
