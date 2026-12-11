using System.Text.Json;
using Cekirdek;
using Microsoft.Extensions.Logging;

namespace Uygulama;

public sealed class Menu(TarifServisi tarifServisi, ILogger<Menu> gunluk)
{
    public async Task CalistirAsync(CancellationToken iptal)
    {
        tarifServisi.TarifEklendi += TarifEklendiginde;
        try
        {
            while (!iptal.IsCancellationRequested)
            {
                Console.WriteLine("""

                    1) Eldeki malzemelerle yapılabilecek tarifleri göster
                    2) Malzeme ekle
                    3) Tarif ekle
                    4) Tarifleri ada göre listele
                    5) Kayıtlı malzemeleri listele
                    6) Malzeme kullanım raporu
                    0) Çıkış
                    """);

                string? secim = await GirdiOkuAsync("Seçiminiz: ", iptal);
                if (secim is null or "0")
                    return;

                try
                {
                    await SecimiUygulaAsync(secim, iptal);
                }
                catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or JsonException)
                {
                    gunluk.LogError(hata, "JSON deposu işlemi tamamlanamadı");
                    Console.WriteLine("Veri dosyasına erişilemedi veya dosya okunamadı.");
                }
            }
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            Console.WriteLine("İşlem iptal edildi.");
        }
        finally
        {
            tarifServisi.TarifEklendi -= TarifEklendiginde;
        }
    }

    private async Task SecimiUygulaAsync(string secim, CancellationToken iptal)
    {
        switch (secim)
        {
            case "1":
                string? girdi = await GirdiOkuAsync("Eldeki malzemeler (virgülle ayırın): ", iptal);
                if (girdi is not null)
                    ListeYaz(await tarifServisi.YapilabilirTarifleriBulAsync(girdi.Split(','), iptal),
                        TarifSatiri, "Bu malzemelerle yapılabilecek tarif bulunamadı.");
                break;
            case "2":
                string? malzemeAdi = await GirdiOkuAsync("Malzeme adı: ", iptal);
                if (malzemeAdi is not null)
                    SonucuYaz(await tarifServisi.MalzemeEkleAsync(malzemeAdi, iptal), "Malzeme kaydedildi.");
                break;
            case "3":
                await TarifEkleAsync(iptal);
                break;
            case "4":
                ListeYaz(await tarifServisi.TarifleriListeleAsync(iptal), TarifSatiri, "Kayıtlı tarif yok.");
                break;
            case "5":
                ListeYaz(await tarifServisi.MalzemeleriListeleAsync(iptal),
                    malzeme => malzeme.Ad, "Kayıtlı malzeme yok.");
                break;
            case "6":
                ListeYaz(await tarifServisi.MalzemeKullanimiAsync(iptal),
                    kullanim => $"{kullanim.Ad}: {kullanim.TarifSayisi} tarif", "Rapor için kayıtlı tarif yok.");
                break;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }

    private async Task TarifEkleAsync(CancellationToken iptal)
    {
        string? ad = await GirdiOkuAsync("Tarif adı: ", iptal);
        if (ad is null)
            return;

        string? malzemeler = await GirdiOkuAsync("Gerekli malzemeler (virgülle ayırın): ", iptal);
        if (malzemeler is not null)
            SonucuYaz(await tarifServisi.TarifEkleAsync(ad, malzemeler.Split(','), iptal), "Tarif kaydedildi.");
    }

    private static async Task<string?> GirdiOkuAsync(string istem, CancellationToken iptal)
    {
        Console.Write(istem);
        return (await Console.In.ReadLineAsync(iptal))?.Trim();
    }

    private static void SonucuYaz<T>(Sonuc<T> sonuc, string basariMesaji)
    {
        string mesaj = sonuc switch
        {
            Basarili<T> => basariMesaji,
            Hatali<T> { Neden: var neden } => neden,
            _ => throw new InvalidOperationException("Bilinmeyen işlem sonucu."),
        };
        Console.WriteLine(mesaj);
    }

    private static void ListeYaz<T>(IReadOnlyList<T> kayitlar, Func<T, string> satir, string bosMesaji)
    {
        if (kayitlar.Count == 0)
            Console.WriteLine(bosMesaji);

        foreach (T kayit in kayitlar)
            Console.WriteLine(satir(kayit));
    }

    private static string TarifSatiri(Tarif tarif)
    {
        return $"{tarif.Ad} ({string.Join(", ", tarif.GerekliMalzemeler.Select(malzeme => malzeme.Ad))})";
    }

    private static void TarifEklendiginde(Tarif tarif)
    {
        Console.WriteLine($"Yeni tarif önerilerde kullanılabilir: {tarif.Ad}");
    }
}
