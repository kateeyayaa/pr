using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        Car car = new Car();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void информация_Click(object sender, EventArgs e)
        {
            textBox3.Text = car.Info();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            double amount = Convert.ToDouble(textBox2.Text);
            double extra = car.Refuel(amount);

            if (extra == 0)
                MessageBox.Show("Заправка выполнена полностью!");
            else
                MessageBox.Show($"Не поместилось {extra:F2} л");
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            double km = Convert.ToDouble(textBox1.Text);
            string result = car.Drive(km);
            MessageBox.Show(result);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (car.NeedRefuel())
                MessageBox.Show("Нужно заправляться!");
            else
                MessageBox.Show("Бензина достаточно.");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
