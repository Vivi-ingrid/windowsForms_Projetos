namespace windwsForms_6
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            checkBox_casapropria = new CheckBox();
            checkBox_veiculo = new CheckBox();
            textBox_nome = new TextBox();
            dateTimePicker_dn = new DateTimePicker();
            maskedTextBox_telefone = new MaskedTextBox();
            comboBox_estadocivil = new ComboBox();
            groupBox1 = new GroupBox();
            radioButton_outros = new RadioButton();
            radioButton_feminino = new RadioButton();
            radioButton_masculino = new RadioButton();
            button_excluir = new Button();
            button_limpar = new Button();
            listBox_lista = new ListBox();
            dataGridView_pessoa = new DataGridView();
            button_cadastrar = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_pessoa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 22);
            label1.Name = "label1";
            label1.Size = new Size(63, 21);
            label1.TabIndex = 0;
            label1.Text = "NOME:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 57);
            label2.Name = "label2";
            label2.Size = new Size(189, 21);
            label2.TabIndex = 1;
            label2.Text = "DATA DE NASCIMENTO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 91);
            label3.Name = "label3";
            label3.Size = new Size(118, 21);
            label3.TabIndex = 2;
            label3.Text = "ESTADO CIVIL:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(22, 122);
            label4.Name = "label4";
            label4.Size = new Size(91, 21);
            label4.TabIndex = 3;
            label4.Text = "TELEFONE:";
            // 
            // checkBox_casapropria
            // 
            checkBox_casapropria.AutoSize = true;
            checkBox_casapropria.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_casapropria.Location = new Point(61, 155);
            checkBox_casapropria.Name = "checkBox_casapropria";
            checkBox_casapropria.Size = new Size(203, 25);
            checkBox_casapropria.TabIndex = 4;
            checkBox_casapropria.Text = "POSSUI CASA PROPRIA";
            checkBox_casapropria.UseVisualStyleBackColor = true;
            // 
            // checkBox_veiculo
            // 
            checkBox_veiculo.AutoSize = true;
            checkBox_veiculo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_veiculo.Location = new Point(341, 155);
            checkBox_veiculo.Name = "checkBox_veiculo";
            checkBox_veiculo.Size = new Size(157, 25);
            checkBox_veiculo.TabIndex = 5;
            checkBox_veiculo.Text = "POSSUI VEICULO";
            checkBox_veiculo.UseVisualStyleBackColor = true;
            // 
            // textBox_nome
            // 
            textBox_nome.Location = new Point(91, 22);
            textBox_nome.Name = "textBox_nome";
            textBox_nome.Size = new Size(432, 23);
            textBox_nome.TabIndex = 6;
            // 
            // dateTimePicker_dn
            // 
            dateTimePicker_dn.Location = new Point(214, 57);
            dateTimePicker_dn.Name = "dateTimePicker_dn";
            dateTimePicker_dn.Size = new Size(309, 23);
            dateTimePicker_dn.TabIndex = 7;
            // 
            // maskedTextBox_telefone
            // 
            maskedTextBox_telefone.Location = new Point(119, 122);
            maskedTextBox_telefone.Mask = "(99)0 0000-0000";
            maskedTextBox_telefone.Name = "maskedTextBox_telefone";
            maskedTextBox_telefone.Size = new Size(404, 23);
            maskedTextBox_telefone.TabIndex = 8;
            // 
            // comboBox_estadocivil
            // 
            comboBox_estadocivil.FormattingEnabled = true;
            comboBox_estadocivil.Location = new Point(136, 91);
            comboBox_estadocivil.Name = "comboBox_estadocivil";
            comboBox_estadocivil.Size = new Size(387, 23);
            comboBox_estadocivil.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton_outros);
            groupBox1.Controls.Add(radioButton_feminino);
            groupBox1.Controls.Add(radioButton_masculino);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(22, 186);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(501, 108);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "SEXO";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // radioButton_outros
            // 
            radioButton_outros.AutoSize = true;
            radioButton_outros.Location = new Point(370, 51);
            radioButton_outros.Name = "radioButton_outros";
            radioButton_outros.Size = new Size(92, 25);
            radioButton_outros.TabIndex = 13;
            radioButton_outros.TabStop = true;
            radioButton_outros.Text = "OUTROS";
            radioButton_outros.UseVisualStyleBackColor = true;
            // 
            // radioButton_feminino
            // 
            radioButton_feminino.AutoSize = true;
            radioButton_feminino.Location = new Point(208, 51);
            radioButton_feminino.Name = "radioButton_feminino";
            radioButton_feminino.Size = new Size(108, 25);
            radioButton_feminino.TabIndex = 12;
            radioButton_feminino.TabStop = true;
            radioButton_feminino.Text = "FEMININO";
            radioButton_feminino.UseVisualStyleBackColor = true;
            // 
            // radioButton_masculino
            // 
            radioButton_masculino.AutoSize = true;
            radioButton_masculino.Location = new Point(22, 51);
            radioButton_masculino.Name = "radioButton_masculino";
            radioButton_masculino.Size = new Size(123, 25);
            radioButton_masculino.TabIndex = 0;
            radioButton_masculino.TabStop = true;
            radioButton_masculino.Text = "MASCULINO";
            radioButton_masculino.UseVisualStyleBackColor = true;
            // 
            // button_excluir
            // 
            button_excluir.FlatStyle = FlatStyle.Flat;
            button_excluir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_excluir.Location = new Point(231, 300);
            button_excluir.Name = "button_excluir";
            button_excluir.Size = new Size(149, 31);
            button_excluir.TabIndex = 13;
            button_excluir.Text = "EXCLUIR";
            button_excluir.UseVisualStyleBackColor = true;
            button_excluir.Click += button2_Click;
            // 
            // button_limpar
            // 
            button_limpar.FlatStyle = FlatStyle.Flat;
            button_limpar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_limpar.Location = new Point(386, 300);
            button_limpar.Name = "button_limpar";
            button_limpar.Size = new Size(140, 31);
            button_limpar.TabIndex = 14;
            button_limpar.Text = "LIMPAR";
            button_limpar.UseVisualStyleBackColor = true;
            button_limpar.Click += button_limpar_Click;
            // 
            // listBox_lista
            // 
            listBox_lista.FormattingEnabled = true;
            listBox_lista.ItemHeight = 15;
            listBox_lista.Location = new Point(22, 357);
            listBox_lista.Name = "listBox_lista";
            listBox_lista.Size = new Size(504, 79);
            listBox_lista.TabIndex = 15;
            // 
            // dataGridView_pessoa
            // 
            dataGridView_pessoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_pessoa.Location = new Point(22, 455);
            dataGridView_pessoa.Name = "dataGridView_pessoa";
            dataGridView_pessoa.Size = new Size(504, 150);
            dataGridView_pessoa.TabIndex = 16;
            // 
            // button_cadastrar
            // 
            button_cadastrar.FlatStyle = FlatStyle.Flat;
            button_cadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_cadastrar.Location = new Point(22, 300);
            button_cadastrar.Name = "button_cadastrar";
            button_cadastrar.Size = new Size(203, 31);
            button_cadastrar.TabIndex = 17;
            button_cadastrar.Text = "CADASTRAR | ALTERAR";
            button_cadastrar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 629);
            Controls.Add(button_cadastrar);
            Controls.Add(dataGridView_pessoa);
            Controls.Add(listBox_lista);
            Controls.Add(button_limpar);
            Controls.Add(button_excluir);
            Controls.Add(groupBox1);
            Controls.Add(comboBox_estadocivil);
            Controls.Add(maskedTextBox_telefone);
            Controls.Add(dateTimePicker_dn);
            Controls.Add(textBox_nome);
            Controls.Add(checkBox_veiculo);
            Controls.Add(checkBox_casapropria);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_pessoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox checkBox_casapropria;
        private CheckBox checkBox_veiculo;
        private TextBox textBox_nome;
        private DateTimePicker dateTimePicker_dn;
        private MaskedTextBox maskedTextBox_telefone;
        private ComboBox comboBox_estadocivil;
        private GroupBox groupBox1;
        private RadioButton radioButton_outros;
        private RadioButton radioButton_feminino;
        private RadioButton radioButton_masculino;
        private Button button_excluir;
        private Button button_limpar;
        private ListBox listBox_lista;
        private DataGridView dataGridView_pessoa;
        private Button button_cadastrar;
    }
}
