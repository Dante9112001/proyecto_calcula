using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto_calcula
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

        }

        public void negrita_mouseDown(object sender, MouseEventArgs e)
        {
            Maintxtbox.SelectionFont = new Font(Maintxtbox.SelectionFont, Maintxtbox.SelectionFont.Style ^ FontStyle.Bold);
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            Maintxtbox.SelectionFont = new Font(Maintxtbox.SelectionFont, Maintxtbox.SelectionFont.Style ^ FontStyle.Italic);
        }

        private void negrita_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Maintxtbox.SelectionFont = new Font(Maintxtbox.SelectionFont.FontFamily, (float)Fontsz.Value, Maintxtbox.SelectionFont.Style);
        }

        private void Undobtn_MouseDown(object sender, MouseEventArgs e)
        {
            Maintxtbox.Undo();
        }

        private void Redobtn_MouseDown(object sender, MouseEventArgs e)
        {
            Maintxtbox.Redo();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void MenuContextualMA_Opening(object sender, CancelEventArgs e)
        {

        }

        private void saveFileToolStripMenuItem_MouseDown(object sender, MouseEventArgs e)
        {
            saveFileDialog.ShowDialog();
        }

        private void openFileToolStripMenuItem_MouseDown(object sender, MouseEventArgs e)
        {
            openFileDialog.ShowDialog();
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            MenuContextualMA.Show(button1, e.Location);
        }

        private void saveFileDialog_FileOk(object sender, CancelEventArgs e)
        {

            Maintxtbox.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
        }

        private void openFileDialog_FileOk(object sender, CancelEventArgs e)
        {
            Maintxtbox.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);  
        }

    }
}
