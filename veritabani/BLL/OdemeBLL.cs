using System;
using System.Data;
using veritabani.DAL;

namespace veritabani.BLL
{
    public class OdemeBLL
    {
        private OdemeDAL dal = new OdemeDAL();

        public DataTable HepsiniGetir()
        {
            return dal.HepsiniGetir();
        }

        public bool Ekle(string seansId, string tarih, string tutarStr, string tur, string aciklama)
        {
            if (string.IsNullOrWhiteSpace(seansId)) throw new Exception("Seans seçilmedi!");
            if (string.IsNullOrWhiteSpace(tur))     throw new Exception("Ödeme türü seçilmedi!");

            if (!float.TryParse(tutarStr, out float tutar) || tutar <= 0)
                throw new Exception("Geçerli bir tutar girin!");

            string id = Guid.NewGuid().ToString();
            return dal.Ekle(id, seansId, tarih, tutar, tur, aciklama ?? "");
        }

        public bool Guncelle(string oid, string seansId, string tarih, string tutarStr, string tur, string aciklama)
        {
            if (string.IsNullOrWhiteSpace(oid)) throw new Exception("Ödeme seçilmedi!");
            if (!float.TryParse(tutarStr, out float tutar)) throw new Exception("Geçerli bir tutar girin!");

            return dal.Guncelle(oid, seansId, tarih, tutar, tur, aciklama ?? "");
        }

        public bool Sil(string oid)
        {
            if (string.IsNullOrWhiteSpace(oid)) throw new Exception("Ödeme seçilmedi!");
            return dal.Sil(oid);
        }

        public DataTable ToplamGetir()
        {
            return dal.ToplamGetir();
        }
    }
}
