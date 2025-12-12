using System.Diagnostics.Metrics;

namespace Arac_Kiralama_Sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Bir Araba nesnesi oluşturuyoruz
            Araba araba = new Araba(
                kapiSayisi: 4,
                vitesTipi: "Otomatik",
                marka: "Honda",
                model: "2.0 i-VTEC Elegance",
                yil: 2011,
                plaka: "34 YBY 26",
                gunlukKiraBedeli: 1200
            );

            // Bir ElektrikliAraba nesnesi oluşturuyoruz
            ElektrikliAraba elektrikli = new ElektrikliAraba(
                bataryaKapasitesiKWh: 75,
                maksMenzilKm: 400,
                bataryaYuzdesi: 80,
                kapiSayisi: 4,
                vitesTipi: "Otomatik",
                marka: "Tesla",
                model: "Model 3",
                yil: 2021,
                plaka: "34 YBY 25",
                gunlukKiraBedeli: 2000
            );

            // Bir Motosiklet nesnesi oluşturalım
            Motosiklet moto = new Motosiklet(
                motorHacmi: 600,
                yanCantaVarMi: true,
                marka: "Ducati",
                model: "Panigale V4",
                yil: 2025,
                plaka: "34 YBY 27",
                gunlukKiraBedeli: 1000
            );

            // Araçları polimorfik şekilde aynı listede tutuyoruz
            List<Arac> araclar = new List<Arac>() { araba, elektrikli, moto };

            // Bilgi başlığı
            Console.WriteLine("=== Araç Bilgileri ve 7 Günlük Kira Ücretleri ===\n");

            // Her aracı döngü ile işleyelim
            foreach (var arac in araclar)
            {
                arac.AracBilgileriniGoster();                     // Bilgileri göster
                Console.WriteLine($"Tip: {arac.AracTipiGetir()}"); // Hangi tip araç olduğunu göster
                Console.WriteLine($"7 Günlük Kira: {arac.KiraUcretiHesapla(7)} TL"); // 7 günlük kira hesaplama
                Console.WriteLine("----------------------------------------");
            }
        }

        #region Interface Elektrikli Araç 
        interface IElektrikliArac
        {
            public double BataryaKapasitesi();             // Batarya kapasitesini döndürür
            public double MaksimumMenzil();               // Maksimum menzili döndürür
            public double BataryaYuzdesi { get; set; }     // Bataryanın mevcut yüzdesi
            public double SarjSuresiHesapla(double kapasite); // Şarj süresi hesaplaması
        }
        #endregion

        #region Abstract Araç Sınıfı 
        abstract class Arac
        {
            public string Marka { get; set; }     // Araç markası
            public string Model { get; set; }     // Araç modeli
            public int Yil { get; set; }          // Üretim yılı
            public string Plaka { get; set; }      // Plaka numarası
            public double GunlukKiraBedeli { get; set; } // Günlük kira bedeli

            public abstract double KiraUcretiHesapla(int gun); // Kira hesaplama metodu
            public abstract void AracBilgileriniGoster();      // Bilgi gösterme metodu
            public abstract string AracTipiGetir();            // Araç tipi

            public Arac(string marka, string model, int yil, string plaka, double gunlukKiraBedeli)
            {
                Marka = marka;                     // Marka atanır
                Model = model;                     // Model atanır
                Yil = yil;                         // Yıl atanır
                Plaka = plaka;                     // Plaka atanır
                GunlukKiraBedeli = gunlukKiraBedeli; // Kira bedeli atanır
            }
        }
        #endregion

        #region Araba Sınıfı 
        class Araba : Arac
        {
            public int KapiSayisi { get; set; }   // Kapı sayısı
            public string VitesTipi { get; set; } // Vites türü

            public Araba(int kapiSayisi, string vitesTipi,
                string marka, string model, int yil, string plaka, double gunlukKiraBedeli)
                : base(marka, model, yil, plaka, gunlukKiraBedeli)
            {
                KapiSayisi = kapiSayisi;  // Kapı bilgisi atanır
                VitesTipi = vitesTipi;    // Vites bilgisi atanır
            }

            public override double KiraUcretiHesapla(int gun)
            {
                return GunlukKiraBedeli * gun; // Normal kira hesaplama
            }

            public override void AracBilgileriniGoster()
            {
                Console.WriteLine($"Araba - {Marka} {Model} {Yil} Plaka:{Plaka} Kapi:{KapiSayisi} Vites:{VitesTipi}");
            }

            public override string AracTipiGetir()
            {
                return "Araba";
            }
        }
        #endregion

        #region Elektrikli Araba Sınıfı
        class ElektrikliAraba : Araba, IElektrikliArac
        {
            public double BataryaKapasitesiKWh { get; set; } // Batarya kapasitesi
            public double MaksMenzilKm { get; set; }         // Maksimum menzil
            public double BataryaYuzdesi { get; set; }       // Batarya yüzdesi

            public ElektrikliAraba(
                double bataryaKapasitesiKWh,
                double maksMenzilKm,
                double bataryaYuzdesi,
                int kapiSayisi, string vitesTipi,
                string marka, string model, int yil, string plaka, double gunlukKiraBedeli)
                : base(kapiSayisi, vitesTipi, marka, model, yil, plaka, gunlukKiraBedeli)
            {
                BataryaKapasitesiKWh = bataryaKapasitesiKWh;
                MaksMenzilKm = maksMenzilKm;
                BataryaYuzdesi = bataryaYuzdesi;
            }

            public double BataryaKapasitesi() => BataryaKapasitesiKWh;
            public double MaksimumMenzil() => MaksMenzilKm;

            public double SarjSuresiHesapla(double kapasite)
            {
                return kapasite / 10.0; // 10 kWh = 1 saat
            }

            public override double KiraUcretiHesapla(int gun)
            {
                return GunlukKiraBedeli * gun * 0.95; // %5 indirim
            }

            public override void AracBilgileriniGoster()
            {
                Console.WriteLine($"Elektrikli Araba - {Marka} {Model} {Yil} Plaka:{Plaka}");
                Console.WriteLine($"Batarya: {BataryaKapasitesiKWh} kWh - Menzil: {MaksMenzilKm} km - Şarj %{BataryaYuzdesi}");
            }

            public override string AracTipiGetir()
            {
                return "Elektrikli Araba";
            }
        }
        #endregion

        #region Motosiklet Sınıfı
        class Motosiklet : Arac
        {
            public int MotorHacmi { get; set; }    // Motor hacmi
            public bool YanCantaVarMi { get; set; } // Yan çanta olup olmadığı

            public Motosiklet(int motorHacmi, bool yanCantaVarMi,
                string marka, string model, int yil, string plaka, double gunlukKiraBedeli)
                : base(marka, model, yil, plaka, gunlukKiraBedeli)
            {
                MotorHacmi = motorHacmi;
                YanCantaVarMi = yanCantaVarMi;
            }

            public override double KiraUcretiHesapla(int gun)
            {
                double fiyat = GunlukKiraBedeli * gun;

                if (YanCantaVarMi)
                    fiyat += 50 * gun; // Yan çanta varsa günlük 50 TL ek

                return fiyat;
            }

            public override void AracBilgileriniGoster()
            {
                Console.WriteLine($"Motosiklet - {Marka} {Model} {Yil} Plaka:{Plaka}");
                Console.WriteLine($"Motor: {MotorHacmi} cc - Yan Çanta: {(YanCantaVarMi ? "Var" : "Yok")}");
            }

            public override string AracTipiGetir()
            {
                return "Motosiklet";
            }
        }
        #endregion
    }
}