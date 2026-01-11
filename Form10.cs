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
    public partial class Form10 : Form
    {
        public Form10()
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
            textBox4.Text = "";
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["ID"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["customer_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["customer_phone"].FormattedValue.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["customer_addr"].FormattedValue.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string customer_name = updateText(textBox2.Text.Trim());
            string customer_phone = updateText(textBox3.Text.Trim());
            string customer_address= updateText(textBox4.Text.Trim());

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text!="")
            {
                Customer CustomerOB = new Customer(customer_name, customer_phone,customer_address);
                ControlCustomer controlCustomer = new ControlCustomer();

                if (controlCustomer.InsertCustomer(CustomerOB))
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
        public void UploadDataToDataGridView()
        {
            ControlCustomer controlCustomer = new ControlCustomer();
            dataGridView1.DataSource = controlCustomer.GetdataCustomer();
            dataGridView1.Columns["ID"].Width = 50;
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Text.Trim());
            string customer_name = updateText(textBox2.Text.Trim());
            string customer_phone = updateText((textBox3.Text.Trim()));
            string customer_address = updateText((textBox3.Text.Trim()));
            if (textBox1.Text != "")
            {
                Customer CustomerOB = new Customer(id, customer_name, customer_phone,customer_address);
                ControlCustomer controlCustomer = new ControlCustomer();

                if (controlCustomer.UpdateCustomer(CustomerOB))
                {
                    MessageBox.Show("ma'lumotlar yangilandi");
                    ClearBox();
                }
                else
                {
                    MessageBox.Show("ma'lumotlar yangilanmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha ma'lumotlarni to'ldirish shart !");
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
                    ControlCustomer controlCustomer = new ControlCustomer();
                    if (controlCustomer.DeleteData(id))
                    {
                        MessageBox.Show("Element O'chirildi.");
                    }
                    else
                    {
                        MessageBox.Show("Element o'chirilmadi! ");
                    }
                }
                ClearBox();
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlCustomer controlCustomer = new ControlCustomer();
                dataGridView1.DataSource = controlCustomer.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;

            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
}
