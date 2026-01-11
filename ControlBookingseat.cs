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
    internal class ControlBookingseat:ConnectDB
    {
        public bool InsertBookinSeat(BookingSeat bookingSeat)
        {
            int e = 0;
            SqlText = "insert into BookingSeat values("+bookingSeat.Booking_id+","+bookingSeat.seat_id +")";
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

        public bool UpdateBookingSeat(BookingSeat bookingSeat )
        {
            int e = 0;
            SqlText = "update BookingSeat set booking_id=" + bookingSeat.Booking_id  + ",seat_id=" + bookingSeat.seat_id + "  where ID=" + bookingSeat.id + "";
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
            SqlText = "delete BookingSeat where ID=" + id + "";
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

        public DataTable GetdataBookingSaet()
        {
            DataTable dt = new DataTable();
            SqlText = "select BookingSeat.ID,Booking.booking_date ,Seating.seat_row\r\nfrom BookingSeat \r\nleft join Booking  on Booking.ID   = BookingSeat.booking_id \r\nleft join Seating on seat_id = BookingSeat.ID  ";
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
            SqlText = "select BookingSeat.ID,Booking.booking_date ,Seating.seat_row\r\nfrom BookingSeat \r\nleft join Booking  on Booking.ID   = BookingSeat.booking_id \r\nleft join Seating on seat_id = BookingSeat.ID   where booking_date like '%" + keyText + "%'or seat_row like '%" + keyText + "%'";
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

    public class BookingSeat
    {
        public int id;
        public int Booking_id;
        public int seat_id;

        public BookingSeat(int id, int Booking_id, int seat_id)
        {
            this.id = id;
           this. Booking_id = Booking_id;
            this.seat_id = seat_id;
        }

        public BookingSeat( int Booking_id, int seat_id)
        {
            this.Booking_id = Booking_id;
            this.seat_id = seat_id;
        }
    }
}
