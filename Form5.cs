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
    public partial class Form5 : Form
    {
        public Form5()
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
            textBox9.Text = "";
            comboBox1.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;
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
           
            DateTime booking_date = dateTimePicker1.Value;
            int customer_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (comboBox1.Text != "")
            {
                Booking  bookingOB = new Booking(customer_id,booking_date);
                ControlBooking controlBooking = new ControlBooking();

                if (controlBooking.InsertBooking(bookingOB))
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
           
            DateTime booking_date = dateTimePicker1.Value;
            int customer_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));

            if (textBox1.Text != "" && comboBox1.Text != "")
            {
                Booking bookingOB = new Booking(id, customer_id,booking_date);
                ControlBooking  controlBooking = new ControlBooking();

                if (controlBooking.UpdateBooking(bookingOB))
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
                    ControlBooking controlBooking = new ControlBooking();
                    if (controlBooking.DeleteData(id))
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
                ControlBooking controlBooking = new ControlBooking();
                dataGridView1.DataSource = controlBooking.searchData(keyText);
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
                dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells["booking_date"].FormattedValue.ToString();
                comboBox1.SelectedIndex  =findInd ( dataGridView1.Rows[e.RowIndex].Cells["customer_name"].FormattedValue.ToString());
            }
        }

        public void UploadDataToDataGridView()
        {
            ControlBooking controlBooking = new ControlBooking();
            dataGridView1.DataSource = controlBooking.GetdataBooking();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();

            DataTable d = new DataTable();
            GetData f = new GetData();
            d = f.GetdataForForm5();



            for (int i = 0; i < d.Rows.Count; i++)
            {
                comboBox1.Items.Add(d.Rows[i]["ID"] + "," + d.Rows[i]["customer_name"]);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
