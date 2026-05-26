using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Demo_exam
{
    class dataBase
    {
        SqlConnection sqlconnection = new SqlConnection(@"Data Source=172.19.235.170;Initial Catalog=Karpuhina;User ID=stud;Password=1234");

        public void openConnection()
        {
            if(sqlconnection.State == System.Data.ConnectionState.Closed)
            {
                sqlconnection.Open();
            }
        }

        public void closeConnection()
        {
            if (sqlconnection.State == System.Data.ConnectionState.Open)
            {
                sqlconnection.Close();
            }
        }

        public SqlConnection getConnection()
        {
            return sqlconnection;
        }
    }
}
