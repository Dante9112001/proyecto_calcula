using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace proyecto_calcula
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load;
        }

        bool dibujando = false;
        Point ultimoPunto;
        Pen lapiz = new Pen(Color.Black, 2);
        Bitmap lienzo;
        Graphics g;

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void cubetapress(object sender, EventArgs e)
        {

        }

        private void cubeta_MouseDown(object sender, MouseEventArgs e)
        {
            if (color_cubeta.ShowDialog() == DialogResult.OK)
            {
                lapiz.Color = color_cubeta.Color;
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void contextMenuStrip1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PanelCanvas_Paint(object sender, PaintEventArgs e)
        {

        }






        private void Form2_Load(object? sender, EventArgs e)
        {
            lienzo = new Bitmap(PanelCanvas.Width, PanelCanvas.Height);
            g = Graphics.FromImage(lienzo);
            g.Clear(Color.White);
            PanelCanvas.BackgroundImage = lienzo;
        }

        private void panelCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            dibujando = true;
            ultimoPunto = e.Location;
        }
        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (dibujando)
            {

                g.DrawLine(lapiz, ultimoPunto, e.Location);
                ultimoPunto = e.Location;
                PanelCanvas.Invalidate();
            }
        }
        private void panelCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            dibujando = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {

        }

        private void LapizButton_MouseDown(object sender, MouseEventArgs e)
        {
            lapiz.Width = BarraTamañoLapiz.Value;
            lapiz.Color = color_cubeta.Color;
        }
        private void BorraButton_MouseDown(object sender, MouseEventArgs e)
        {
            lapiz.Color = Color.White;
        }

        private void BotonLapiz_Click(object sender, EventArgs e)
        {

        }

        private void BarraTamañoLapiz_ValueChanged(object sender, EventArgs e)
        {
            lapiz.Width = BarraTamañoLapiz.Value;  
        }
    }
}

