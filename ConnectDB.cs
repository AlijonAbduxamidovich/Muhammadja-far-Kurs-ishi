using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Muhammadja_far_Kurs_ishi
{
    internal class ConnectDB
    {
        protected SqlConnection conn;
        protected SqlCommand cmd;
        protected SqlDataReader reader;
        protected SqlDataAdapter adapter;
        protected string SqlText;

        public ConnectDB()
        {
            string connectString = "Server=DESKTOP-P4PGV1S\\SQLEXPRESS;Database=Theatre;Trusted_Connection=True";
            try
            {
                this.conn = new SqlConnection(connectString);
                this.conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        ~ConnectDB()
        {
            this.conn = null;
        }
    }
}
