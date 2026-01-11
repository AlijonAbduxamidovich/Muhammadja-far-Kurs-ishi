using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Muhammadja_far_Kurs_ishi
{
    internal class GetData:ConnectDB
    {
        public DataTable GetdataForLabel(string login, string parol)
        {
            DataTable dt = new DataTable();
            SqlText = "select fullname,Rol from Users where user_name = '" + login + "' and user_password='" + parol + "'";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm4()
        {
            DataTable dt = new DataTable();
            SqlText = "select ID,venue_name from Venue";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
        public DataTable GetdataForForm5()
        {
            DataTable dt = new DataTable();
            SqlText = "select ID,customer_name from Customer";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm7_1_1(int id)
        {
            DataTable dt = new DataTable();
            SqlText = "select customer_name from Customer where ID = "+id+"";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm7_1()
        {
            DataTable dt = new DataTable();
            SqlText = "select ID,customer_id from Booking ";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm7_2()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Seating ";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
        public DataTable GetdataForForm8_1()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Booking ";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm8_2()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Show ";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm8_3()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Price ";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
    }
}
