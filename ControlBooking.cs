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
    internal class ControlBooking:ConnectDB
    {
        public bool InsertBooking(Booking booking )
        {
            int e = 0;
            SqlText = "insert into Booking values(" + booking.customer_id + ",'" + booking.booking_date + "')";           try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }

        public bool UpdateBooking(Booking booking)
        {
            int e = 0;
            SqlText = "update Booking set customer_id=" + booking.customer_id + ",booking_date='" + booking.booking_date + "' where ID=" + booking.id + "";
            try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }
        public bool DeleteData(int id)
        {
            int e = 0;
            SqlText = "delete Booking where ID=" + id + "";
            try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }

        public DataTable GetdataBooking()
        {
            DataTable dt = new DataTable();
            SqlText = "select Customer.customer_name,Booking.booking_date,Booking.ID \r\nfrom Booking  \r\nleft join Customer  on  Booking.customer_id = Customer.ID \r\n";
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
        public DataTable searchData(string keyText)
        {
            DataTable dt = new DataTable();
            SqlText = "select Customer.customer_name,Booking.booking_date,Booking.ID \r\nfrom Booking  \r\nleft join Customer  on  Booking.customer_id = Customer.ID \r\n where customer_name like '%" + keyText + "%' or booking_date like '%" + keyText + "%'";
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

    public class Booking
    {
        public int id;
        public int customer_id;
        public DateTime booking_date;

        public Booking(int id, int customer_id, DateTime booking_date)
        {
            this.id = id;
            this.customer_id = customer_id;
            this.booking_date = booking_date;
        }

        public Booking( int customer_id, DateTime booking_date)
        {
            this.customer_id = customer_id;
            this.booking_date = booking_date;
        }
    }
}
