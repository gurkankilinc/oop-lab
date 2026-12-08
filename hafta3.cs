using System;
using System.Collections.Generic;

namespace AkilliEv.Hafta3
{
    // ================= CİHAZ YAPISI (Hafta 2'den korunur) =================

    enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    interface IAyarlanabilir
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

        public virtual string AyarBilgisi()
        {
            return "-";
        }

        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine(string.Format("{0,-5} {1,-22} {2,-16} {3,-8} {4}", Kimlik, Ad, Tur, durum, AyarBilgisi()));
        }
    }

    class Lamba : Cihaz, IAyarlanabilir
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

        public override string AyarBilgisi()
        {
            return "Parlaklık: %" + Parlaklik;
        }
    }

    class Klima : Cihaz, IAyarlanabilir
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

        public override string AyarBilgisi()
        {
            return "Hedef sıcaklık: " + HedefSicaklik + " °C";
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
        {
        }

        public override string AyarBilgisi()
        {
            return AcikMi ? "Alarm: Açık" : "Alarm: Kapalı";
        }
    }

    // ================= BİLDİRİM SİSTEMİ (Hafta 3) =================

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine("[BİLDİRİM] " + mesaj);
        }
    }

    // ================= CİHAZ YÖNETİCİSİ (Hafta 3) =================

    class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar = new List<Cihaz>();
        private readonly IBildirimServisi bildirimServisi;

        // Bildirim servisi dışarıdan verilir; yönetici hangi somut servisin kullanıldığını bilmez.
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            if (bildirimServisi == null)
            {
                throw new ArgumentNullException(nameof(bildirimServisi));
            }
            this.bildirimServisi = bildirimServisi;
        }

        public bool CihazEkle(Cihaz cihaz, out string hata)
        {
            if (cihaz == null)
            {
                hata = "Eklenecek cihaz boş olamaz.";
                return false;
            }
            if (CihazBul(cihaz.Kimlik) != null)
            {
                hata = cihaz.Kimlik + " kimlikli bir cihaz zaten var.";
                return false;
            }

            cihazlar.Add(cihaz);
            hata = null;
            bildirimServisi.BildirimGonder(cihaz.Ad + " eklendi.");
            return true;
        }

        public Cihaz CihazBul(int kimlik)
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

        public void CihazlariListele()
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

        public bool CihazAc(int kimlik, out string hata)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                hata = kimlik + " kimlikli cihaz bulunamadı.";
                return false;
            }

            cihaz.Ac();
            hata = null;
            bildirimServisi.BildirimGonder(cihaz.Ad + " açıldı.");
            return true;
        }

        public bool CihazKapat(int kimlik, out string hata)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                hata = kimlik + " kimlikli cihaz bulunamadı.";
                return false;
            }

            cihaz.Kapat();
            hata = null;
            bildirimServisi.BildirimGonder(cihaz.Ad + " kapatıldı.");
            return true;
        }

        // Ayar yapılabilir mi? (Menü, değer sormadan önce bunu kontrol eder.)
        public bool AyarlanabilirMi(int kimlik, out string hata)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                hata = kimlik + " kimlikli cihaz bulunamadı.";
                return false;
            }
            if (!(cihaz is IAyarlanabilir))
            {
                hata = cihaz.Ad + " ayarlanabilir bir cihaz değildir.";
                return false;
            }
            if (!cihaz.AcikMi)
            {
                hata = cihaz.Ad + " kapalı olduğu için ayarlanamaz. Önce cihazı açınız.";
                return false;
            }
            hata = null;
            return true;
        }

        public bool CihazAyarla(int kimlik, int deger, out string hata)
        {
            if (!AyarlanabilirMi(kimlik, out hata))
            {
                return false;
            }

            Cihaz cihaz = CihazBul(kimlik);
            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
            if (!ayarlanabilir.DegerAyarla(deger))
            {
                hata = "Geçersiz değer (" + deger + "), önceki ayar korundu.";
                return false;
            }

            hata = null;
            bildirimServisi.BildirimGonder(cihaz.Ad + " ayarlandı → " + cihaz.AyarBilgisi());
            return true;
        }
    }

    // ================= PROGRAM: yalnızca menü =================

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            string hata;
            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"), out hata);
            yonetici.CihazEkle(new Lamba(2, "Yatak Odası Lambası"), out hata);
            yonetici.CihazEkle(new Klima(3, "Salon Kliması"), out hata);
            yonetici.CihazEkle(new GuvenlikSistemi(4, "Güvenlik Sistemi"), out hata);

            bool devam = true;
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV MENÜSÜ =====");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("5 - Cihaz ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = (Console.ReadLine() ?? "").Trim();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        CihazEkleMenusu(yonetici);
                        break;
                    case "3":
                        CihazAcKapatMenusu(yonetici, true);
                        break;
                    case "4":
                        CihazAcKapatMenusu(yonetici, false);
                        break;
                    case "5":
                        CihazAyarlaMenusu(yonetici);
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

        static bool SayiOku(string soru, out int sayi)
        {
            Console.Write(soru);
            if (!int.TryParse(Console.ReadLine(), out sayi))
            {
                Console.WriteLine("Hata: Bir sayı girmelisiniz.");
                return false;
            }
            return true;
        }

        static void CihazEkleMenusu(CihazYoneticisi yonetici)
        {
            int kimlik;
            if (!SayiOku("Kimlik: ", out kimlik))
            {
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
            int turNo;
            if (!SayiOku("Tür seçiminiz: ", out turNo))
            {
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
            else if (turNo == 3)
            {
                yeni = new GuvenlikSistemi(kimlik, ad);
            }
            else
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü.");
                return;
            }

            string hata;
            if (!yonetici.CihazEkle(yeni, out hata))
            {
                Console.WriteLine("Hata: " + hata);
            }
        }

        static void CihazAcKapatMenusu(CihazYoneticisi yonetici, bool ac)
        {
            int kimlik;
            if (!SayiOku("Cihaz kimliği: ", out kimlik))
            {
                return;
            }

            string hata;
            bool basarili = ac ? yonetici.CihazAc(kimlik, out hata) : yonetici.CihazKapat(kimlik, out hata);
            if (!basarili)
            {
                Console.WriteLine("Hata: " + hata);
            }
        }

        static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
        {
            int kimlik;
            if (!SayiOku("Cihaz kimliği: ", out kimlik))
            {
                return;
            }

            string hata;
            if (!yonetici.AyarlanabilirMi(kimlik, out hata))
            {
                Console.WriteLine("Hata: " + hata);
                return;
            }

            Cihaz cihaz = yonetici.CihazBul(kimlik);
            string soru = cihaz.Tur == CihazTuru.Lamba ? "Yeni parlaklık (1-100): " : "Yeni hedef sıcaklık (16-30): ";
            int deger;
            if (!SayiOku(soru, out deger))
            {
                return;
            }

            if (!yonetici.CihazAyarla(kimlik, deger, out hata))
            {
                Console.WriteLine("Hata: " + hata);
            }
        }
    }
}
