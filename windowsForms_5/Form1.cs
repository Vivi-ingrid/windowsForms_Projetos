namespace windowsForms_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(textBox_valor1.Text);
            valor2 = double.Parse(textBox_valor2.Text);

            resultado = valor1 / valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(textBox_valor1.Text);
            valor2 = double.Parse(textBox_valor2.Text);

            resultado = valor1 * valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void button_somar_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(textBox_valor1.Text);
            valor2 = double.Parse(textBox_valor2.Text);

            resultado = valor1 + valor2;

            MessageBox.Show($"O resultado é {resultado}");

        }

        private void button_subtrair_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;

            valor1 = double.Parse(textBox_valor1.Text);
            valor2 = double.Parse(textBox_valor2.Text);

            resultado = valor1 - valor2;

            MessageBox.Show($"O resultado é {resultado}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
