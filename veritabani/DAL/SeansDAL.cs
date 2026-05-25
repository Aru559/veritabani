using System.Data;
using MySql.Data.MySqlClient;

namespace veritabani.DAL
{
    public class SeansDAL
    {
        public DataTable HepsiniGetir()
        {
            return Veritabani.ProsedurGetir("vr_SeansDetay");
        }

        public bool Ekle(string sid, string mid, string did, string simid, string tarih, int sure, float tutar)
        {
            MySqlParameter[] p = {
                new MySqlParameter("sid",   sid),
                new MySqlParameter("mid",   mid),
                new MySqlParameter("did",   did),
                new MySqlParameter("simid", simid),
                new MySqlParameter("tarih", tarih),
                new MySqlParameter("sure",  sure),
                new MySqlParameter("tutar", tutar)
            };
            return Veritabani.ProsedurCalistir("vr_SeansEkle", p);
        }

        public bool Guncelle(string sid, string mid, string did, string simid, string tarih, int sure, float tutar)
        {
            MySqlParameter[] p = {
                new MySqlParameter("sid",   sid),
                new MySqlParameter("mid",   mid),
                new MySqlParameter("did",   did),
                new MySqlParameter("simid", simid),
                new MySqlParameter("tarih", tarih),
                new MySqlParameter("sure",  sure),
                new MySqlParameter("tutar", tutar)
            };
            return Veritabani.ProsedurCalistir("vr_SeansGuncelle", p);
        }

        public bool Sil(string id)
        {
            MySqlParameter[] p = { new MySqlParameter("id", id) };
            return Veritabani.ProsedurCalistir("vr_SeansSil", p);
        }

        public DataTable ToplamGetir()
        {
            return Veritabani.ProsedurGetir("vr_SeanslarToplam");
        }
    }
}
