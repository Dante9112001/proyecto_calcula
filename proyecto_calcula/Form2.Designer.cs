namespace proyecto_calcula
{
    partial class Form2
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
            cubeta = new Button();
            color_cubeta = new ColorDialog();
            PanelCanvas = new Panel();
            BotonBorra = new Button();
            BotonLapiz = new Button();
            BarraTamañoLapiz = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)BarraTamañoLapiz).BeginInit();
            SuspendLayout();
            // 
            // cubeta
            // 
            cubeta.Location = new Point(132, 12);
            cubeta.Name = "cubeta";
            cubeta.Size = new Size(178, 44);
            cubeta.TabIndex = 0;
            cubeta.Text = "Cambiar color";
            cubeta.UseVisualStyleBackColor = true;
            cubeta.MouseDown += cubeta_MouseDown;
            // 
            // color_cubeta
            // 
            color_cubeta.AnyColor = true;
            // 
            // PanelCanvas
            // 
            PanelCanvas.Location = new Point(12, 63);
            PanelCanvas.Name = "PanelCanvas";
            PanelCanvas.Size = new Size(1011, 418);
            PanelCanvas.TabIndex = 3;
            PanelCanvas.Paint += PanelCanvas_Paint;
            PanelCanvas.MouseDown += panelCanvas_MouseDown;
            PanelCanvas.MouseMove += panelCanvas_MouseMove;
            PanelCanvas.MouseUp += panelCanvas_MouseUp;
            // 
            // BotonBorra
            // 
            BotonBorra.Font = new Font("Segoe UI", 15F);
            BotonBorra.Location = new Point(77, 12);
            BotonBorra.Name = "BotonBorra";
            BotonBorra.Size = new Size(49, 44);
            BotonBorra.TabIndex = 5;
            BotonBorra.Text = "\U0001fa8c";
            BotonBorra.UseVisualStyleBackColor = true;
            BotonBorra.MouseDown += BorraButton_MouseDown;
            // 
            // BotonLapiz
            // 
            BotonLapiz.Font = new Font("Segoe UI", 12F);
            BotonLapiz.Location = new Point(22, 12);
            BotonLapiz.Name = "BotonLapiz";
            BotonLapiz.Size = new Size(49, 44);
            BotonLapiz.TabIndex = 6;
            BotonLapiz.Text = "✎";
            BotonLapiz.UseVisualStyleBackColor = true;
            BotonLapiz.Click += BotonLapiz_Click;
            BotonLapiz.MouseDown += LapizButton_MouseDown;
            // 
            // BarraTamañoLapiz
            // 
            BarraTamañoLapiz.LargeChange = 1;
            BarraTamañoLapiz.Location = new Point(316, 12);
            BarraTamañoLapiz.Maximum = 20;
            BarraTamañoLapiz.Name = "BarraTamañoLapiz";
            BarraTamañoLapiz.Size = new Size(169, 56);
            BarraTamañoLapiz.TabIndex = 7;
            BarraTamañoLapiz.ValueChanged += BarraTamañoLapiz_ValueChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 482);
            Controls.Add(BarraTamañoLapiz);
            Controls.Add(BotonLapiz);
            Controls.Add(BotonBorra);
            Controls.Add(PanelCanvas);
            Controls.Add(cubeta);
            Name = "Form2";
            Text = "Leopardo de vimsi";
            ((System.ComponentModel.ISupportInitialize)BarraTamañoLapiz).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cubeta;
        private Panel PanelCanvas;
        public ColorDialog color_cubeta;
        private Button BotonBorra;
        private Button BotonLapiz;
        private TrackBar BarraTamañoLapiz;
    }
}