namespace proyecto_calcula
{
    partial class Mainform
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F);
            button1.Location = new Point(35, 97);
            button1.Name = "button1";
            button1.Size = new Size(316, 110);
            button1.TabIndex = 0;
            button1.Text = "Editor de texto";
            button1.UseVisualStyleBackColor = true;
            button1.MouseDown += button1_MouseDown;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 18F);
            button2.Location = new Point(35, 213);
            button2.Name = "button2";
            button2.Size = new Size(316, 110);
            button2.TabIndex = 1;
            button2.Text = "Paint";
            button2.UseVisualStyleBackColor = true;
            button2.MouseDown += button2_MouseDown;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F);
            button3.Location = new Point(35, 329);
            button3.Name = "button3";
            button3.Size = new Size(316, 110);
            button3.TabIndex = 2;
            button3.Text = "Calculadora";
            button3.UseVisualStyleBackColor = true;
            button3.MouseDown += button3_MouseDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(111, 27);
            label1.Name = "label1";
            label1.Size = new Size(155, 46);
            label1.TabIndex = 3;
            label1.Text = "MultiUso";
            label1.Click += label1_Click;
            // 
            // Mainform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 450);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Mainform";
            Text = "Proyecto programacion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
    }
}