using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BasicCalculator_Bautista
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                string textbox1 = textBox1.Text;
                float text1 = float.Parse(textbox1);

                string textbox2 = textBox2.Text;
                float text2 = float.Parse(textbox2);

                float text3 = CalculatorPrivateAssembly.BasicComputation.Addition(text1, text2);

                string textbox3 = text3.ToString();
                textBox3.Text = textbox3;
            }

            if (comboBox1.SelectedIndex == 1)
            {
                string textbox1 = textBox1.Text;
                float text1 = float.Parse(textbox1);

                string textbox2 = textBox2.Text;
                float text2 = float.Parse(textbox2);

                float text3 = CalculatorPrivateAssembly.BasicComputation.Subtraction(text1, text2);

                string textbox3 = text3.ToString();
                textBox3.Text = textbox3;
            }

            if (comboBox1.SelectedIndex == 2)
            {
                string textbox1 = textBox1.Text;
                float text1 = float.Parse(textbox1);

                string textbox2 = textBox2.Text;
                float text2 = float.Parse(textbox2);

                float text3 = CalculatorPrivateAssembly.BasicComputation.Multiplication(text1, text2);

                string textbox3 = text3.ToString();
                textBox3.Text = textbox3;
            }

            if (comboBox1.SelectedIndex == 3)
            {
                string textbox1 = textBox1.Text;
                float text1 = float.Parse(textbox1);

                string textbox2 = textBox2.Text;
                float text2 = float.Parse(textbox2);

                float text3 = CalculatorPrivateAssembly.BasicComputation.Division(text1, text2);

                string textbox3 = text3.ToString();
                textBox3.Text = textbox3;
            }

        }
    }
}
