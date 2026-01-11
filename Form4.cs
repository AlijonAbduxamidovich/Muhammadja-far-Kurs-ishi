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
    public partial class Form4 : Form
    {
        public Form4()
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

        private void button2_Click(object sender, EventArgs e)
        {
            string Show_name = updateText(textBox2.Text.Trim());
            string show_desc = updateText(textBox3.Text.Trim());
            string show_time = updateText(textBox4.Text.Trim());
            DateTime show_date = dateTimePicker1.Value;
            int venue_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && comboBox1.Text  != "")
            {
                Show showOB = new Show(Show_name,show_desc,show_time,show_date,venue_id);
                ControlShow controlShow = new ControlShow();

                if (controlShow.InsertShow(showOB))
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

        private void button4_Click(object sender, EventArgs e)
        {
            ClearBox();
        }

        private void button3_Click(object sender, EventArgs e)
        {   int id = Convert.ToInt32(textBox1.Text.Trim());
            string Show_name = updateText(textBox2.Text.Trim());
            string show_desc = updateText(textBox3.Text.Trim());
            string show_time = updateText(textBox4.Text.Trim());
            DateTime show_date = dateTimePicker1.Value;
            int venue_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && comboBox1.Text != "")
            {
                Show showOB = new Show(id,Show_name, show_desc, show_time, show_date, venue_id);
                ControlShow controlShow = new ControlShow();

                if (controlShow.UpdateShow(showOB))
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
                    ControlShow Controlshow = new ControlShow();
                    if (Controlshow.DeleteData(id))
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
                ControlShow Controlshow = new ControlShow();
                dataGridView1.DataSource = Controlshow.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
                
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }

        public int findInd(string s)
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
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["show_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["show_desc"].FormattedValue.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["show_time"].FormattedValue.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells["show_date"].FormattedValue.ToString();
                comboBox1.SelectedIndex  = findInd( dataGridView1.Rows[e.RowIndex].Cells["venue_name"].FormattedValue.ToString());
            }
        }
        public void UploadDataToDataGridView()
        {
            ControlShow controlShow = new ControlShow();
            dataGridView1.DataSource = controlShow.GetdataShow();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();

            DataTable d = new DataTable();
            GetData f = new GetData();
            d= f.GetdataForForm4();
           


            for (int i = 0; i < d.Rows.Count; i++)
            {
                comboBox1.Items.Add(d.Rows[i]["ID"] + "," + d.Rows[i]["venue_name"]);
            }

          
        }
    }
}
