using System;
namespace Calculator
{
    class Program
    {
        public static void Main(string[] args)
        {
            bool isRunning = true;   //Programın ana döngüsünü kontrol eden değişken
            while(isRunning)
            {
                Console.WriteLine("\n---- Basit Hesap Makinesi ----");
                Console.WriteLine("1)Toplama (+)");
                Console.WriteLine("2)Çıkarma (-)");
                Console.WriteLine("3)Çarpma (*)");
                Console.WriteLine("4)Bölme (/)");
                Console.WriteLine("5)Çıkış");
                Console.Write("Seçiminizi giriniz(1-5): ");

                string choice = Console.ReadLine() ?? "";

                if(choice == "5")
                {
                    Console.WriteLine("\nProgram kapatılıyor...");
                    break;
                }

                //Eğer kullanıcı geçersiz bir seçim yaparsa uyarı verir ve menüye döner
                if(choice != "1" && choice != "2" && choice != "3" && choice != "4")
                {
                    Console.WriteLine("Geçersiz seçim yaptınız,tekrar deneyiniz!");
                    Console.WriteLine("\nMenüye dönmek için bir tuşa basın...");
                    Console.ReadKey();
                    continue;
                }

                double num1, num2;

                while(true)
                {
                    Console.Write("Birinci sayıyı giriniz: ");
                    if(double.TryParse(Console.ReadLine(), out num1))
                        break;
                    else
                        Console.WriteLine("Geçersiz giriş yaptınız! Lütfen geçerli bir sayı giriniz.");
                }

                while(true)
                {
                    Console.Write("İkinci sayıyı giriniz: ");
                    if(double.TryParse(Console.ReadLine(), out num2))
                        break;
                    else
                        Console.WriteLine("Geçersiz giriş yaptınız! Lütfen geçerli bir sayı giriniz.");
                }

                double result = 0;  //İşlem sonucunu tutacak değişken
                bool islem = true;  //Geçersiz işlem yapılırsa false olur

                switch(choice)
                {
                    case "1":
                        result = num1 + num2;
                        Console.WriteLine($"Sonuç={result}");
                        break;

                    case "2":
                        result = num1 - num2;
                        Console.WriteLine($"Sonuç={result}");
                        break;

                    case "3":
                        result = num1 * num2;
                        Console.WriteLine($"Sonuç={result}");
                        break;

                    case "4":
                        if(num2 == 0)
                            Console.WriteLine("HATA: Bir sayıyı 0'a bölemezsin!");
                        else
                        {
                            result = num1 / num2;
                            Console.WriteLine($"Sonuç={result}");
                        }
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız,tekrar deneyiniz!");
                        islem = false;
                        break;
                }

                if(islem)
                {
                    Console.Write("Başka bir işlem yapmak ister misiniz?(E/H): ");
                    string devam = (Console.ReadLine() ?? "").ToUpper();
                    if(devam != "E")
                        isRunning = false;
                }
            }
        }
    }
}