using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASS2database
{
    internal class DatabaseConect
    {
        private static string connectionString = "Data Source=DESKTOP-LM9S8QC\\SQLEXPRESS;Initial Catalog=databaseFurniture123;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error connecting to database: ");
            }
            return connection;
        }
    }
}
