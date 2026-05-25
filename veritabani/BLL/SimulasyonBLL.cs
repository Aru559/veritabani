using System;
using System.Data;
using veritabani.DAL;

namespace veritabani.BLL
{
    public class SimulasyonBLL
    {
        private SimulasyonDAL dal = new SimulasyonDAL();

        public DataTable HepsiniGetir()
        {
            return dal.HepsiniGetir();
        }

        public bool Ekle(string ad, string kategori, string fiyatStr, string yasStr)
        {
            if (string.IsNullOrWhiteSpace(ad))       throw new Exception("Simülasyon adı boş olamaz!");
            if (string.IsNullOrWhiteSpace(kategori)) throw new Exception("Kategori boş olamaz!");

            if (!float.TryParse(fiyatStr, out float fiyat) || fiyat <= 0)
                throw new Exception("Geçerli bir fiyat girin!");

            if (!int.TryParse(yasStr, out int yas) || yas < 0)
                throw new Exception("Geçerli bir yaş sınırı girin!");

            string id = Guid.NewGuid().ToString();
            return dal.Ekle(id, ad.Trim(), kategori.Trim(), fiyat, yas);
        }

        public bool Guncelle(string id, string ad, string kategori, string fiyatStr, string yasStr)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Simülasyon seçilmedi!");
            if (!float.TryParse(fiyatStr, out float fiyat)) throw new Exception("Geçerli bir fiyat girin!");
            if (!int.TryParse(yasStr, out int yas))         throw new Exception("Geçerli bir yaş girin!");

            return dal.Guncelle(id, ad.Trim(), kategori.Trim(), fiyat, yas);
        }

        public bool Sil(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Simülasyon seçilmedi!");
            return dal.Sil(id);
        }

        public DataTable Ara(string filtre)
        {
            return dal.Ara(filtre);
        }
    }
}
