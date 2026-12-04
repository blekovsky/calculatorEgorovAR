using Calculator;
using System;
using System.Windows.Forms;

namespace calculator
{
    public partial class MainForm : Form
    {
        private CalculatorEngine engine = new CalculatorEngine();
        private bool isResultDisplayed = false;

        public MainForm()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(MainForm_KeyPress);

            // Привязка кнопок цифр (всего по одному разу!)
            button1.Click += Button_Click;
            button2.Click += Button_Click;
            button3.Click += Button_Click;
            button4.Click += Button_Click;
            button5.Click += Button_Click;
            button6.Click += Button_Click;
            button7.Click += Button_Click;
            button8.Click += Button_Click;
            button9.Click += Button_Click;
            button10.Click += Button_Click;
            button11.Click += Button_Click;

            // Привязка операторов
            button13.Click += ButtonOperator_Click;
            button14.Click += ButtonOperator_Click;
            button15.Click += ButtonOperator_Click;
            button16.Click += ButtonOperator_Click;

            // Привязка спец. кнопок
            button12.Click += ButtonChangeSign_Click;
            button17.Click += ButtonEquals_Click;
            button18.Click += ButtonClear_Click;
            button19.Click += ButtonSqrt_Click;
            button20.Click += ButtonPercent_Click;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (isResultDisplayed)
            {
                textBox1.Text = "";
                isResultDisplayed = false;
            }

            if (btn.Text == "," || btn.Text == ".")
            {
                if (!InputValidator.CanAddDecimal(textBox1.Text)) return;
                textBox1.Text += ",";
                return;
            }

            // Здесь добавляется ровно один символ!
            textBox1.Text += btn.Text;
        }

        private void ButtonOperator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            isResultDisplayed = false;

            if (textBox1.Text.Length > 0)
            {
                char lastChar = textBox1.Text[textBox1.Text.Length - 1];
                if ("+-*/".Contains(lastChar.ToString()))
                {
                    textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1) + btn.Text;
                    return;
                }
            }
            textBox1.Text += btn.Text;
        }

        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            string expression = textBox1.Text;
            string result = engine.Calculate(expression);
            textBox1.Text = result;
            isResultDisplayed = true;
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            isResultDisplayed = false;
        }

        private void ButtonSqrt_Click(object sender, EventArgs e)
        {
            textBox1.Text = engine.SquareRoot(textBox1.Text);
            isResultDisplayed = true;
        }

        private void ButtonPercent_Click(object sender, EventArgs e)
        {
            textBox1.Text = engine.Percent(textBox1.Text);
            isResultDisplayed = true;
        }

        private void ButtonChangeSign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;

            if (textBox1.Text.StartsWith("-"))
                textBox1.Text = textBox1.Text.Substring(1);
            else
                textBox1.Text = "-" + textBox1.Text;
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.') e.KeyChar = ',';

            if (InputValidator.IsValidChar(e.KeyChar))
            {
                if (e.KeyChar == ',')
                {
                    if (InputValidator.CanAddDecimal(textBox1.Text)) textBox1.Text += ",";
                }
                else
                {
                    if (isResultDisplayed && char.IsDigit(e.KeyChar))
                    {
                        textBox1.Text = "";
                        isResultDisplayed = false;
                    }
                    textBox1.Text += e.KeyChar;
                }
                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Enter)
            {
                ButtonEquals_Click(null, null);
                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Escape || e.KeyChar == (char)Keys.Back)
            {
                ButtonClear_Click(null, null);
                e.Handled = true;
            }
            else
            {
                e.Handled = true;
            }
        }
    }
}