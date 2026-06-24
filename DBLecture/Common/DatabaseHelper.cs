using Microsoft.Data.SqlClient;
using System.Data;

namespace DBLecture.Common
{
    /// <summary>
    /// データベース操作を行うヘルパークラス
    /// </summary>
    internal class DatabaseHelper
    {
        private readonly string _connectionString;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DatabaseHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// データベース接続を開く
        /// </summary>
        public SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// SQLクエリを実行し、結果をDataTableで返す
        /// </summary>
        public DataTable ExecuteQuery(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                var dataTable = new DataTable();
                dataTable.Load(reader);
                return dataTable;
            }
        }

        /// <summary>
        /// INSERT、UPDATE、DELETEなどを実行
        /// </summary>
        public int ExecuteNonQuery(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                return command.ExecuteNonQuery();
            }
        }
    }
}