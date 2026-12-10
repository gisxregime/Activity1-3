namespace Cinco_1st_Activity
{
    public partial class Form1 : Form
    {
        private readonly Label resultLabel;

        public Form1()
        {
            InitializeComponent();

            resultLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 16F),
                Location = new Point(155, 350),
                Name = "resultLabel",
                Text = "Result will appear here."
            };
            Controls.Add(resultLabel);

            button1.Click += (_, _) => Calculate("+");
            button3.Click += (_, _) => Calculate("/");
            button4.Click += (_, _) => Calculate("x");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Calculate("-");
        }

        private void Calculate(string operation)
        {
            if (!double.TryParse(textBox1.Text, out var firstNumber) ||
                !double.TryParse(textBox2.Text, out var secondNumber))
            {
                resultLabel.Text = "Please enter valid numbers in both fields.";
                return;
            }

            if (operation == "/" && secondNumber == 0)
            {
                resultLabel.Text = "Cannot divide by zero.";
                return;
            }

            var result = operation switch
            {
                "+" => firstNumber + secondNumber,
                "-" => firstNumber - secondNumber,
                "/" => firstNumber / secondNumber,
                "x" => firstNumber * secondNumber,
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };

            var resultDescription = operation switch
            {
                "+" => "sum",
                "-" => "difference",
                "/" => "quotient",
                "x" => "product",
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };

            resultLabel.Text = $"The {resultDescription} of two numbers is {result}.";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
