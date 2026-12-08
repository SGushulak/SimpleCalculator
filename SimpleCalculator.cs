namespace SimpleCalculator
{
    public partial class SimpleCalculator : Form
    {
        public SimpleCalculator()
        {
            InitializeComponent();
            string path = System.IO.Path.Combine(
                AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        //variables
        private int num1 = 0;
        private int num2 = 0;
        private double calcVal = 0;
        private string display;
        private bool firstNum = true;
        private bool plus = false;
        private bool minus = false;
        private bool multiply = false;
        private bool divide = false;
        private bool equals = false;

        private void button1_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 1;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 1;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 2;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 2;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 3;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 3;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 4;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 4;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 5;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 5;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 6;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 6;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 7;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 7;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 8;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 8;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10 + 9;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10 + 9;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (firstNum)
            {
                num1 = num1 * 10;
                display = num1.ToString();
                calcBox.Text = display;
            }
            else
            {
                num2 = num2 * 10;
                display = num2.ToString();
                calcBox.Text = display;
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            num1 = 0;
            num2 = 0;
            display = "0";
            plus = false;
            minus = false;
            multiply = false;
            divide = false;
            firstNum = true;
            equals = false;
            calcBox.Text = display;
        }

        private void equalsBtn_Click(object sender, EventArgs e)
        {
            if (equals)
            {
                display = "Error can't calculate twice";
                calcBox.Text = display;
            }
            else if (plus)
            {
                calcVal = num1 + num2;
                display = num1 + " + " + num2 + " = " + calcVal;
                calcBox.Text = display;
                equals = true;

            }
            else if (minus)
            {
                calcVal = num1 - num2;
                display = num1 + " - " + num2 + " = " + calcVal;
                calcBox.Text = display;
                equals = true;
            }
            else if (multiply)
            {
                calcVal = num1 * num2;
                display = num1 + " x " + num2 + " = " + calcVal;
                calcBox.Text = display;
                equals = true;
            }
            else if (divide)
            {
                try
                {
                    calcVal = num1 / num2;
                    display = num1 + " ÷ " + num2 + " = " + calcVal;
                }
                catch
                {
                    display = "Cant divide by zero";
                }
                calcBox.Text = display;
                equals = true;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            firstNum = false;
            plus = true;
            display = "0";
            calcBox.Text = display;
        }

        private void subtractBtn_Click(object sender, EventArgs e)
        {
            firstNum = false;
            minus = true;
            display = "0";
            calcBox.Text = display;
        }

        private void multiBtn_Click(object sender, EventArgs e)
        {
            firstNum = false;
            multiply = true;
            display = "0";
            calcBox.Text = display;
        }

        private void divideBtn_Click(object sender, EventArgs e)
        {
            firstNum = false;
            divide = true;
            display = "0";
            calcBox.Text = display;
        }
    }
}
