namespace proyecto_calcula
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_plus = new Button();
            button_equal = new Button();
            button3 = new Button();
            button_divide = new Button();
            button_multiply = new Button();
            button_minus = new Button();
            button_number8 = new Button();
            button_number5 = new Button();
            button_number2 = new Button();
            button_number7 = new Button();
            button_number4 = new Button();
            button_number1 = new Button();
            button_number9 = new Button();
            button_number6 = new Button();
            button_number3 = new Button();
            button_number0 = new Button();
            Texto = new TextBox();
            button_open_parenthesis = new Button();
            button_point = new Button();
            button_close_parenthesis = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // button_plus
            // 
            button_plus.BackColor = SystemColors.ButtonFace;
            button_plus.Cursor = Cursors.Hand;
            button_plus.Font = new Font("Segoe UI", 15F);
            button_plus.Location = new Point(297, 189);
            button_plus.Name = "button_plus";
            button_plus.Size = new Size(80, 67);
            button_plus.TabIndex = 0;
            button_plus.Text = "+";
            button_plus.UseVisualStyleBackColor = false;
            button_plus.Click += button1_Click;
            button_plus.MouseDown += MouseDown;
            // 
            // button_equal
            // 
            button_equal.AccessibleDescription = "=";
            button_equal.BackColor = SystemColors.ButtonFace;
            button_equal.Cursor = Cursors.Hand;
            button_equal.Font = new Font("Segoe UI", 15F);
            button_equal.Location = new Point(211, 410);
            button_equal.Name = "button_equal";
            button_equal.Size = new Size(80, 67);
            button_equal.TabIndex = 1;
            button_equal.Text = "=";
            button_equal.UseVisualStyleBackColor = false;
            button_equal.Click += button2_Click;
            button_equal.MouseDown += button_equal_MouseDown;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ButtonFace;
            button3.Cursor = Cursors.Hand;
            button3.Font = new Font("Segoe UI", 15F);
            button3.Location = new Point(297, 113);
            button3.Name = "button3";
            button3.Size = new Size(80, 67);
            button3.TabIndex = 2;
            button3.Text = "C";
            button3.UseVisualStyleBackColor = false;
            button3.MouseDown += button_deleteall_MouseDown;
            // 
            // button_divide
            // 
            button_divide.BackColor = SystemColors.ButtonFace;
            button_divide.Cursor = Cursors.Hand;
            button_divide.Font = new Font("Segoe UI", 15F);
            button_divide.Location = new Point(297, 410);
            button_divide.Name = "button_divide";
            button_divide.Size = new Size(80, 67);
            button_divide.TabIndex = 3;
            button_divide.Text = "/";
            button_divide.UseVisualStyleBackColor = false;
            button_divide.Click += button4_Click;
            button_divide.MouseDown += MouseDown;
            // 
            // button_multiply
            // 
            button_multiply.BackColor = SystemColors.ButtonFace;
            button_multiply.Cursor = Cursors.Hand;
            button_multiply.Font = new Font("Segoe UI", 15F);
            button_multiply.Location = new Point(297, 334);
            button_multiply.Name = "button_multiply";
            button_multiply.Size = new Size(80, 67);
            button_multiply.TabIndex = 4;
            button_multiply.Text = "*";
            button_multiply.UseVisualStyleBackColor = false;
            button_multiply.MouseDown += MouseDown;
            // 
            // button_minus
            // 
            button_minus.BackColor = SystemColors.ButtonFace;
            button_minus.BackgroundImageLayout = ImageLayout.None;
            button_minus.Cursor = Cursors.Hand;
            button_minus.FlatAppearance.BorderColor = Color.Red;
            button_minus.FlatAppearance.BorderSize = 10;
            button_minus.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button_minus.FlatAppearance.MouseOverBackColor = Color.Red;
            button_minus.Font = new Font("Segoe UI", 20F);
            button_minus.Location = new Point(297, 263);
            button_minus.Name = "button_minus";
            button_minus.Size = new Size(80, 67);
            button_minus.TabIndex = 5;
            button_minus.Text = "-";
            button_minus.UseVisualStyleBackColor = false;
            button_minus.Click += button6_Click;
            button_minus.MouseDown += MouseDown;
            // 
            // button_number8
            // 
            button_number8.BackColor = SystemColors.ButtonFace;
            button_number8.Cursor = Cursors.Hand;
            button_number8.Font = new Font("Segoe UI", 15F);
            button_number8.Location = new Point(125, 190);
            button_number8.Name = "button_number8";
            button_number8.Size = new Size(80, 67);
            button_number8.TabIndex = 8;
            button_number8.Text = "8";
            button_number8.UseVisualStyleBackColor = false;
            button_number8.Click += button_number8_Click;
            button_number8.MouseDown += MouseDown;
            // 
            // button_number5
            // 
            button_number5.BackColor = SystemColors.ButtonFace;
            button_number5.Cursor = Cursors.Hand;
            button_number5.Font = new Font("Segoe UI", 15F);
            button_number5.Location = new Point(125, 259);
            button_number5.Name = "button_number5";
            button_number5.Size = new Size(80, 67);
            button_number5.TabIndex = 7;
            button_number5.Text = "5";
            button_number5.UseVisualStyleBackColor = false;
            button_number5.MouseDown += MouseDown;
            // 
            // button_number2
            // 
            button_number2.BackColor = SystemColors.ButtonFace;
            button_number2.Cursor = Cursors.Hand;
            button_number2.Font = new Font("Segoe UI", 15F);
            button_number2.Location = new Point(125, 335);
            button_number2.Name = "button_number2";
            button_number2.Size = new Size(80, 67);
            button_number2.TabIndex = 6;
            button_number2.Text = "2";
            button_number2.UseVisualStyleBackColor = false;
            button_number2.Click += button10_Click;
            button_number2.MouseDown += MouseDown;
            // 
            // button_number7
            // 
            button_number7.BackColor = SystemColors.ButtonFace;
            button_number7.Cursor = Cursors.Hand;
            button_number7.Font = new Font("Segoe UI", 15F);
            button_number7.Location = new Point(34, 188);
            button_number7.Name = "button_number7";
            button_number7.Size = new Size(80, 67);
            button_number7.TabIndex = 12;
            button_number7.Text = "7";
            button_number7.UseVisualStyleBackColor = false;
            button_number7.MouseDown += MouseDown;
            // 
            // button_number4
            // 
            button_number4.BackColor = SystemColors.ButtonFace;
            button_number4.Cursor = Cursors.Hand;
            button_number4.Font = new Font("Segoe UI", 15F);
            button_number4.Location = new Point(34, 259);
            button_number4.Name = "button_number4";
            button_number4.Size = new Size(80, 67);
            button_number4.TabIndex = 11;
            button_number4.Text = "4";
            button_number4.UseVisualStyleBackColor = false;
            button_number4.MouseDown += MouseDown;
            // 
            // button_number1
            // 
            button_number1.BackColor = SystemColors.ButtonFace;
            button_number1.Cursor = Cursors.Hand;
            button_number1.Font = new Font("Segoe UI", 15F);
            button_number1.Location = new Point(34, 335);
            button_number1.Name = "button_number1";
            button_number1.Size = new Size(80, 67);
            button_number1.TabIndex = 10;
            button_number1.Text = "1";
            button_number1.UseVisualStyleBackColor = false;
            button_number1.Click += button14_Click;
            button_number1.MouseDown += MouseDown;
            // 
            // button_number9
            // 
            button_number9.BackColor = SystemColors.ButtonFace;
            button_number9.BackgroundImageLayout = ImageLayout.None;
            button_number9.Cursor = Cursors.Hand;
            button_number9.FlatAppearance.BorderColor = Color.Red;
            button_number9.FlatAppearance.BorderSize = 10;
            button_number9.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button_number9.FlatAppearance.MouseOverBackColor = Color.Red;
            button_number9.Font = new Font("Segoe UI", 15F);
            button_number9.Location = new Point(211, 188);
            button_number9.Name = "button_number9";
            button_number9.Size = new Size(80, 67);
            button_number9.TabIndex = 17;
            button_number9.Text = "9";
            button_number9.UseVisualStyleBackColor = false;
            button_number9.MouseDown += MouseDown;
            // 
            // button_number6
            // 
            button_number6.BackColor = SystemColors.ButtonFace;
            button_number6.Cursor = Cursors.Hand;
            button_number6.Font = new Font("Segoe UI", 15F);
            button_number6.Location = new Point(211, 259);
            button_number6.Name = "button_number6";
            button_number6.Size = new Size(80, 67);
            button_number6.TabIndex = 16;
            button_number6.Text = "6";
            button_number6.UseVisualStyleBackColor = false;
            button_number6.MouseDown += MouseDown;
            // 
            // button_number3
            // 
            button_number3.BackColor = SystemColors.ButtonFace;
            button_number3.Cursor = Cursors.Hand;
            button_number3.Font = new Font("Segoe UI", 15F);
            button_number3.Location = new Point(211, 335);
            button_number3.Name = "button_number3";
            button_number3.Size = new Size(80, 67);
            button_number3.TabIndex = 15;
            button_number3.Text = "3";
            button_number3.UseVisualStyleBackColor = false;
            button_number3.Click += button17_Click;
            button_number3.MouseDown += MouseDown;
            // 
            // button_number0
            // 
            button_number0.BackColor = SystemColors.ButtonFace;
            button_number0.Cursor = Cursors.Hand;
            button_number0.Font = new Font("Segoe UI", 15F);
            button_number0.Location = new Point(125, 409);
            button_number0.Name = "button_number0";
            button_number0.Size = new Size(80, 67);
            button_number0.TabIndex = 14;
            button_number0.Text = "0";
            button_number0.UseVisualStyleBackColor = false;
            button_number0.Click += button18_Click;
            button_number0.MouseDown += MouseDown;
            // 
            // Texto
            // 
            Texto.Font = new Font("Segoe UI", 15F);
            Texto.Location = new Point(34, 30);
            Texto.Multiline = true;
            Texto.Name = "Texto";
            Texto.RightToLeft = RightToLeft.No;
            Texto.Size = new Size(351, 66);
            Texto.TabIndex = 18;
            Texto.TextChanged += Texto_TextChanged;
            // 
            // button_open_parenthesis
            // 
            button_open_parenthesis.BackColor = SystemColors.ButtonFace;
            button_open_parenthesis.BackgroundImageLayout = ImageLayout.None;
            button_open_parenthesis.Cursor = Cursors.Hand;
            button_open_parenthesis.FlatAppearance.BorderColor = Color.Red;
            button_open_parenthesis.FlatAppearance.BorderSize = 10;
            button_open_parenthesis.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button_open_parenthesis.FlatAppearance.MouseOverBackColor = Color.Red;
            button_open_parenthesis.Font = new Font("Segoe UI", 15F);
            button_open_parenthesis.ForeColor = SystemColors.ControlText;
            button_open_parenthesis.Location = new Point(34, 115);
            button_open_parenthesis.Name = "button_open_parenthesis";
            button_open_parenthesis.RightToLeft = RightToLeft.No;
            button_open_parenthesis.Size = new Size(80, 67);
            button_open_parenthesis.TabIndex = 19;
            button_open_parenthesis.Text = "(";
            button_open_parenthesis.UseVisualStyleBackColor = false;
            button_open_parenthesis.Click += button7_Click;
            button_open_parenthesis.MouseDown += MouseDown;
            // 
            // button_point
            // 
            button_point.BackColor = SystemColors.ButtonFace;
            button_point.BackgroundImageLayout = ImageLayout.None;
            button_point.Cursor = Cursors.Hand;
            button_point.FlatAppearance.BorderColor = Color.Red;
            button_point.FlatAppearance.BorderSize = 10;
            button_point.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button_point.FlatAppearance.MouseOverBackColor = Color.Red;
            button_point.Font = new Font("Segoe UI", 15F);
            button_point.Location = new Point(34, 410);
            button_point.Name = "button_point";
            button_point.Size = new Size(80, 67);
            button_point.TabIndex = 21;
            button_point.Text = ".";
            button_point.UseVisualStyleBackColor = false;
            button_point.MouseDown += MouseDown;
            // 
            // button_close_parenthesis
            // 
            button_close_parenthesis.BackColor = SystemColors.ButtonFace;
            button_close_parenthesis.BackgroundImageLayout = ImageLayout.None;
            button_close_parenthesis.Cursor = Cursors.Hand;
            button_close_parenthesis.FlatAppearance.BorderColor = Color.Red;
            button_close_parenthesis.FlatAppearance.BorderSize = 10;
            button_close_parenthesis.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button_close_parenthesis.FlatAppearance.MouseOverBackColor = Color.Red;
            button_close_parenthesis.Font = new Font("Segoe UI", 15F);
            button_close_parenthesis.Location = new Point(125, 114);
            button_close_parenthesis.Name = "button_close_parenthesis";
            button_close_parenthesis.RightToLeft = RightToLeft.No;
            button_close_parenthesis.Size = new Size(80, 67);
            button_close_parenthesis.TabIndex = 22;
            button_close_parenthesis.Text = ")";
            button_close_parenthesis.UseVisualStyleBackColor = false;
            button_close_parenthesis.Click += button1_Click_1;
            button_close_parenthesis.MouseDown += MouseDown;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.Red;
            button1.FlatAppearance.BorderSize = 10;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            button1.FlatAppearance.MouseOverBackColor = Color.Red;
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(211, 114);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.No;
            button1.Size = new Size(80, 67);
            button1.TabIndex = 23;
            button1.Text = "DEL";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_2;
            button1.MouseDown += button_delete_MouseDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(406, 518);
            Controls.Add(button1);
            Controls.Add(button_close_parenthesis);
            Controls.Add(button_point);
            Controls.Add(button_open_parenthesis);
            Controls.Add(Texto);
            Controls.Add(button_number9);
            Controls.Add(button_number6);
            Controls.Add(button_number3);
            Controls.Add(button_number0);
            Controls.Add(button_number7);
            Controls.Add(button_number4);
            Controls.Add(button_number1);
            Controls.Add(button_number8);
            Controls.Add(button_number5);
            Controls.Add(button_number2);
            Controls.Add(button_minus);
            Controls.Add(button_multiply);
            Controls.Add(button_divide);
            Controls.Add(button3);
            Controls.Add(button_equal);
            Controls.Add(button_plus);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            Text = "Discalculia";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_plus;
        private Button button_equal;
        private Button button3;
        private Button button_divide;
        private Button button_multiply;
        private Button button_minus;
        private Button button_number8;
        private Button button_number5;
        private Button button_number2;
        private Button button_number7;
        private Button button_number4;
        private Button button_number1;
        private Button button_number9;
        private Button button_number6;
        private Button button_number3;
        private Button button_number0;
        private TextBox Texto;
        private Button button_open_parenthesis;
        private Button button_point;
        private Button button_close_parenthesis;
        private Button button1;
    }
}
