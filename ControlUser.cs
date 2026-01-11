using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Muhammadja_far_Kurs_ishi
{
    internal class ControlUser:ConnectDB
    {
        public bool InsertUser(User user)
        {
            int e = 0;
            SqlText = "insert into Users values('" + user.user_name + "','" + user.user_password + "','" + user.fullname + "','" + user.Rol+"')";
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
        public bool UpdateUser(User user)
        {
            int e = 0;
            SqlText = "update Users set user_name='" + user.user_name + "',user_password='" + user.user_password + "', fullname='" + user.fullname + "', Rol='"+ user.Rol+"'  where ID=" + user.id + "";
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
            SqlText = "delete Users where ID=" + id + "";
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
        public DataTable GetdataUser()
        {
            DataTable dt = new DataTable();
            SqlText = "select *from Users";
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
            SqlText = "select *from Users  where user_name like '%" + keyText + "%'or user_password like '%" + keyText + "%'or fullname like '%" + keyText + "%' or Rol like '%"+keyText+"%'";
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
    public class User
    {
        public int id;
        public string user_name;
        public string user_password;
        public string fullname;
        public string Rol;

        public User(int id, string user_name, string user_password, string fullname, string Rol)
        {
            this.id = id;
            this.user_name = user_name;
            this.user_password = user_password;
            this.fullname = fullname;
            this.Rol = Rol;
        }

        public User(string user_name, string user_password, string fullname,string Rol)
        {

            this.user_name = user_name;
            this.user_password = user_password;
            this.fullname = fullname;
            this.Rol = Rol;
        }
    }
}
