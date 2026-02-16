namespace proyecto_calcula
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Fontsz = new NumericUpDown();
            button2 = new Button();
            negrita = new Button();
            Maintxtbox = new RichTextBox();
            label1 = new Label();
            Undobtn = new Button();
            Redobtn = new Button();
            button1 = new Button();
            MenuContextualMA = new ContextMenuStrip(components);
            saveFileToolStripMenuItem = new ToolStripMenuItem();
            openFileToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)Fontsz).BeginInit();
            MenuContextualMA.SuspendLayout();
            SuspendLayout();
            // 
            // Fontsz
            // 
            Fontsz.Location = new Point(460, 19);
            Fontsz.Name = "Fontsz";
            Fontsz.Size = new Size(52, 27);
            Fontsz.TabIndex = 5;
            Fontsz.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // button2
            // 
            button2.Font = new Font("Bookman Old Style", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(242, 13);
            button2.Name = "button2";
            button2.RightToLeft = RightToLeft.No;
            button2.Size = new Size(41, 39);
            button2.TabIndex = 6;
            button2.Text = "I";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            button2.MouseDown += button2_MouseDown;
            // 
            // negrita
            // 
            negrita.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            negrita.Location = new Point(195, 12);
            negrita.Name = "negrita";
            negrita.Size = new Size(41, 39);
            negrita.TabIndex = 7;
            negrita.Text = "B";
            negrita.UseVisualStyleBackColor = true;
            negrita.Click += negrita_Click;
            negrita.MouseDown += negrita_mouseDown;
            // 
            // Maintxtbox
            // 
            Maintxtbox.Location = new Point(27, 74);
            Maintxtbox.Name = "Maintxtbox";
            Maintxtbox.Size = new Size(732, 653);
            Maintxtbox.TabIndex = 8;
            Maintxtbox.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Window;
            label1.Enabled = false;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(300, 20);
            label1.Name = "label1";
            label1.Size = new Size(163, 25);
            label1.TabIndex = 9;
            label1.Text = "Tamaño de fuente";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // Undobtn
            // 
            Undobtn.Font = new Font("Bookman Old Style", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Undobtn.Location = new Point(101, 12);
            Undobtn.Name = "Undobtn";
            Undobtn.RightToLeft = RightToLeft.No;
            Undobtn.Size = new Size(41, 39);
            Undobtn.TabIndex = 10;
            Undobtn.Text = "←";
            Undobtn.UseVisualStyleBackColor = true;
            Undobtn.Click += button1_Click_1;
            Undobtn.MouseDown += Undobtn_MouseDown;
            // 
            // Redobtn
            // 
            Redobtn.Font = new Font("Bookman Old Style", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Redobtn.Location = new Point(148, 14);
            Redobtn.Name = "Redobtn";
            Redobtn.RightToLeft = RightToLeft.No;
            Redobtn.Size = new Size(41, 39);
            Redobtn.TabIndex = 11;
            Redobtn.Text = "→";
            Redobtn.UseVisualStyleBackColor = true;
            Redobtn.MouseDown += Redobtn_MouseDown;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(10, 10);
            button1.Name = "button1";
            button1.Size = new Size(85, 36);
            button1.TabIndex = 12;
            button1.Text = "Files";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_2;
            button1.MouseDown += button1_MouseDown;
            // 
            // MenuContextualMA
            // 
            MenuContextualMA.ImageScalingSize = new Size(20, 20);
            MenuContextualMA.Items.AddRange(new ToolStripItem[] { saveFileToolStripMenuItem, openFileToolStripMenuItem });
            MenuContextualMA.Name = "MenuContextualMA";
            MenuContextualMA.Size = new Size(140, 52);
            MenuContextualMA.Opening += MenuContextualMA_Opening;
            // 
            // saveFileToolStripMenuItem
            // 
            saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            saveFileToolStripMenuItem.Size = new Size(139, 24);
            saveFileToolStripMenuItem.Text = "Save file";
            saveFileToolStripMenuItem.MouseDown += saveFileToolStripMenuItem_MouseDown;
            // 
            // openFileToolStripMenuItem
            // 
            openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            openFileToolStripMenuItem.Size = new Size(139, 24);
            openFileToolStripMenuItem.Text = "Open file";
            openFileToolStripMenuItem.MouseDown += openFileToolStripMenuItem_MouseDown;
            // 
            // saveFileDialog
            // 
            saveFileDialog.Filter = "Archivos RTF (*.rtf)|*.rtf|Todos los archivos (*.*)|*.*\";";
            saveFileDialog.FileOk += saveFileDialog_FileOk;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            openFileDialog.Filter = "Archivos RTF (*.rtf)|*.rtf|Todos los archivos (*.*)|*.*\";";
            openFileDialog.FileOk += openFileDialog_FileOk;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 772);
            Controls.Add(button1);
            Controls.Add(Fontsz);
            Controls.Add(Redobtn);
            Controls.Add(Undobtn);
            Controls.Add(label1);
            Controls.Add(Maintxtbox);
            Controls.Add(negrita);
            Controls.Add(button2);
            Name = "Form3";
            Text = "Word de Temu";
            ((System.ComponentModel.ISupportInitialize)Fontsz).EndInit();
            MenuContextualMA.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ContextMenuStrip contextMenuStrip1;
        private NumericUpDown Fontsz;
        private Button button2;
        private Button negrita;
        private RichTextBox Maintxtbox;
        private Label label1;
        private Button Undobtn;
        private Button Redobtn;
        private Button button1;
        private ContextMenuStrip MenuContextualMA;
        private ToolStripMenuItem saveFileToolStripMenuItem;
        private ToolStripMenuItem openFileToolStripMenuItem;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
    }
}