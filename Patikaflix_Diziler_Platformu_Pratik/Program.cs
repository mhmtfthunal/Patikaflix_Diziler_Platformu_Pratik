using System;
using System.Collections.Generic;
using System.Linq;

class Dizi
{
    public string Ad { get; set; }
    public int YapimYili { get; set; }
    public string Tur { get; set; }
    public int BaslamaYili { get; set; }
    public string Yonetmen { get; set; }
    public string IlkPlatform { get; set; }
}

class KisaDiziBilgi
{
    public string Ad { get; set; }
    public string Tur { get; set; }
    public string Yonetmen { get; set; }
}

class Program
{
    static void Main()
    {
        List<Dizi> diziler = new List<Dizi>();

        while (true)
        {
            Dizi yeniDizi = new Dizi();

            Console.Write("Dizinin Adı: ");
            yeniDizi.Ad = Console.ReadLine().Trim();

            Console.Write("Yapım Yılı: ");
            yeniDizi.YapimYili = int.Parse(Console.ReadLine().Trim());

            Console.Write("Türü: ");
            yeniDizi.Tur = Console.ReadLine().Trim();

            Console.Write("Yayınlanmaya Başlama Yılı: ");
            yeniDizi.BaslamaYili = int.Parse(Console.ReadLine().Trim());

            Console.Write("Yönetmen: ");
            yeniDizi.Yonetmen = Console.ReadLine().Trim();

            Console.Write("Yayınlandığı İlk Platform: ");
            yeniDizi.IlkPlatform = Console.ReadLine().Trim();

            diziler.Add(yeniDizi);

            Console.Write("Yeni bir dizi eklemek istiyor musunuz? (e/h): ");
            string cevap = Console.ReadLine().Trim().ToLower();
            if (cevap != "e") break;
        }

        // Girilen tüm dizileri göster
        Console.WriteLine("\n--- Tüm Diziler ---");
        foreach (var d in diziler)
        {
            Console.WriteLine($"{d.Ad} | {d.Tur} | {d.Yonetmen}");
        }

        // Komedi dizilerini filtrele (küçük/büyük harf fark etmez)
        List<KisaDiziBilgi> komediListesi = diziler
            .Where(d => d.Tur.Equals("Komedi", StringComparison.OrdinalIgnoreCase))
            .Select(d => new KisaDiziBilgi
            {
                Ad = d.Ad,
                Tur = d.Tur,
                Yonetmen = d.Yonetmen
            })
            .OrderBy(d => d.Ad)
            .ThenBy(d => d.Yonetmen)
            .ToList();

        // Sonuç ekrana yazdır
        Console.WriteLine("\n--- Komedi Dizileri Listesi ---");
        if (komediListesi.Count == 0)
        {
            Console.WriteLine("Komedi türünde dizi bulunamadı.");
        }
        else
        {
            foreach (var dizi in komediListesi)
            {
                Console.WriteLine($"Ad: {dizi.Ad}, Tür: {dizi.Tur}, Yönetmen: {dizi.Yonetmen}");
            }
        }
    }
}
