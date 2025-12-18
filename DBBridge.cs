using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fahrtenbuch
{
    class DBBridge : IDisposable
    {
        private string connectionString;
        private string cmdString = "";
        private OleDbConnection con;
        private string errorStr;



        public string CmdString { get => cmdString; set => cmdString = value; }
        public string ConnectionString { get => connectionString; set => connectionString = value; }
        public string ErrorStr { get => errorStr; }

        public DBBridge()
        {
            connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=../../Ueb_ITC-GmbH.accdb";
            cmdString = "SELECT * FROM Fahrten";
            con = null;
            this.DBConnection();

        }
        public DBBridge(string connectionString)
        {
            this.connectionString = connectionString;
            con = null;
            this.DBConnection();

        }
        public DBBridge(string connectionString, string cmdString)
        {
            this.connectionString = connectionString;
            this.cmdString = cmdString;
            con = null;
            this.DBConnection();
        }


        public void DBConnection()
        {
            try
            {
                con = new OleDbConnection(connectionString);
                //cmd = new OleDbCommand(cmdString, con);
                con.Open();

            }
            catch (Exception e)
            {
                errorStr = "Datenbankverbindungsfehler " + e.Message;
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }




        public OleDbDataReader DBQuery(string sqlString)
        {
            OleDbCommand cmd;
            //OdbcParameter param;
            OleDbDataReader reader = null;

            cmd = new OleDbCommand(sqlString, con);

            try
            {
                reader = cmd.ExecuteReader();

            }
            catch (Exception e)
            {
                errorStr = "DBQuery: " + e.Message;
            }

            return reader;
        }


        public void DBNonQuery(string sqlString)
        {
            OleDbCommand cmd;
            cmd = new OleDbCommand(sqlString, con);

            try
            {
                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                errorStr = "DBQuery: " + e.Message;
            }
        }


        public void Dispose()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}
