using System;
using System.Data;
using veritabani.DAL;

namespace veritabani.BLL
{
    public class MusteriBLL
    {
        private MusteriDAL dal = new MusteriDAL();

        public DataTable HepsiniGetir()
        {
            return dal.HepsiniGetir();
        }

        public bool Ekle(string ad, string soyad, string tel, string mail, string dogum)
        {
            if (string.IsNullOrWhiteSpace(ad))    throw new Exception("Ad boş olamaz!");
            if (string.IsNullOrWhiteSpace(soyad)) throw new Exception("Soyad boş olamaz!");
            if (string.IsNullOrWhiteSpace(tel))   throw new Exception("Telefon boş olamaz!");
            if (string.IsNullOrWhiteSpace(mail))  throw new Exception("Mail boş olamaz!");
            if (!mail.Contains("@"))              throw new Exception("Geçerli bir mail adresi girin!");

            string id = Guid.NewGuid().ToString();
            return dal.Ekle(id, ad.Trim(), soyad.Trim(), tel.Trim(), mail.Trim(), dogum);
        }

        public bool Guncelle(string id, string ad, string soyad, string tel, string mail, string dogum)
        {
            if (string.IsNullOrWhiteSpace(id))    throw new Exception("Müşteri seçilmedi!");
            if (string.IsNullOrWhiteSpace(ad))    throw new Exception("Ad boş olamaz!");
            if (string.IsNullOrWhiteSpace(soyad)) throw new Exception("Soyad boş olamaz!");
            if (!mail.Contains("@"))              throw new Exception("Geçerli bir mail adresi girin!");

            return dal.Guncelle(id, ad.Trim(), soyad.Trim(), tel.Trim(), mail.Trim(), dogum);
        }

        public bool Sil(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Müşteri seçilmedi!");
            return dal.Sil(id);
        }

        public DataTable Ara(string filtre)
        {
            if (string.IsNullOrWhiteSpace(filtre)) return dal.HepsiniGetir();
            return dal.Ara(filtre.Trim());
        }

        public DataTable SeanslarGetir(string musteriId)
        {
            return dal.SeanslarGetir(musteriId);
        }

        public DataTable BakiyeGetir(string musteriId)
        {
            return dal.BakiyeGetir(musteriId);
        }
    }
}
