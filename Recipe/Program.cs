using System;
using System.Collections.Generic;

namespace Recipe
{
    class YemekTarifi
    {
        string yemekAdi;
        int porsiyonSayisi;
        List<string> malzemeler;
        string[] kategoriler;

        //Constructor
        public YemekTarifi(string yemekAdi, int porsiyonSayisi)
        {
            this.yemekAdi = yemekAdi;
            this.porsiyonSayisi = porsiyonSayisi;
            malzemeler = new List<string>();
            kategoriler = new string[3];
        }

        public void MalzemeEkle(string malzemeAdi)
        {
            malzemeler.Add(malzemeAdi);
            Console.WriteLine($"'{malzemeAdi}' malzemesi eklendi.");
        }

        public void KategoriEkle(int index, string kategoriAdi)
        {
            if(index < 0 || index > 2)
            {
                Console.WriteLine("Geçersiz kategori yeri!(0-2) arası olmalı");
            }

            else
            {
                kategoriler[index] = kategoriAdi;
                Console.WriteLine($"'{kategoriAdi}' kategorisi {index}. pozisyona eklendi.");
            }
        }
         public void TarifiYazdir()
        {
            Console.WriteLine("----Yemek Tarifi----");
            Console.WriteLine($"Yemek Adı: {yemekAdi}");
            Console.WriteLine($"Porsiyon Sayısı: {porsiyonSayisi}");
            Console.WriteLine("\nKategoriler:");
            foreach (var kategori in kategoriler)
            {
                if(!string.IsNullOrEmpty(kategori))
                    Console.WriteLine($"- {kategori}");
            }

            Console.WriteLine("\nMalzemeler:");
            foreach(var malzeme in malzemeler)
            {
                Console.WriteLine($"- {malzeme}");
            }
            Console.WriteLine("---------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            YemekTarifi tarif1 = new YemekTarifi("Karnıyarık", 4);
            tarif1.KategoriEkle(0, "Ana Yemek");
            tarif1.KategoriEkle(1, "Türk Mutfağı");
            tarif1.MalzemeEkle("4 adet patlıcan");
            tarif1.MalzemeEkle("1 adet soğan");
            tarif1.MalzemeEkle("2 domates");
            tarif1.MalzemeEkle("2 yemek kaşığı sıvı yağ");
            tarif1.MalzemeEkle("300 gram kıyma");
            tarif1.MalzemeEkle("Tuz, karabiber");
            tarif1.TarifiYazdir();

            YemekTarifi tarif2 = new YemekTarifi("Sütlaç", 8);
            tarif2.KategoriEkle(0, "Tatlı");
            tarif2.KategoriEkle(1, "Türk Mutfağı");
            tarif2.KategoriEkle(2, "Vejetaryen");
            tarif2.KategoriEkle(5, "Geçersiz");
            tarif2.MalzemeEkle("1 litre süt");
            tarif2.MalzemeEkle("1 su bardağı pirinç");
            tarif2.MalzemeEkle("1 su bardağı toz şeker");
            tarif2.MalzemeEkle("1 paket vanilin");
            tarif2.TarifiYazdir();

            Console.WriteLine("\nProgram tamamlandı.Çıkmak için bir tuşa basın!");
            Console.ReadKey();
        }
    }
}