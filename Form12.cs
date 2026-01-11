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
    public partial class Form12 : Form
    {
        public Form12()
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
            comboBox1.SelectedIndex = 0;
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
            string user_name = updateText(textBox2.Text.Trim());
            string user_password = updateText(textBox3.Text.Trim());
            string fullname = updateText(textBox4.Text.Trim());
            string Rol=updateText(comboBox1.Text.Trim());

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != ""&&comboBox1.Text!="")
            {
                User UserOB = new User(user_name, user_password, fullname, Rol);
                ControlUser controlUser = new ControlUser();

                if (controlUser.InsertUser(UserOB))
                {
                    MessageBox.Show("ma'lumotlar bazaga kiritildi");
                    ClearBox();
                }
                else
                {
                    MessageBox.Show("ma'lumotlar bazaga kiritilmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha ma'lumotlarni to'ldirish shart !");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Text.Trim());
            string user_name = updateText(textBox2.Text.Trim());
            string user_password = updateText((textBox3.Text.Trim()));
            string fullname = updateText((textBox3.Text.Trim()));
            string Rol=updateText(comboBox1.Text.Trim());
            if (textBox1.Text != "")
            {
                User UserOB = new User(id, user_name, user_password, fullname,Rol);
                ControlUser controlUser = new ControlUser();

                if (controlUser.UpdateUser(UserOB))
                {
                    MessageBox.Show("ma'lumotlar yangilandi");
                    ClearBox();
                }
                else
                {
                    MessageBox.Show("ma'lumotlar yangilanmadi!");
                }
            }
            else
            {
                MessageBox.Show("Barcha ma'lumotlarni to'ldirish shart!");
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
                    ControlUser controlUser = new ControlUser();
                    if (controlUser.DeleteData(id))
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

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlUser controlUser = new ControlUser();
                dataGridView1.DataSource = controlUser.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;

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
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["user_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["user_password"].FormattedValue.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["fullname"].FormattedValue.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["Rol"].FormattedValue.ToString();
            }
        }

        private void Form12_Load(object sender, EventArgs e)
        {
           UploadDataToDataGridView();
            comboBox1.Items.Add("Director");
            comboBox1.Items.Add("Employee");
            comboBox1.Items.Add("customer");

        }
        public void UploadDataToDataGridView()
        {
            ControlUser controlUser = new ControlUser();
            dataGridView1.DataSource = controlUser.GetdataUser();
            dataGridView1.Columns["ID"].Width = 50;
        }
    }
}
