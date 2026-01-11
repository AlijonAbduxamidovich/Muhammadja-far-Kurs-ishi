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
    public partial class Form6 : Form
    {
        public Form6()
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
            comboBox2.SelectedIndex = 0;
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
            string seat_num= updateText(textBox2.Text.Trim());
            string seat_row = updateText(textBox3.Text.Trim());
            string seat_stat = updateText(comboBox2.Text.Trim());
            int venue_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (textBox2.Text != "" && textBox3.Text != "" && comboBox2.Text != "" && comboBox1.Text != "")
            {
                Seating  seatingOB = new Seating(seat_num ,seat_row ,seat_stat, venue_id);
                 ControlSeating controlSeating = new ControlSeating();

                if (controlSeating.InsertSeating(seatingOB))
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
            string seat_num = updateText(textBox2.Text.Trim());
            string seat_row = updateText(textBox3.Text.Trim());
            string seat_stat = updateText(comboBox2.Text.Trim());
           
            int venue_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (textBox2.Text != "" && textBox3.Text != "" && comboBox2.Text != "" && comboBox1.Text != "")
            {
                Seating seatingOB = new Seating(id,seat_num, seat_row,seat_stat, venue_id);
                ControlSeating controlSeating = new ControlSeating();

                if (controlSeating.UpdateSeating(seatingOB))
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
                    ControlSeating controlSeating = new ControlSeating();
                    if (controlSeating.DeleteData(id))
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
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlSeating controlSeating = new ControlSeating();
                dataGridView1.DataSource = controlSeating.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;

            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
        public void UploadDataToDataGridView()
        {
            ControlSeating controlSeating = new ControlSeating();
            dataGridView1.DataSource = controlSeating.GetdataSeating();
            dataGridView1.Columns["ID"].Width = 50;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
            comboBox2.Items.Add("True");
            comboBox2 .Items.Add("False");  
            DataTable d = new DataTable();
            GetData f = new GetData();
            d = f.GetdataForForm4();



            for (int i = 0; i < d.Rows.Count; i++)
            {
                comboBox1.Items.Add(d.Rows[i]["ID"] + "," + d.Rows[i]["venue_name"]);
            }
        }
         public int findInd2(string s)
        {
            for (int i = 0; i < comboBox1.Items.Count; i++)
            {
                if (comboBox1.Items[i].ToString().Contains(s))
                {
                    return i;
                }
            }
            return -1;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["ID"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["seat_num"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["seat_row"].FormattedValue.ToString();
                comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["seat_stat"].FormattedValue.ToString();
                comboBox1.SelectedIndex  =findInd2 ( dataGridView1.Rows[e.RowIndex].Cells["venue_name"].FormattedValue.ToString());
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ControlSeating controlSeating = new ControlSeating();
            dataGridView1.DataSource = controlSeating.GetdatafreeSeating();
            dataGridView1.Columns["ID"].Width = 50;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
