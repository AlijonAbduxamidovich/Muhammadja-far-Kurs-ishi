using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Muhammadja_far_Kurs_ishi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.ShowDialog();
            this.Close();

           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Fan : Berilganlar bazasi");
            comboBox1.Items.Add("Fan : Dasturlash asoslari");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label3.Text = comboBox1.Text;
            if (label3.Text == "Fan : Berilganlar bazasi") label7.Text = "Qabul qildi : Mehribonu Raximova";
            else label7.Text = "Qabul qildi : Xo'jayev Shukurjon";
        }
    }
}
