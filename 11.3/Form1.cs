using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class robot : Form
    {
        public robot()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            { 
                Robot robot1 = new Robot(Convert.ToInt32(textBox1.Text));
                Robot robot2 = new Robot(Convert.ToInt32(textBox2.Text));
                Robot robot3 = new Robot(Convert.ToInt32(textBox3.Text));

               
                label7.Text = "Жизни робота1 в начале: " + robot1.GetLife();
                label9.Text = "Жизни робота2 в начале: " + robot2.GetLife();
                label8.Text = "Жизни робота3 в начале: " + robot3.GetLife();

                int before = robot1.GetLife();

               
                robot1.Min();
                int after = robot1.GetLife();

                label4.Text = "Жизни робота1 после игры: " + after;

                
                robot2.Kol(before, after);
                robot3.Kol(before, after);

                label5.Text = "Жизни робота2 после игры: " + robot2.GetLife();
                label6.Text = "Жизни робота3 после игры: " + robot3.GetLife();
            }
            catch
            {
                MessageBox.Show("Введите корректные числа в TextBox!");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
