using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Vector GetA() => new Vector(
          double.Parse(textBox2.Text),
          double.Parse(textBox1.Text),
          double.Parse(textBox6.Text));

        Vector GetB() => new Vector(
            double.Parse(textBox5.Text),
            double.Parse(textBox4.Text),
            double.Parse(textBox3.Text));

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Разность: " + Vector.Вычесть(GetA(), GetB()); 
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Сумма: " + Vector.Сложить(GetA(), GetB()); 
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Длина A: " + GetA().Длина(); }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Длина B: " + GetB().Длина(); }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Косинус: " + Vector.Косинус(GetA(), GetB()); }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try { label7.Text = "Скалярное: " + Vector.Скалярное(GetA(), GetB()); }
            catch { MessageBox.Show("Ошибка ввода"); }
        }
    }
}
