using System;
using System.Data;
using veritabani.DAL;

namespace veritabani.BLL
{
    public class DonanimBLL
    {
        private DonanimDAL dal = new DonanimDAL();

        public DataTable HepsiniGetir()
        {
            return dal.HepsiniGetir();
        }

        public bool Ekle(string model, string seriNo, string durum)
        {
            if (string.IsNullOrWhiteSpace(model))  throw new Exception("Model adı boş olamaz!");
            if (string.IsNullOrWhiteSpace(seriNo)) throw new Exception("Seri No boş olamaz!");
            if (string.IsNullOrWhiteSpace(durum))  throw new Exception("Durum seçilmedi!");

            string id = Guid.NewGuid().ToString();
            return dal.Ekle(id, model.Trim(), seriNo.Trim(), durum);
        }

        public bool Guncelle(string id, string model, string seriNo, string durum)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Donanım seçilmedi!");
            return dal.Guncelle(id, model.Trim(), seriNo.Trim(), durum);
        }

        public bool Sil(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new Exception("Donanım seçilmedi!");
            return dal.Sil(id);
        }
    }
}
