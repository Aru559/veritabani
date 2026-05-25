using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace veritabani
{
    public static class Veritabani
    {
        private static string connectionString =
    "Server=localhost;Port=3306;Database=vr_merkezi;Uid=root;Pwd=650449;CharSet=utf8;";

        public static DataTable ProsedurGetir(string prosedurAdi)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(prosedurAdi, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool ProsedurCalistir(string prosedurAdi, MySqlParameter[] parametreler)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(prosedurAdi, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parametreler != null)
                            cmd.Parameters.AddRange(parametreler);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);





                return false;
            }
        }

        public static DataTable ProsedurGetirParametreli(string prosedurAdi, MySqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(prosedurAdi, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parametreler != null)
                            cmd.Parameters.AddRange(parametreler);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool BaglantiTest()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
