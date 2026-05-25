using System.Data;
using MySql.Data.MySqlClient;

namespace veritabani.DAL
{
    public class SimulasyonDAL
    {
        public DataTable HepsiniGetir()
        {
            return Veritabani.ProsedurGetir("vr_SimulasyonlarHepsi");
        }

        public bool Ekle(string id, string ad, string kategori, float fiyat, int yas)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",       id),
                new MySqlParameter("ad",       ad),
                new MySqlParameter("kategori", kategori),
                new MySqlParameter("fiyat",    fiyat),
                new MySqlParameter("yas",      yas)
            };
            return Veritabani.ProsedurCalistir("vr_SimulasyonEkle", p);
        }

        public bool Guncelle(string id, string ad, string kategori, float fiyat, int yas)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",       id),
                new MySqlParameter("ad",       ad),
                new MySqlParameter("kategori", kategori),
                new MySqlParameter("fiyat",    fiyat),
                new MySqlParameter("yas",      yas)
            };
            return Veritabani.ProsedurCalistir("vr_SimulasyonGuncelle", p);
        }

        public bool Sil(string id)
        {
            MySqlParameter[] p = { new MySqlParameter("id", id) };
            return Veritabani.ProsedurCalistir("vr_SimulasyonSil", p);
        }

        public DataTable Ara(string filtre)
        {
            MySqlParameter[] p = { new MySqlParameter("filtre", filtre) };
            return Veritabani.ProsedurGetirParametreli("vr_SimulasyonBul", p);
        }
    }
}
