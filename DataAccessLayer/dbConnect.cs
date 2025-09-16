using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using ValueObject;

namespace DataAccessLayer
{
    public class dbConnect
    {
        private SqlConnection conn;
        public dbConnect()
        {
            conn = new SqlConnection("Server=LAPTOP-I7P19T7O;Database=DoAn1QLCHXeDapDien;Trusted_Connection=True;Encrypt=False;");
        }
        public DataTable GetData(string strSQL) //select
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(strSQL, conn);
            if (conn.State != ConnectionState.Open)
                conn.Open();
            da.Fill(dt);
            if (conn.State != ConnectionState.Closed)
                conn.Close();
            return dt;
        }
        public DataTable GetData(string procName, SqlParameter[] para)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = procName;
            cmd.CommandType = CommandType.StoredProcedure;
            if (para != null)
                cmd.Parameters.AddRange(para);
            cmd.Connection = conn;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            if (conn.State != ConnectionState.Open)
                conn.Open();
            da.Fill(dt);
            if (conn.State != ConnectionState.Closed)
                conn.Close();
            return dt;
        }
        public int ExecuteSQL(string strSQL)
        {
            SqlCommand cmd = new SqlCommand(strSQL, conn);
            if (conn.State != ConnectionState.Open)
                conn.Open();
            int row = cmd.ExecuteNonQuery();
            if (conn.State != ConnectionState.Closed)
                conn.Close();
            return row;
        }
        public int ExecuteSQL(string procName, SqlParameter[] para)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = procName;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            if (para != null)
                cmd.Parameters.AddRange(para);
            if (conn.State != ConnectionState.Open)
                conn.Open();
            int rows = cmd.ExecuteNonQuery();
            if (conn.State != ConnectionState.Closed)
                conn.Close();
            return rows;
        }

        public void Disconnect()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
                conn = null;
            }
        }

        public static TaiKhoan CheckLoginVO(TaiKhoan taiKhoan)
        {
            TaiKhoan user = null;
            SqlConnection conn = new SqlConnection("Server=LAPTOP-I7P19T7O;Database=DoAn1QLCHXeDapDien;Trusted_Connection=True;Encrypt=False;");
            if (conn.State != ConnectionState.Open)
                conn.Open();
            SqlCommand cmd = new SqlCommand("SelectTaiKhoan", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TenTaiKhoan", taiKhoan.TenTaiKhoan);
            cmd.Parameters.AddWithValue("@MatKhau", taiKhoan.MatKhau);

            cmd.Connection = conn;
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    user = new TaiKhoan();
                    user.TenTaiKhoan = reader.GetString(0);
                    user.Quyen = reader.GetString(2); // Giả sử quyền được lưu trữ ở cột thứ hai trong cơ sở dữ liệu
                    return user;
                }
                reader.Close();
                if (conn.State != ConnectionState.Closed)
                    conn.Close();
            }
            else
                return null;

            return user;
        }

        public static bool CheckKey(string sql)
        {
            SqlConnection conn = new SqlConnection("Server=LAPTOP-I7P19T7O;Database=DoAn1QLCHXeDapDien;Trusted_Connection=True;Encrypt=False;");
            SqlDataAdapter dap = new SqlDataAdapter(sql, conn);
            DataTable table = new DataTable();
            dap.Fill(table);
            if (table.Rows.Count > 0)
                return true;
            else return false;
        }
    }
}
