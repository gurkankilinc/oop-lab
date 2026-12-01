using System;
using System.Collections.Generic;

namespace AkilliEv
{
    enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    interface Ayarlanabilir
    {
        bool DegerAyarla(int deger);
    }

    abstract class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public CihazTuru Tur { get; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        protected virtual string AyarBilgisi()
        {
            return "-";
        }

        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine(string.Format("{0,-5} {1,-22} {2,-16} {3,-8} {4}", Kimlik, Ad, Tur, durum, AyarBilgisi()));
        }
    }

    class Lamba : Cihaz, Ayarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
        {
            Parlaklik = 50;
        }

        public bool DegerAyarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                return false;
            }
            Parlaklik = deger;
            return true;
        }

        protected override string AyarBilgisi()
        {
            return "Parlaklık: %" + Parlaklik;
        }
    }

    class Klima : Cihaz, Ayarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
        {
            HedefSicaklik = 24;
        }

        public bool DegerAyarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                return false;
            }
            HedefSicaklik = deger;
            return true;
        }

        protected override string AyarBilgisi()
        {
            return "Hedef sıcaklık: " + HedefSicaklik + " °C";
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Cihaz> cihazlar = new List<Cihaz>();
            cihazlar.Add(new Lamba(1, "Salon Lambası"));
            cihazlar.Add(new Lamba(2, "Yatak Odası Lambası"));
            cihazlar.Add(new Klima(3, "Salon Kliması"));
            cihazlar.Add(new GuvenlikSistemi(4, "Ev Alarmı"));

            bool devam = true;
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV MENÜSÜ =====");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("5 - Cihaz ayarı değiştir");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = (Console.ReadLine() ?? "").Trim();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        CihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;
                    case "5":
                        AyarDegistir(cihazlar);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Hata: Geçersiz seçim.");
                        break;
                }
            }
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz yok.");
                return;
            }

            Console.WriteLine(string.Format("{0,-5} {1,-22} {2,-16} {3,-8} {4}", "ID", "Ad", "Tür", "Durum", "Ayar"));
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }

        static void CihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Kimlik: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik bir sayı olmalıdır.");
                return;
            }

            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli bir cihaz zaten var.");
                return;
            }

            Console.Write("Ad: ");
            string ad = (Console.ReadLine() ?? "").Trim();
            if (ad == "")
            {
                Console.WriteLine("Hata: Cihaz adı boş olamaz.");
                return;
            }

            Console.WriteLine("Tür: 1 - Lamba, 2 - Klima, 3 - GuvenlikSistemi");
            Console.Write("Tür seçiminiz: ");
            int turNo;
            if (!int.TryParse(Console.ReadLine(), out turNo) || turNo < 1 || turNo > 3)
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü.");
                return;
            }

            Cihaz yeni;
            if (turNo == 1)
            {
                yeni = new Lamba(kimlik, ad);
            }
            else if (turNo == 2)
            {
                yeni = new Klima(kimlik, ad);
            }
            else
            {
                yeni = new GuvenlikSistemi(kimlik, ad);
            }
            cihazlar.Add(yeni);
            Console.WriteLine(ad + " eklendi (başlangıç durumu: Kapalı).");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool ac)
        {
            Console.Write("Cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik bir sayı olmalıdır.");
                return;
            }

            Cihaz cihaz = CihazBul(cihazlar, kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli cihaz bulunamadı.");
                return;
            }

            if (ac)
            {
                cihaz.Ac();
                Console.WriteLine(cihaz.Ad + " açıldı.");
            }
            else
            {
                cihaz.Kapat();
                Console.WriteLine(cihaz.Ad + " kapatıldı.");
            }
        }

        static void AyarDegistir(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik bir sayı olmalıdır.");
                return;
            }

            Cihaz cihaz = CihazBul(cihazlar, kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli cihaz bulunamadı.");
                return;
            }

            Ayarlanabilir ayarlanabilir = cihaz as Ayarlanabilir;
            if (ayarlanabilir == null)
            {
                Console.WriteLine("Hata: " + cihaz.Ad + " ayarlanabilir bir cihaz değildir.");
                return;
            }

            Console.Write(cihaz.Tur == CihazTuru.Lamba ? "Yeni parlaklık (1-100): " : "Yeni hedef sıcaklık (16-30): ");
            int deger;
            if (!int.TryParse(Console.ReadLine(), out deger))
            {
                Console.WriteLine("Hata: Değer bir sayı olmalıdır.");
                return;
            }

            if (ayarlanabilir.DegerAyarla(deger))
            {
                Console.WriteLine(cihaz.Ad + " ayarı güncellendi.");
            }
            else
            {
                Console.WriteLine("Hata: Geçersiz değer, önceki ayar korundu.");
            }
        }
    }
}