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
    internal class ControlPricing:ConnectDB 
    {
        public bool InsertPricing(Pricing pricing )
        {
            int e = 0;
            SqlText = "insert into Price values("+pricing.price_cat  + ",'"+pricing.price_amount+","+pricing.id+"')";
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

        public bool UpdatePricing(Pricing pricing)
        {
            int e = 0;
            SqlText = "update Price set price_cat='" + pricing.price_cat + "',price_amount='" + pricing.price_amount + "' where ID=" +pricing.id + "";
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
            SqlText = "delete Price where ID=" + id + "";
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

        public DataTable GetdataPrice()
        {
            DataTable dt = new DataTable();
            SqlText = "select *from Price ";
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
            SqlText = "select *from Price where price_cat like '%" + keyText + "%'or price_amount like '%" + keyText + "%'";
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

    public class Pricing
    {
        public int id;
        public string price_cat;
        public string price_amount;

        public Pricing(int id, string price_cat, string price_amount)
        {
            this.id = id;
            this.price_cat = price_cat;
            this.price_amount = price_amount;
        }

        public Pricing( string price_cat, string price_amount)
        {
           
            this.price_cat = price_cat;
            this.price_amount = price_amount;
        }
    }
}
