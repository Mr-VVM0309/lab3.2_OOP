using System;
using System.Windows.Forms;

namespace lab3._2_OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Арифметична");
            comboBox1.Items.Add("Геометрична");
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double first = Convert.ToDouble(textBox1.Text);
                double param = Convert.ToDouble(textBox2.Text);
                int n = Convert.ToInt32(textBox3.Text);

                Series s;

                if (comboBox1.SelectedIndex == 0)
                    s = new Linear(first, param);
                else
                    s = new Exponential(first, param);

                label1.Text =
                    "Елемент = " + s.GetElement(n) +
                    Environment.NewLine +
                    "Сума = " + s.GetSum(n);
            }
            catch
            {
                MessageBox.Show("Помилка");
            }
        }
    }

    abstract class Series
    {
        protected double first;

        public Series(double first)
        {
            this.first = first;
        }

        public abstract double GetElement(int j);
        public abstract double GetSum(int n);
    }

    class Linear : Series
    {
        private double d;

        public Linear(double first, double d) : base(first)
        {
            this.d = d;
        }

        public override double GetElement(int j)
        {
            return first + (j - 1) * d;
        }

        public override double GetSum(int n)
        {
            return n * (2 * first + (n - 1) * d) / 2;
        }
    }

    class Exponential : Series
    {
        private double q;

        public Exponential(double first, double q) : base(first)
        {
            this.q = q;
        }

        public override double GetElement(int j)
        {
            return first * Math.Pow(q, j - 1);
        }

        public override double GetSum(int n)
        {
            if (q == 1)
                return first * n;

            return first * (Math.Pow(q, n) - 1) / (q - 1);
        }
    }
}