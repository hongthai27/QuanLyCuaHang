using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyCuaHang.DB
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;" +
             "Initial Catalog=QuanLyCuaHang;" +
             "Integrated Security=True;" +
             "Connect Timeout=30;";

        public DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show(
                        $"Lỗi SQL Server:\n{sqlEx.Message}",
                        "Lỗi Truy Vấn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Lỗi kết nối cơ sở dữ liệu:\n{ex.Message}",
                        "Lỗi Hệ Thống",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        public bool ExecuteNonQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show(
                        $"Lỗi SQL Server:\n{sqlEx.Message}",
                        "Lỗi Thực Thi Lệnh",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Lỗi không xác định:\n{ex.Message}",
                        "Lỗi Hệ Thống",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}