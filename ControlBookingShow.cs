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
    internal class ControlBookingShow:ConnectDB 
    {
        public bool InsertBookingShow(BookingShow bookingShow )
        {
            int e = 0;
            SqlText = "insert into BookingShow values(" + bookingShow.book_id + "," + bookingShow.show_id+ ","+bookingShow.pricing_id+")";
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

        public bool UpdateBookingShow(BookingShow bookingShow )
        {
            int e = 0;
            SqlText = "update BookingShow set booking_id=" + bookingShow.book_id + ",show_id=" + bookingShow.show_id + ",pricing_id="+bookingShow.pricing_id+"  where ID=" + bookingShow.id + "";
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
            SqlText = "delete BookingShow where ID=" + id + "";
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

        public DataTable GetdataBookingShow()
        {
            DataTable dt = new DataTable();
            SqlText = "select BookingShow.ID ,Booking.booking_date,Show.show_name,Price.price_cat  \r\nfrom BookingShow\r\nleft join Booking on BookingShow.booking_id = Booking.ID \r\nleft join Show on BookingShow.show_id = Show.ID \r\nleft join Price on Price.ID = BookingShow.pricing_id ";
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
            SqlText = "select BookingShow.ID ,Booking.booking_date,Show.show_name,Price.price_cat  \r\nfrom BookingShow\r\nleft join Booking on BookingShow.booking_id = Booking.ID \r\nleft join Show on BookingShow.show_id = Show.ID \r\nleft join Price on Price.ID = BookingShow.pricing_id  where booking_date like '%" + keyText + "%'or show_name like '%" + keyText + "%'or price_cat like '%" + keyText + "%'";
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

    class BookingShow
    {
        public int id;
        public int book_id;
        public int show_id;
        public int pricing_id;

        public BookingShow(int id, int book_id, int show_id, int pricing_id)
        {
            this.id = id;
            this.book_id = book_id;
            this.show_id = show_id;
            this.pricing_id = pricing_id;
        }

        public BookingShow( int book_id, int show_id, int pricing_id)
        {
           
            this.book_id = book_id;
            this.show_id = show_id;
            this.pricing_id = pricing_id;
        }
    }
}
