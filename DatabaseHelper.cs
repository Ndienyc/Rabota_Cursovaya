using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace CyberClubV2
{
    /// <summary>
    /// Помощник для работы с базами Access.
    /// Здесь хранятся строки подключения и общие методы выполнения запросов.
    /// </summary>
    public static class DatabaseHelper
    {
        // База пользователей: логины, пароли, роли.
        private static readonly string AuthCS =
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.Combine(AppContext.BaseDirectory, "AuthDB.accdb")};";

        // Основная база клуба: компьютеры, зоны, бронирования, платежи.
        private static readonly string MainCS =
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.Combine(AppContext.BaseDirectory, "ClubDB.accdb")};";

        public static OleDbConnection GetAuthConnection() => new OleDbConnection(AuthCS);
        public static OleDbConnection GetMainConnection() => new OleDbConnection(MainCS);

        /// <summary>
        /// Выполняет SELECT-запрос, написанный прямо в C#.
        /// </summary>
        public static DataTable ExecuteQuery(
            OleDbConnection conn, string sql, params OleDbParameter[] parameters)
        {
            DataTable result = new DataTable();

            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();

            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    adapter.Fill(result);
            }

            if (!wasOpen) conn.Close();
            return result;
        }

        /// <summary>
        /// Выполняет INSERT, UPDATE или DELETE.
        /// </summary>
        public static int ExecuteNonQuery(
            OleDbConnection conn, string sql, params OleDbParameter[] parameters)
        {
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();

            int rowsAffected;

            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                rowsAffected = cmd.ExecuteNonQuery();
            }

            if (!wasOpen) conn.Close();
            return rowsAffected;
        }

        /// <summary>
        /// Выполняет запрос и возвращает одно значение: COUNT, SUM, AVG и т.д.
        /// </summary>
        public static object ExecuteScalar(
            OleDbConnection conn, string sql, params OleDbParameter[] parameters)
        {
            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();

            object value;

            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                value = cmd.ExecuteScalar();
            }

            if (!wasOpen) conn.Close();
            return value;
        }

        /// <summary>
        /// Выполняет сохранённый запрос Access по имени и возвращает таблицу.
        /// Например: qryAdminComputersWithZones.
        /// </summary>
        public static DataTable ExecuteQueryByName(
            OleDbConnection conn, string queryName, params OleDbParameter[] parameters)
        {
            DataTable result = new DataTable();

            bool wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) conn.Open();

            using (OleDbCommand cmd = new OleDbCommand(queryName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    adapter.Fill(result);
            }

            if (!wasOpen) conn.Close();
            return result;
        }
    }
}
