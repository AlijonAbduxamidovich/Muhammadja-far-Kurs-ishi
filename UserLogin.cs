using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Muhammadja_far_Kurs_ishi
{
    internal class Userlogin:ConnectDB
    {
        public static string UserName = string.Empty;
        public static string Password = string.Empty;

        public static bool isLogin = false;

        public Userlogin(string userN, string userP)
        {
            userN.Trim();
            userP.Trim();

            if (!isLogin)
            {
                SqlText = "SELECT * FROM Users WHERE user_name = '" + userN + "' AND user_password='" + userP + "';";
                try
                {
                    cmd = new SqlCommand(SqlText, conn);
                    reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        UserName = userN;
                        Password = userP;
                        isLogin = true;

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}
