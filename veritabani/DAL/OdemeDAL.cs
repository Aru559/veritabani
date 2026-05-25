using System.Data;
using MySql.Data.MySqlClient;

namespace veritabani.DAL
{
    public class OdemeDAL
    {
        public DataTable HepsiniGetir()
        {
            return Veritabani.ProsedurGetir("vr_OdemeDetay");
        }

        public bool Ekle(string oid, string sid, string tarih, float tutar, string tur, string aciklama)
        {
            MySqlParameter[] p = {
                new MySqlParameter("oid",      oid),
                new MySqlParameter("sid",      sid),
                new MySqlParameter("tarih",    tarih),
                new MySqlParameter("tutar",    tutar),
                new MySqlParameter("tur",      tur),
                new MySqlParameter("aciklama", aciklama)
            };
            return Veritabani.ProsedurCalistir("vr_OdemeEkle", p);
        }

        public bool Guncelle(string oid, string sid, string tarih, float tutar, string tur, string aciklama)
        {
            MySqlParameter[] p = {
                new MySqlParameter("oid",      oid),
                new MySqlParameter("sid",      sid),
                new MySqlParameter("tarih",    tarih),
                new MySqlParameter("tutar",    tutar),
                new MySqlParameter("tur",      tur),
                new MySqlParameter("aciklama", aciklama)
            };
            return Veritabani.ProsedurCalistir("vr_OdemeGuncelle", p);
        }

        public bool Sil(string oid)
        {
            MySqlParameter[] p = { new MySqlParameter("oid", oid) };
            return Veritabani.ProsedurCalistir("vr_OdemeSil", p);
        }

        public DataTable ToplamGetir()
        {
            return Veritabani.ProsedurGetir("vr_OdemelerToplam");
        }
    }
}
