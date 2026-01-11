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
    public partial class Form8 : Form
    {
        public Form8()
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
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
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
            int booking_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));
            int show_id = Convert.ToInt32(updateText(comboBox2.SelectedItem.ToString().Trim().Split(',')[0]));
            int pricing_id = Convert.ToInt32(updateText(comboBox3.SelectedItem.ToString().Trim().Split(',')[0]));

            if (comboBox2.Text != "" && comboBox1.Text != "")
            {
                BookingShow BookingshowOB = new BookingShow(booking_id, show_id,pricing_id);
                ControlBookingShow controlBookingShow = new ControlBookingShow();

                if (controlBookingShow.InsertBookingShow(BookingshowOB))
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
            int booking_id = Convert.ToInt32(updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]));
            int show_id = Convert.ToInt32(updateText(comboBox2.SelectedItem.ToString().Trim().Split(',')[0]));
            int pricing_id = Convert.ToInt32(updateText(comboBox3.SelectedItem.ToString().Trim().Split(',')[0]));
            if (textBox1.Text != "" && comboBox2.Text != "" && comboBox1.Text != "")
            {
                BookingShow BookingShowOB = new BookingShow(id, booking_id, show_id,pricing_id);
                ControlBookingShow controlBookingShow = new ControlBookingShow();

                if (controlBookingShow.UpdateBookingShow(BookingShowOB))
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
                    ControlBookingShow controlBookingShow = new ControlBookingShow();
                    if (controlBookingShow.DeleteData(id))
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
            ControlBookingShow controlBookingShow = new ControlBookingShow();
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                
                dataGridView1.DataSource = controlBookingShow.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;

            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
        public int findInd1(string s)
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

        public int findInd2(string s)
        {
            for (int i = 0; i < comboBox2.Items.Count; i++)
            {
                if (comboBox2.Items[i].ToString().Contains(s))
                {
                    return i;
                }
            }
            return -1;
        }

        public int findInd3(string s)
        {
            for (int i = 0; i < comboBox3.Items.Count; i++)
            {
                if (comboBox3.Items[i].ToString().Contains(s))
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
                comboBox1.SelectedIndex  =findInd1( dataGridView1.Rows[e.RowIndex].Cells["booking_date"].FormattedValue.ToString());
                comboBox2.SelectedIndex  =findInd2 ( dataGridView1.Rows[e.RowIndex].Cells["show_name"].FormattedValue.ToString());
                comboBox3.SelectedIndex  =findInd3 ( dataGridView1.Rows[e.RowIndex].Cells["price_cat"].FormattedValue.ToString());
            }
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
            DataTable[] d = new DataTable[3];
            GetData f = new GetData();
            d[0] = f.GetdataForForm8_1();
            d[1] = f.GetdataForForm8_2();
            d[2] = f.GetdataForForm8_3();


            for (int i = 0; i < d[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(d[0].Rows[i]["ID"] + "," + d[0].Rows[i]["booking_date"]);

            }

            for (int i = 0; i < d[1].Rows.Count; i++)
            {
                comboBox2.Items.Add(d[1].Rows[i]["ID"] + ", " + d[1].Rows[i]["show_name"] );
            }

            for (int i = 0; i < d[2].Rows.Count; i++)
            {
                comboBox3.Items.Add(d[2].Rows[i]["ID"] + ", " + d[2].Rows[i]["price_cat"]);
            }
        }
        public void UploadDataToDataGridView()
        {
            ControlBookingShow controlBookingShow = new ControlBookingShow();
            dataGridView1.DataSource = controlBookingShow.GetdataBookingShow();
            dataGridView1.Columns["ID"].Width = 50;
        }
    }
}
