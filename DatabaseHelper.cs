using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace CyberClub
{
    public static class DatabaseHelper
    {
        private static readonly string AuthCS =
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.Combine(AppContext.BaseDirectory, "AuthDB.accdb")};";

        private static readonly string MainCS =
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.Combine(AppContext.BaseDirectory, "ClubDB.accdb")};";

        public static OleDbConnection GetAuthConnection() => new OleDbConnection(AuthCS);
        public static OleDbConnection GetMainConnection() => new OleDbConnection(MainCS);

        public static DataTable ExecuteQuery(OleDbConnection conn, string sql, params OleDbParameter[] pars)
        {
            DataTable table = new DataTable();
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    adapter.Fill(table);
            }
            if (!wasOpen) conn.Close();
            return table;
        }

        public static int ExecuteNonQuery(OleDbConnection conn, string sql, params OleDbParameter[] pars)
        {
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();
            int result;
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                result = cmd.ExecuteNonQuery();
            }
            if (!wasOpen) conn.Close();
            return result;
        }

        public static object ExecuteScalar(OleDbConnection conn, string sql, params OleDbParameter[] pars)
        {
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();
            object result;
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                result = cmd.ExecuteScalar();
            }
            if (!wasOpen) conn.Close();
            return result;
        }

        public static DataTable ExecuteQueryByName(OleDbConnection conn, string queryName, params OleDbParameter[] pars)
        {
            DataTable table = new DataTable();
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();
            using (OleDbCommand cmd = new OleDbCommand(queryName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (pars != null) cmd.Parameters.AddRange(pars);
                using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    adapter.Fill(table);
            }
            if (!wasOpen) conn.Close();
            return table;
        }
    }
}
