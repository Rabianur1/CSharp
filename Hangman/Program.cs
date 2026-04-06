using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hangman
{   //Sabitler
    public static class OyunSabitleri
    {
        public const int MaksimumHak = 6;
        public const char GizliKarakter = '_';
        public static readonly string[] KelimeHavuzu = {"YAZILIM", "PROGRAMLAMA", "MÜHENDİS", "BİLGİSAYAR", "NESNE"};
        
        //Mesajlar
        public const string HataBosGiris = "Hata: Giriş boş olamaz!";
        public const string HataTekKarakter = "Hata: Lütfen sadece tek bir harf giriniz!";
        public const string HataHarfDegil = "Hata: Giriş sadece harf içermelidir (Rakam veya sembol giremezsiniz)!";
        public const string HataTekrar = "Uyarı: Bu harfi daha önce tahmin ettiniz, lütfen farklı bir harf deneyin.";
        public const string KazanmaMesaji = "TEBRİKLER! Kelimeyi doğru bildiniz.";
        public const string KaybetmeMesaji = "Kaybettiniz! Deneme hakkınız bitti.";
    }

    //Kelime Yönetimi
    public class KelimeYoneticisi
    {
        private readonly string _gizliKelime;
        public KelimeYoneticisi()
        {
            Random rnd = new Random();  //Rastgele bir kelime seçer
            int index = rnd.Next(OyunSabitleri.KelimeHavuzu.Length);
            _gizliKelime = OyunSabitleri.KelimeHavuzu[index].ToUpper(System.Globalization.CultureInfo.CurrentCulture);
        }

        public string KelimeyiGetir()
        {
            return _gizliKelime;
        }

        public bool HarfKelimedeVarMi(char harf)  //Girilen harfin kelime içinde olup olmadığını kontrol eder
        {
            return _gizliKelime.Contains(harf);
        }

        //Kelimenin o anki maskelenmiş halini (Örn: A _ B _ C _) oluşturur
        public string MaskeliKelimeyiOlustur(HashSet<char> tahminEdilenHarfler)
        {
            StringBuilder goruntu = new StringBuilder();
            foreach (char c in _gizliKelime)
            {
                if (tahminEdilenHarfler.Contains(c))  //Eğer harf tahmin edildiyse göster, edilmediyse gizli karakter koy
                {
                    goruntu.Append(c + " ");
                }
                else
                {
                    goruntu.Append(OyunSabitleri.GizliKarakter + " ");
                }
            }
            return goruntu.ToString().Trim();
        }

        //Tüm harfler açıldı mı kontrol eder
        public bool KelimeTamamlandiMi(HashSet<char> tahminEdilenHarfler)
        {
            foreach (char c in _gizliKelime)
            {
                if (!tahminEdilenHarfler.Contains(c))
                    return false;
            }
            return true;
        }
    }

    //Oyun Durumu
    public class OyunDurumu
    {
        private int _kalanHak;  //Oyuncunun kalan deneme hakkı
        private readonly HashSet<char> _tahminEdilenHarfler;  //Tekrarları önlemek için HashSet

        public OyunDurumu()
        {
            _kalanHak = OyunSabitleri.MaksimumHak;
            _tahminEdilenHarfler = new HashSet<char>();
        }

        public int KalanHak => _kalanHak;

        public bool HarfDahaOnceTahminEdildiMi(char harf)  //Harfin daha önce tahmin edilip edilmediğini kontrol eder
        {
            return _tahminEdilenHarfler.Contains(harf);
        }

        public void TahminEkle(char harf)  //Yeni tahmini listeye ekler
        {
            _tahminEdilenHarfler.Add(harf);
        }

        public void HakAzalt()
        {
            if (_kalanHak > 0)
                _kalanHak--;
        }

        public HashSet<char> TahminleriGetir()
        {
            return new HashSet<char>(_tahminEdilenHarfler);  //Orijinal listeyi korumak için kopyasını döndürüyoruz
        }
    }

    //Girdi Doğrulama
    public class GirisKontrolcusu
    {
        public char GirisiDogrula(string giris, OyunDurumu oyunDurumu)
        {
            if (string.IsNullOrWhiteSpace(giris))  //Boş giriş kontrolü
            {
                throw new ArgumentException(OyunSabitleri.HataBosGiris);
            }

            if (giris.Length > 1)  //Birden fazla karakter girilmesi durumu
            {
                throw new ArgumentException(OyunSabitleri.HataTekKarakter);
            }

            char harf = char.ToUpper(giris[0], System.Globalization.CultureInfo.CurrentCulture);

            if (!char.IsLetter(harf))  //Harf dışında karakter girilmesi durumu
            {
                throw new ArgumentException(OyunSabitleri.HataHarfDegil);
            }

            if (oyunDurumu.HarfDahaOnceTahminEdildiMi(harf))  //Daha önce tahmin edilmiş harf durumu
            {
                throw new ArgumentException(OyunSabitleri.HataTekrar);
            }

            return harf;
        }
    }

    //User Interface
    public class KullaniciArayuzu
    {
        public void BaslikYazdir()
        {
            Console.Clear();
            Console.WriteLine("----ADAM ASMACA OYUNUNA HOŞGELDİNİZ----");
        }
        public void DurumuGoster(int kalanHak, string maskeliKelime, string tahminler)
        {
            Console.WriteLine("\n-----------------------------------");
            Console.WriteLine($"Kalan Hak   : {kalanHak}");
            Console.WriteLine($"Kelime      : {maskeliKelime}");
            Console.WriteLine($"Kullanılanlar: {tahminler}");
            Console.Write("Bir harf tahmin ediniz: ");
        }
        public string GirisAl()
        {
            return Console.ReadLine();
        }
        public void MesajYaz(string mesaj)
        {
            Console.WriteLine(mesaj);
        }
        public void HataYaz(string hataMesaji)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n>> {hataMesaji}");
            Console.ResetColor();
        }

        public void SonucYaz(bool kazandiMi, string dogruKelime)
        {
            Console.WriteLine("\n");
            if (kazandiMi)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(OyunSabitleri.KazanmaMesaji);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(OyunSabitleri.KaybetmeMesaji);
            }
            Console.ResetColor();
            Console.WriteLine($"Doğru Kelime: {dogruKelime}");
            Console.WriteLine("Çıkmak için bir tuşa basınız...");
            Console.ReadKey();
        }
    }

    //Oyun Akışı
    public class OyunYonetimi
    {
        private readonly KelimeYoneticisi _kelimeYoneticisi;
        private readonly OyunDurumu _oyunDurumu;
        private readonly KullaniciArayuzu _arayuz;
        private readonly GirisKontrolcusu _girisKontrolcusu;

        public OyunYonetimi()
        {
            _kelimeYoneticisi = new KelimeYoneticisi();
            _oyunDurumu = new OyunDurumu();
            _arayuz = new KullaniciArayuzu();
            _girisKontrolcusu = new GirisKontrolcusu();
        }

        public void OyunuBaslat()
        {
            _arayuz.BaslikYazdir();
            while (_oyunDurumu.KalanHak > 0)  //Oyun döngüsü: Kazanılana veya hak bitene kadar devam eder
            {
                string maskeli = _kelimeYoneticisi.MaskeliKelimeyiOlustur(_oyunDurumu.TahminleriGetir());
                string kullanilanlar = string.Join(", ", _oyunDurumu.TahminleriGetir());
                
                //Eğer kelime tamamen bulunduysa döngüyü kır ve kazanma durumuna git
                if (_kelimeYoneticisi.KelimeTamamlandiMi(_oyunDurumu.TahminleriGetir()))
                {
                    _arayuz.SonucYaz(true, _kelimeYoneticisi.KelimeyiGetir());
                    return;
                }

                _arayuz.DurumuGoster(_oyunDurumu.KalanHak, maskeli, kullanilanlar);

                try
                {
                    string hamGiris = _arayuz.GirisAl();
                    char gecerliHarf = _girisKontrolcusu.GirisiDogrula(hamGiris, _oyunDurumu);
                    
                    HamleYap(gecerliHarf);
                }
                catch (ArgumentException ex)
                {
                    _arayuz.HataYaz(ex.Message);
                }
                catch (Exception ex)
                {
                    _arayuz.HataYaz("Beklenmeyen bir hata oluştu: " + ex.Message);
                }
            }

            _arayuz.SonucYaz(false, _kelimeYoneticisi.KelimeyiGetir());  //Döngü biterse ve kazanılmadıysa, kaybedilmiştir
        }

        private void HamleYap(char harf)
        {
            _oyunDurumu.TahminEkle(harf);  //Harfi tahmin edilenlere ekle

            if (_kelimeYoneticisi.HarfKelimedeVarMi(harf))  //Harf kelimede var mı?
            {
                _arayuz.MesajYaz("\n>> Doğru tahmin!");
            }
            else
            {
                _oyunDurumu.HakAzalt();  //Yoksa hak azalt
                _arayuz.MesajYaz("\n>> Yanlış tahmin!");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            OyunYonetimi oyun = new OyunYonetimi();
            oyun.OyunuBaslat();
        }
    }
}