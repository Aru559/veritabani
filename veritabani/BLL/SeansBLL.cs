using System;
using System.Data;
using veritabani.DAL;

namespace veritabani.BLL
{
    public class SeansBLL
    {
        private SeansDAL dal = new SeansDAL();

        public DataTable HepsiniGetir()
        {
            return dal.HepsiniGetir();
        }

        public bool Ekle(string musteriId, string donanimId, string simulasyonId,
                         string tarih, string sureStr, string tutarStr)
        {
            if (string.IsNullOrWhiteSpace(musteriId))    throw new Exception("Müşteri seçilmedi!");
            if (string.IsNullOrWhiteSpace(donanimId))    throw new Exception("Donanım seçilmedi!");
            if (string.IsNullOrWhiteSpace(simulasyonId)) throw new Exception("Simülasyon seçilmedi!");

            if (!int.TryParse(sureStr, out int sure) || sure <= 0)
                throw new Exception("Geçerli bir süre girin (dakika)!");

            if (!float.TryParse(tutarStr, out float tutar) || tutar <= 0)
                throw new Exception("Geçerli bir tutar girin!");

            string id = Guid.NewGuid().ToString();
            return dal.Ekle(id, musteriId, donanimId, simulasyonId, tarih, sure, tutar);
        }

        public bool Guncelle(string sid, string musteriId, string donanimId, string simulasyonId,
                             string tarih, string sureStr, string tutarStr)
        {
            if (string.IsNullOrWhiteSpace(sid)) throw new Exception("Seans seçilmedi!");
            if (!int.TryParse(sureStr, out int sure))   throw new Exception("Geçerli bir süre girin!");
            if (!float.TryParse(tutarStr, out float tutar)) throw new Exception("Geçerli bir tutar girin!");

            return dal.Guncelle(sid, musteriId, donanimId, simulasyonId, tarih, sure, tutar);
        }

        public bool Sil(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Seans seçilmedi!");
            return dal.Sil(id);
        }

        public DataTable ToplamGetir()
        {
            return dal.ToplamGetir();
        }
    }
}
