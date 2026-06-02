namespace windowsForms_5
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
            label1 = new Label();
            textBox_valor1 = new TextBox();
            label2 = new Label();
            textBox_valor2 = new TextBox();
            button_somar = new Button();
            button_subtrair = new Button();
            button_dividir = new Button();
            button_multiplicar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 111);
            label1.Name = "label1";
            label1.Size = new Size(88, 15);
            label1.TabIndex = 0;
            label1.Text = "Digite um valor";
            // 
            // textBox_valor1
            // 
            textBox_valor1.Location = new Point(194, 103);
            textBox_valor1.Name = "textBox_valor1";
            textBox_valor1.Size = new Size(100, 23);
            textBox_valor1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 145);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 2;
            label2.Text = "Digite outro valor";
            label2.Click += label2_Click;
            // 
            // textBox_valor2
            // 
            textBox_valor2.Location = new Point(194, 142);
            textBox_valor2.Name = "textBox_valor2";
            textBox_valor2.Size = new Size(100, 23);
            textBox_valor2.TabIndex = 3;
            // 
            // button_somar
            // 
            button_somar.Location = new Point(28, 202);
            button_somar.Name = "button_somar";
            button_somar.Size = new Size(69, 22);
            button_somar.TabIndex = 4;
            button_somar.Text = "+";
            button_somar.UseVisualStyleBackColor = true;
            button_somar.Click += button_somar_Click;
            // 
            // button_subtrair
            // 
            button_subtrair.Location = new Point(103, 202);
            button_subtrair.Name = "button_subtrair";
            button_subtrair.Size = new Size(75, 23);
            button_subtrair.TabIndex = 5;
            button_subtrair.Text = "-";
            button_subtrair.UseVisualStyleBackColor = true;
            button_subtrair.Click += button_subtrair_Click;
            // 
            // button_dividir
            // 
            button_dividir.Location = new Point(184, 202);
            button_dividir.Name = "button_dividir";
            button_dividir.Size = new Size(75, 23);
            button_dividir.TabIndex = 6;
            button_dividir.Text = "/";
            button_dividir.UseVisualStyleBackColor = true;
            button_dividir.Click += button3_Click;
            // 
            // button_multiplicar
            // 
            button_multiplicar.Location = new Point(265, 202);
            button_multiplicar.Name = "button_multiplicar";
            button_multiplicar.Size = new Size(75, 23);
            button_multiplicar.TabIndex = 7;
            button_multiplicar.Text = "*";
            button_multiplicar.UseVisualStyleBackColor = true;
            button_multiplicar.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 364);
            Controls.Add(button_multiplicar);
            Controls.Add(button_dividir);
            Controls.Add(button_subtrair);
            Controls.Add(button_somar);
            Controls.Add(textBox_valor2);
            Controls.Add(label2);
            Controls.Add(textBox_valor1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox_valor1;
        private Label label2;
        private TextBox textBox_valor2;
        private Button button_somar;
        private Button button_subtrair;
        private Button button_dividir;
        private Button button_multiplicar;
    }
}
