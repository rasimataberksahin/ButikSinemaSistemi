using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ButikSinema
{
    internal class Sinema
    {
        public string FilmAdi { get; set; }//prop+tab diye oluşturduk.
        public int Kapasite { get; set; }
        public int TamBiletFiyati { get; set; }
        public int YarimBiletFiyati { get; set; }
        public int ToplamTamBiletAdedi { get; set; }
        public int ToplamYarimBiletAdedi { get; set; }
        public double Ciro //böylece sadece set edilebilecek.
        {
            get
            {
                return (this.TamBiletFiyati * this.ToplamTamBiletAdedi) + (this.YarimBiletFiyati * this.ToplamYarimBiletAdedi);
            }
        }
        public int BosKoltukAdedi 
        {
            get
            {
                return Kapasite - (ToplamTamBiletAdedi + ToplamYarimBiletAdedi);
            }
        }

        public Sinema(string filmAdi, int kapasite, double tamFiyat, double yarimFiyat)// ctor+tab //buna kurucu metod yani constructor denir.
        {
            this.FilmAdi = filmAdi;//this property olduğunu anlamamıza yarıyo.
            this.Kapasite = kapasite;
            this.TamBiletFiyati = (int)tamFiyat;
            this.YarimBiletFiyati = (int)yarimFiyat;
        }

        public void BiletSatisi(int tamAdet,int yarimAdet)
        {
            int toplamAdet = tamAdet + yarimAdet;

            // Eğer boş koltuktan fazla satış yapılırsa:
            if (toplamAdet > BosKoltukAdedi)
            {
                Console.WriteLine("Yeterli boş koltuk bulunamadı.");
                return;
            }

            this.ToplamTamBiletAdedi += tamAdet;
            this.ToplamYarimBiletAdedi += yarimAdet;

            Console.WriteLine("Bilet satışı başarılı!");
        }

        public void BiletIade(int tamAdet,int yarimAdet)
        {
            // Kullanıcının iade etmeye çalıştığı bilet toplamı
            int toplamIade = tamAdet + yarimAdet;

            // Şu ana kadar satılmış toplam bilet
            int toplamSatis = ToplamTamBiletAdedi + ToplamYarimBiletAdedi;

            // Eğer iade miktarı satılandan fazlaysa uyarı ver
            if (toplamIade > toplamSatis)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Satılan miktardan fazla bilet iade edilemez.");
                Console.ResetColor();
                return;
            }

            // Eğer iade miktarı tek tek türlerde fazlaysa (örneğin hiç yarım satmadan yarım iade etmek)
            if (tamAdet > ToplamTamBiletAdedi || yarimAdet > ToplamYarimBiletAdedi)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("İade adedi, mevcut satılan bilet sayısından fazla olamaz.");
                Console.ResetColor();
                return;
            }

            // Uygun iade — güncelleme işlemleri
            this.ToplamTamBiletAdedi -= tamAdet;
            this.ToplamYarimBiletAdedi -= yarimAdet;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Bilet iadesi başarılı.");
            Console.ResetColor();
        }

        //public void CiroHesapla()
        //{
        //    this.Ciro = (this.TamBiletFiyati * this.ToplamTamBiletAdedi) + (this.YarimBiletFiyati * this.ToplamYarimBiletAdedi);
        //}

        //public void BosKoltukHesapla()
        //{
        //    int bosKoltuk = Kapasite - (ToplamTamBiletAdedi + ToplamYarimBiletAdedi);
        //}

    }
}
