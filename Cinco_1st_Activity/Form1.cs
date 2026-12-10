namespace Cinco_1st_Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Calculate("+");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Calculate("/");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Calculate("-");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Calculate("*");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Calculate(string operation)
        {
            if (!decimal.TryParse(textBox1.Text, out decimal firstNumber) ||
                !decimal.TryParse(textBox2.Text, out decimal secondNumber))
            {
                textBox3.Text = "Invalid input";
                return;
            }

            if (operation == "/" && secondNumber == 0)
            {
                textBox3.Text = "Cannot divide by zero";
                return;
            }

            decimal result = operation switch
            {
                "+" => firstNumber + secondNumber,
                "-" => firstNumber - secondNumber,
                "*" => firstNumber * secondNumber,
                "/" => firstNumber / secondNumber,
                _ => 0
            };

            textBox3.Text = $"Result: {result}";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
