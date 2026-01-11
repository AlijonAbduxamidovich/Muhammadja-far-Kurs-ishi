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
    internal class ControlSeating:ConnectDB 
    {
        public bool InsertSeating(Seating seating )
        {
            int e = 0;
            SqlText = "insert into Seating values('" + seating.seating_num + "','" + seating.seating_row + "','"+seating.seating_stat+"',"+seating.venue_id+")";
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

        public bool UpdateSeating(Seating seating )
        {
            int e = 0;
            SqlText = "update Seating set seat_num='" + seating.seating_num+ "',seat_row='" + seating.seating_row + "', seat_stat= '"+seating.seating_stat+"',venue_id="+seating.venue_id+"  where ID=" + seating.id + "";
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
            SqlText = "delete Seating where ID=" + id + "";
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

        public DataTable GetdataSeating()
        {
            DataTable dt = new DataTable();
            SqlText = "select Seating.ID,Seating.seat_num ,Seating.seat_row,Seating.seat_stat,Venue.venue_name\r\nfrom Seating  \r\nleft join Venue   on  Seating.venue_id = Venue.ID ";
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

        public DataTable GetdatafreeSeating()
        {
            DataTable dt = new DataTable();
            SqlText = "select Seating.ID,Seating.seat_num ,Seating.seat_row,Seating.seat_stat,Venue.venue_name\r\nfrom Seating  \r\nleft join Venue   on  Seating.venue_id = Venue.ID where seat_stat= 1 ";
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
            SqlText = "select Seating.ID,Seating.seat_num ,Seating.seat_row,Seating.seat_stat,Venue.venue_name\r\nfrom Seating  \r\nleft join Venue   on  Seating.venue_id = Venue.ID \r\n where seat_num like '%" + keyText + "%'or seat_row like '%" + keyText + "%' or seat_stat like '%" + keyText + "%' or venue_id like '" + keyText + "%'";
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

    public class Seating
    {
        public int id;
        public string seating_num;
        public string seating_row;
        public string seating_stat;
        public int venue_id;

        public Seating(int id, string seating_num, string seating_row, string seating_stat, int venue_id)
        {
            this.id = id;
            this.seating_num = seating_num;
            this.seating_row = seating_row;
            this.seating_stat = seating_stat;
            this.venue_id = venue_id;
        }
        public Seating( string seating_num, string seating_row, string seating_stat, int venue_id)
        {
            this.seating_num = seating_num;
            this.seating_row = seating_row;
            this.seating_stat = seating_stat;
            this.venue_id = venue_id;
        }


    }

}
