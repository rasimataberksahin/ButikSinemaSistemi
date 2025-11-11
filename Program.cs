using System;

namespace ButikSinema
{
    internal class Program
    {
        static Sinema Snm;
        static void Main(string[] args)
        {
            Uygulama();
        }

        static void Uygulama()
        {
            Kurulum();
            Menu();

            while (true)
            {
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine().ToUpper();

                switch (secim)
                {
                    case "1":
                    case "S":
                        BiletSat();
                        break;

                    case "2":
                    case "R":
                        BiletIade();
                        break;

                    case "3":
                    case "D":
                        DurumBilgisi();
                        break;

                    case "4":
                    case "X":
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Hatalı seçim yaptınız. Lütfen tekrar deneyin.");
                        break;
                }
            }
        }

        static void Kurulum()
        {
            Console.WriteLine("------Göksu Sinema------");

            Console.Write("Film Adı: ");
            string filmAdi = Console.ReadLine();

            int kapasite;
            while (true)
            {
                Console.Write("Kapasite: ");
                if (int.TryParse(Console.ReadLine(), out kapasite) && kapasite > 0)
                    break;
                Console.WriteLine("Geçerli bir sayı girin (pozitif tamsayı).");
            }

            double tamFiyat;
            while (true)
            {
                Console.Write("Tam Bilet Fiyatı: ");
                if (double.TryParse(Console.ReadLine(), out tamFiyat) && tamFiyat > 0)
                    break;
                Console.WriteLine("Geçerli bir fiyat girin (pozitif sayı).");
            }

            double yarimFiyat;
            while (true)
            {
                Console.Write("Yarım Bilet Fiyatı: ");
                if (double.TryParse(Console.ReadLine(), out yarimFiyat) && yarimFiyat > 0)
                    break;
                Console.WriteLine("Geçerli bir fiyat girin (pozitif sayı).");
            }

            Snm = new Sinema(filmAdi, kapasite, tamFiyat, yarimFiyat);
            Console.WriteLine();
        }

        static void Menu()
        {
            Console.WriteLine("1 - Bilet Sat (S)");
            Console.WriteLine("2 - Bilet İade (R)");
            Console.WriteLine("3 - Durum Bilgisi (D)");
            Console.WriteLine("4 - Çıkış (X)");
            Console.WriteLine();
        }

        static void BiletSat()
        {
            Console.WriteLine("------ Bilet Sat ------");

            int tamAdet;
            while (true)
            {
                Console.Write("Tam Bilet Adedi: ");
                if (int.TryParse(Console.ReadLine(), out tamAdet) && tamAdet >= 0)
                    break;
                Console.WriteLine("Geçerli bir sayı girin (0 veya daha büyük).");
            }

            int yarimAdet;
            while (true)
            {
                Console.Write("Yarım Bilet Adedi: ");
                if (int.TryParse(Console.ReadLine(), out yarimAdet) && yarimAdet >= 0)
                    break;
                Console.WriteLine("Geçerli bir sayı girin (0 veya daha büyük).");
            }

            Snm.BiletSatisi(tamAdet, yarimAdet);
            Console.WriteLine("İşlem Gerçekleştirildi.\n");
        }

        static void BiletIade()
        {
            Console.WriteLine("------ Bilet İade ------");

            int tamAdet;
            while (true)
            {
                Console.Write("Tam Bilet İade Adedi: ");
                if (int.TryParse(Console.ReadLine(), out tamAdet) && tamAdet >= 0)
                    break;
                Console.WriteLine("Geçerli bir sayı girin (0 veya daha büyük).");
            }

            int yarimAdet;
            while (true)
            {
                Console.Write("Yarım Bilet İade Adedi: ");
                if (int.TryParse(Console.ReadLine(), out yarimAdet) && yarimAdet >= 0)
                    break;
                Console.WriteLine("Geçerli bir sayı girin (0 veya daha büyük).");
            }

            Snm.BiletIade(tamAdet, yarimAdet);
            Console.WriteLine("İşlem Gerçekleştirildi.\n");
        }

        static void DurumBilgisi()
        {
            Console.WriteLine();
            Console.WriteLine("------ DURUM BİLGİSİ ------");
            Console.WriteLine("Film: " + Snm.FilmAdi);
            Console.WriteLine("Kapasite: " + Snm.Kapasite);
            Console.WriteLine("Tam Bilet Fiyatı: " + Snm.TamBiletFiyati + " TL");
            Console.WriteLine("Yarım Bilet Fiyatı: " + Snm.YarimBiletFiyati + " TL");
            Console.WriteLine("Toplam Tam Bilet Adedi: " + Snm.ToplamTamBiletAdedi);
            Console.WriteLine("Toplam Yarım Bilet Adedi: " + Snm.ToplamYarimBiletAdedi);
            Console.WriteLine("Ciro: " + Snm.Ciro + " TL");
            Console.WriteLine("Boş Koltuk Adedi: " + Snm.BosKoltukAdedi);
            Console.WriteLine("-----------------------------\n");
        }
    }
}
