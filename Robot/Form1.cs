using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Robot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                robot[] robots = new robot[3];
                for (int i = 0; i < robots.Length; i++)
                {
                    robots[i] = new robot();
                }
                robots[0].kollife = Convert.ToInt32(textBox1.Text);
                robots[1].kollife = Convert.ToInt32(textBox2.Text);
                robots[2].kollife = Convert.ToInt32(textBox3.Text);
                if (robots[0].kollife <= 0 || robots[1].kollife <= 0 || robots[2].kollife <= 0)
                {
                    MessageBox.Show("Введите количесвто жизней больше 0");
                }
                else
                {
                    label1.Text = "Количество жизней робота 1 в начале игры: " + robots[0].kollife;
                    label4.Text = "Количество жизней робота 2 в начале игры: " + robots[1].kollife;
                    label6.Text = "Количество жизней робота 3 в начале игры: " + robots[2].kollife;
                    int startKolLife = robots[0].kollife;
                    robots[0].min(robots[0].kollife);
                    robots[0].kol(startKolLife, new robot[] { robots[1], robots[2] });
                    label2.Text = "Количество жизней робота 1 после игры: " + robots[0].kollife;
                    label3.Text = "Количество жизней робота 2 после игры: " + robots[1].kollife;
                    label5.Text = "Количество жизней робота 3 после игры: " + robots[2].kollife;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка!");
            }
        }
    }
}
