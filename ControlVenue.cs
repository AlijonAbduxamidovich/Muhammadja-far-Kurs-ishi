using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Muhammadja_far_Kurs_ishi
{
    internal class ControlVenue:ConnectDB
    {
        public bool InsertVenue(Venue venue)
        {
            int e = 0;
            SqlText = "insert into Venue values('" + venue.venue_name + "','" + venue.venue_address + "','" + venue.seating_cap + "')";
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
        public bool UpdateVenue(Venue venue)
        {
            int e = 0;
            SqlText = "update Venue set venue_name='" + venue.venue_name + "',venue_addr='" + venue.venue_address + "',seating-cap ='" + venue.seating_cap + "'  where ID=" + venue.id + "";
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
            SqlText = "delete Venue where ID=" + id + "";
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
        public DataTable GetdataVenue()
        {
            DataTable dt = new DataTable();
            SqlText = "select *from Venue";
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
            SqlText = "select *from Venue  where venue_name like '%" + keyText + "%'or venue_addr like '%" + keyText + "%'";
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
    public class Venue
    {
        public int id;
        public string venue_name;
        public string seating_cap;
        public string venue_address;

        public Venue(int id, string venue_name, string venue_address, string seating_cap)
        {
            this.id = id;
            this.venue_name = venue_name;
            this.venue_address = venue_address;
            this.seating_cap = seating_cap;
        }

        public Venue(string venue_name, string venue_address, string seating_cap)
        {

            this.venue_name = venue_name;
            this.venue_address = venue_address;
            this.seating_cap = seating_cap;
        }
    }
}
