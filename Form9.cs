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

namespace Muhammadja_far_Kurs_ishi
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }
        public string updateText(string text)
        {
            string result = "";

            for (int i = 0; i < text.Length; i++)
            {

                if (text.Substring(i, 1) == "'")
                {
                    result += text.Substring(i, 1);
                }
                result += text.Substring(i, 1);
            }
            return result;
        }
        public void ClearBox()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox9.Text = "";
            UploadDataToDataGridView();
           
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearBox();
        }

        private void button2_Click(object sender, EventArgs e)
        {

           string price_cat = updateText( textBox2.Text.Trim());
           string price_amount  = updateText( textBox3.Text.Trim());

            if (textBox2.Text != "" && textBox3.Text != "")
            {
                Pricing PricingOB = new Pricing(price_cat,price_amount);
                ControlPricing controlPricing = new ControlPricing();

                if (controlPricing.InsertPricing(PricingOB))
                {
                    MessageBox.Show("malumotlar bazaga kiritildi");
                    ClearBox();
                }
                else
                {
                    MessageBox.Show("malumotlar bazaga kiritilmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha malumotlarni to'ldirish shart !");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Text.Trim());
            string price_cat = updateText(textBox2.Text.Trim());
            string price_amount = updateText((textBox3.Text.Trim()));
            if (textBox1.Text != "")
            {
                Pricing PricingOB =  new Pricing(id, price_cat ,price_amount );
                ControlPricing controlPricing = new ControlPricing();

                if (controlPricing.UpdatePricing(PricingOB))
                {
                    MessageBox.Show("malumotlar yangilandi");
                    ClearBox();
                }
                else
                {
                    MessageBox.Show("malumotlar yangilanmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha malumotlarni to'ldirish shart !");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                int id = int.Parse(textBox1.Text.Trim());

                DialogResult dr = MessageBox.Show("Element o'chirilsinmi ?", "O'chirish", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    ControlPricing controlPricing = new ControlPricing();
                    if (controlPricing.DeleteData(id))
                    {
                        MessageBox.Show("Element O'chirildi.");
                    }
                    else
                    {
                        MessageBox.Show("Element o'chirilmadi ! ");
                    }
                }
                ClearBox();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ControlPricing controlPricing = new ControlPricing();
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {

                dataGridView1.DataSource = controlPricing.searchData(keyText);
                dataGridView1.Columns["ID"].Width = 50;

            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["ID"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["price_cat"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["price_amount"].FormattedValue.ToString();
            }
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
        }
        public void UploadDataToDataGridView()
        {
            ControlPricing controlPricing = new ControlPricing();
            dataGridView1.DataSource = controlPricing.GetdataPrice();
            dataGridView1.Columns["ID"].Width = 50;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
