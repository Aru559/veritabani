using System.Data;
using MySql.Data.MySqlClient;

namespace veritabani.DAL
{
    public class MusteriDAL
    {
        public DataTable HepsiniGetir()
        {
            return Veritabani.ProsedurGetir("vr_MusterilerHepsi");
        }
        public bool Ekle(string id, string ad, string soyad, string tel, string mail, string dogum)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",    id),
                new MySqlParameter("ad",    ad),
                new MySqlParameter("soy",   soyad),
                new MySqlParameter("tel",   tel),
                new MySqlParameter("mail",  mail),
                new MySqlParameter("dogum", dogum)
            };
            return Veritabani.ProsedurCalistir("vr_MusteriEkle", p);
        }
        public bool Guncelle(string id, string ad, string soyad, string tel, string mail, string dogum)
        {
            MySqlParameter[] p = {
                new MySqlParameter("id",    id),
                new MySqlParameter("ad",    ad),
                new MySqlParameter("soy",   soyad),
                new MySqlParameter("tel",   tel),
                new MySqlParameter("mail",  mail),
                new MySqlParameter("dogum", dogum)
            };
            return Veritabani.ProsedurCalistir("vr_MusteriGuncelle", p);
        }
        public bool Sil(string id)
        {
            MySqlParameter[] p = { new MySqlParameter("id", id) };
            return Veritabani.ProsedurCalistir("vr_MusteriSil", p);
        }

        public DataTable Ara(string filtre)
        {
            MySqlParameter[] p = { new MySqlParameter("filtre", filtre) };
            return Veritabani.ProsedurGetirParametreli("vr_MusteriBul", p);
        }
        public DataTable SeanslarGetir(string musteriId)
        {
            MySqlParameter[] p = { new MySqlParameter("id", musteriId) };
            return Veritabani.ProsedurGetirParametreli("vr_MusteriSeanslar", p);
        }
        public DataTable BakiyeGetir(string musteriId)
        {
            MySqlParameter[] p = { new MySqlParameter("id", musteriId) };
            return Veritabani.ProsedurGetirParametreli("vr_MusteriBakiye", p);
        }
    }
}
