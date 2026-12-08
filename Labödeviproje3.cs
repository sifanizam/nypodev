using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    void Ayarla(float val);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}

abstract class Cihaz
{
    public string Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; } = false;

    protected Cihaz(string kimlik, string ad)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
            throw new ArgumentException("Kimlik boş bırakılamaz!");

        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Ad boş bırakılamaz!");

        Kimlik = kimlik.Trim();
        Ad = ad.Trim();
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGöster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "Acik" : "Kapali")}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    private float parlaklik = 50;

    public Lamba(string kimlik, string ad) : base(kimlik, ad) { }

    public void Ayarla(float val)
    {
        if (!AcikMi)
            throw new InvalidOperationException("Cihaz acik degil! Kapali cihaz ayarlanamaz.");

        if (val < 0 || val > 100)
            throw new ArgumentException("Lamba parlakligi 0 ile 100 arasinda olmalidir.");

        parlaklik = val;
    }

    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Lamba");
        Console.WriteLine($"Parlaklık: %{parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    private float hedefSicaklik = 24;

    public Klima(string kimlik, string ad) : base(kimlik, ad) { }

    public void Ayarla(float val)
    {
        if (!AcikMi)
            throw new InvalidOperationException("Cihaz acik degil! Kapali cihaz ayarlanamaz.");

        if (val < 16 || val > 30)
            throw new ArgumentException("Klima sicakligi 16C ile 30C arasinda olmalidir.");

        hedefSicaklik = val;
    }

    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Klima");
        Console.WriteLine($"Hedef Sicaklik: {hedefSicaklik}C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad) { }

    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Guvenlik Sistemi");
    }
}

class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
    }

    public Cihaz CihazBul(string kimlik)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
            return null;

        foreach (Cihaz c in _cihazlar)
        {
            if (c.Kimlik.Equals(kimlik.Trim(), StringComparison.OrdinalIgnoreCase))
                return c;
        }

        return null;
    }

    public void CihazEkle(string tur, string kimlik, string ad)
    {
        if (CihazBul(kimlik) != null)
        {
            Console.WriteLine("Aynı kimlikte iki cihaz bulunamaz!!");
            return;
        }

        Cihaz yeniCihaz = CihazOlustur(tur, kimlik, ad);
        _cihazlar.Add(yeniCihaz);
        Console.WriteLine($"{yeniCihaz.Ad} isimli cihaz basariyla olusturuldu.");
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
    }

    public void CihazAc(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Aranan kimlikte cihaz bulunamadı!");
            return;
        }

        if (cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten acik.");
            return;
        }

        cihaz.Ac();
        Console.WriteLine("Cihaz acildi.");
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
    }

    public void CihazKapat(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Aranan kimlikte cihaz bulunamadı!");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapali.");
            return;
        }

        cihaz.Kapat();
        Console.WriteLine("Cihaz kapatıldı.");
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
    }

    public void CihazDurumDegistir(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Aranan kimlikte cihaz bulunamadı!");
            return;
        }

        if (cihaz.AcikMi)
            CihazKapat(kimlik);
        else
            CihazAc(kimlik);
    }

    public void CihazAyarla(string kimlik, float deger)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Girilen kimlikte cihaz bulunamadı!");
            return;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
        {
            Console.WriteLine("Kimligi girilen cihaz ayarlanabilir cihaz degil.");
            return;
        }

        try
        {
            ayarlanabilirCihaz.Ayarla(deger);

            string detay = cihaz is Klima
                ? $"{cihaz.Ad} {deger} dereceye ayarlandi."
                : $"{cihaz.Ad} %{deger} parlakliga ayarlandi.";

            _bildirimServisi.BildirimGonder(detay);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Ayar yapilamadi: {ex.Message}");
        }
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Herhangi bir cihaz ekli degil!!");
            return;
        }

        Console.WriteLine("---------------");
        int sira = 0;
        foreach (Cihaz c in _cihazlar)
        {
            sira++;
            Console.WriteLine();
            Console.WriteLine($"Cihaz {sira}->");
            c.BilgileriGöster();
            Console.WriteLine("---------------");
        }
    }

    private Cihaz CihazOlustur(string tur, string kimlik, string ad)
    {
        return tur switch
        {
            "1" => new Lamba(kimlik, ad),
            "2" => new Klima(kimlik, ad),
            "3" => new GuvenlikSistemi(kimlik, ad),
            _ => throw new ArgumentException("Geçerli bir cihaz türü girilmedi.")
        };
    }
}

class Program
{
    public static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        int choice = -1;
        while (choice != 0)
        {
            MenuInfo();
            Console.Write("Seciminizi giriniz: ");
            string userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out choice))
            {
                Console.WriteLine("Gecerli bir sayı değil.\n");
                choice = -1;
                continue;
            }

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Cihaz için gerekli bilgileri doldurunuz:\n");
                    Console.Write("Kimlik: ");
                    string kimlik = Console.ReadLine();

                    Console.Write("Ad: ");
                    string ad = Console.ReadLine();

                    string tur = "";
                    while (true)
                    {
                        Console.WriteLine("Cihaz Turu:");
                        Console.WriteLine("1-) Lamba");
                        Console.WriteLine("2-) Klima");
                        Console.WriteLine("3-) Güvenlik Sistemi");
                        tur = Console.ReadLine()?.Trim();

                        if (tur == "1" || tur == "2" || tur == "3")
                            break;

                        Console.WriteLine("Geçerli bir tür giriniz!\n");
                    }

                    try
                    {
                        yonetici.CihazEkle(tur, kimlik, ad);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Hata: {ex.Message}");
                    }
                    Console.WriteLine();
                    break;

                case 2:
                    Console.Write("Lütfen durumunu degistermek istediginiz cihazın kimligini giriniz: ");
                    string kDurum = Console.ReadLine();
                    Console.WriteLine();
                    yonetici.CihazDurumDegistir(kDurum);
                    Console.WriteLine();
                    break;

                case 3:
                    yonetici.CihazlariListele();
                    Console.WriteLine();
                    break;

                case 4:
                    Console.WriteLine("----------");
                    Console.Write("Cihazın kimlik degerini giriniz: ");
                    string kAyar = Console.ReadLine();

                    Console.Write("Ayarlamak istediginiz degeri giriniz: ");
                    if (float.TryParse(Console.ReadLine(), out float deger))
                    {
                        yonetici.CihazAyarla(kAyar, deger);
                    }
                    else
                    {
                        Console.WriteLine("Gecerli bir sayısal deger giriniz.");
                    }
                    Console.WriteLine();
                    break;

                case 0:
                    Console.WriteLine("**********");
                    Console.WriteLine("Byee");
                    break;

                default:
                    Console.WriteLine("Gecerli bir sayı giriniz.\n");
                    break;
            }
        }
    }

    public static void MenuInfo()
    {
        Console.WriteLine("-----MENU-----\n");
        Console.WriteLine("1-) Yeni cihaz ekle");
        Console.WriteLine("2-) Cihaz ac/kapat");
        Console.WriteLine("3-) Cihazlari listele");
        Console.WriteLine("4-) Cihaz ayarla\n");
        Console.WriteLine("0-) Bitir");
    }
}

