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
    internal class ControlCustomer:ConnectDB 
    {
        public bool InsertCustomer(Customer customer)
        {
            int e = 0;
            SqlText = "insert into Customer values('"+customer.customer_name+"','"+customer.customer_phone+"','"+customer.customer_address+"')";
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

        public bool UpdateCustomer(Customer customer)
        {
            int e = 0;
            SqlText = "update Customer set customer_name='" + customer.customer_name + "',customer_phone='" +customer.customer_phone+ "', customer_addr='"+customer.customer_address +"'  where ID=" +customer.id + "";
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
            SqlText = "delete Customer where ID=" + id + "";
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

        public DataTable GetdataCustomer()
        {
            DataTable dt = new DataTable();
            SqlText = "select *from Customer";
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
            SqlText = "select *from Customer  where customer_name like '%" + keyText + "%'or customer_phone like '%" + keyText + "%'or customer_addr like '%" + keyText + "%'";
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

    public class Customer
    {
        public int id;
        public string customer_name;
        public string customer_phone;
        public string customer_address;

        public Customer(int id, string customer_name, string customer_phone, string customer_address)
        {
            this.id = id;
            this.customer_name = customer_name;
            this.customer_phone = customer_phone;
            this.customer_address = customer_address;
        }

        public Customer( string customer_name, string customer_phone, string customer_address)
        {
           
            this.customer_name = customer_name;
            this.customer_phone = customer_phone;
            this.customer_address = customer_address;
        }
    }
}
