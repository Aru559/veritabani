using System.Data;
using MySql.Data.MySqlClient;

namespace veritabani.DAL
{
    public class DonanimDAL
    {
        public DataTable HepsiniGetir()
        {
            return Veritabani.ProsedurGetir("vr_DonanimlarHepsi");
        }

        public bool Ekle(string id, string model, string seriNo, string durum)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",     id),
                new MySqlParameter("model",  model),
                new MySqlParameter("serino", seriNo),
                new MySqlParameter("durum",  durum)
            };
            return Veritabani.ProsedurCalistir("vr_DonanimEkle", p);
        }

        public bool Guncelle(string id, string model, string seriNo, string durum)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",     id),
                new MySqlParameter("model",  model),
                new MySqlParameter("serino", seriNo),
                new MySqlParameter("durum",  durum)
            };
            return Veritabani.ProsedurCalistir("vr_DonanimGuncelle", p);
        }

        public bool Sil(string id)
        {
            MySqlParameter[] p = { new MySqlParameter("id", id) };
            return Veritabani.ProsedurCalistir("vr_DonanimSil", p);
        }
    }
}
