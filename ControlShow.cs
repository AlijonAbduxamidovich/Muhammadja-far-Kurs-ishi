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
    internal class ControlShow:ConnectDB
    {
        public bool InsertShow(Show show)
        {
            int e = 0;
            SqlText = "insert into Show values('"+show.name+"','"+show.desc+"','"+show.time+"','"+show.date+"',"+show.Venue_id+");";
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

        public bool UpdateShow(Show show)
        {
            int e = 0;
            SqlText = "update Show set show_name='"+show.name+"',show_desc='"+show.desc+"',show_time='"+show.time+"',show_date='"+show.date+"',venue_id='"+show.Venue_id+"' where ID="+show.id+"";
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
            SqlText = "delete Show where ID=" + id + "";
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

        public DataTable GetdataShow()
        {
            DataTable dt = new DataTable();
            SqlText = "select Show.show_name ,Show.show_desc,Show.show_time,Show.show_date,Venue.venue_name ,Show.ID \r\nfrom Show \r\nleft join Venue on  Show.venue_id = Venue.ID ";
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
            SqlText = "select Show.show_name ,Show.show_desc,Show.show_time,Show.show_date,Venue.venue_name ,Show.ID \r\nfrom Show \r\nleft join Venue on  Show.venue_id = Venue.ID  where show_name like '%" + keyText + "%' or show_desc like '%" + keyText + "%' or show_time like '%" + keyText + "%' or show_date like '%" + keyText + "%' or venue_name like '%" + keyText + "%'";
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
    public class Show
    {
        public int id;
        public string name;
        public string desc;
        public string time;
        public DateTime date;
        public int Venue_id;

        public Show(int id, string name, string desc, string time, DateTime date, int venue_id)
        {
            this.id = id;
            this.name = name;
            this.desc = desc;
            this.time = time;
            this.date = date;
            Venue_id = venue_id;
        }

        public Show(string name, string desc, string time, DateTime date, int venue_id)
        {
          
            this.name = name;
            this.desc = desc;
            this.time = time;
            this.date = date;
            Venue_id = venue_id;
        }
    }
}
