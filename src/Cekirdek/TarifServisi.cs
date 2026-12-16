using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cekirdek;

public sealed class TarifServisi(
    IDepo<Tarif> tarifDeposu,
    IDepo<Malzeme> malzemeDeposu,
    IOptions<TarifAyarlari> ayarlar,
    ILogger<TarifServisi> gunluk) : IDisposable
{
    private static readonly StringComparer AdKarsilastirici = StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);
    private readonly SemaphoreSlim yazmaKilidi = new(1);

    public event Action<Tarif>? TarifEklendi;

    public async Task<Sonuc<Malzeme>> MalzemeEkleAsync(string ad, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(ad);
        ad = ad.Trim();
        if (ad.Length == 0)
            return new Hatali<Malzeme>("Malzeme adı boş olamaz.");

        if (ad.Contains(','))
            return new Hatali<Malzeme>("Malzeme adında virgül kullanılamaz. Her malzemeyi ayrı kaydedin.");

        await yazmaKilidi.WaitAsync(iptal);
        try
        {
            var malzemeler = await malzemeDeposu.OkuAsync(iptal);
            if (malzemeler.Any(malzeme => AdKarsilastirici.Equals(malzeme.Ad, ad)))
                return new Hatali<Malzeme>("Bu malzeme zaten kayıtlı.");

            var yeniMalzeme = new Malzeme(ad);
            await malzemeDeposu.YazAsync([.. malzemeler, yeniMalzeme], iptal);
            gunluk.LogInformation("Malzeme eklendi: {Malzeme}", ad);
            return new Basarili<Malzeme>(yeniMalzeme);
        }
        finally
        {
            yazmaKilidi.Release();
        }
    }

    public async Task<Sonuc<Tarif>> TarifEkleAsync(
        string ad, IEnumerable<string> gerekliMalzemeler, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(ad);
        ArgumentNullException.ThrowIfNull(gerekliMalzemeler);

        ad = ad.Trim();
        if (ad.Length == 0)
            return new Hatali<Tarif>("Tarif adı boş olamaz.");

        var malzemeAdlari = MalzemeAdlariniAyikla(gerekliMalzemeler);
        if (malzemeAdlari.Count == 0)
            return new Hatali<Tarif>("En az bir malzeme gerekli.");

        int enFazla = ayarlar.Value.EnFazlaMalzeme;
        if (malzemeAdlari.Count > enFazla)
            return new Hatali<Tarif>($"Bir tarif en fazla {enFazla} farklı malzeme içerebilir.");

        Tarif yeniTarif;
        await yazmaKilidi.WaitAsync(iptal);
        try
        {
            var tarifler = await tarifDeposu.OkuAsync(iptal);
            if (tarifler.Any(tarif => AdKarsilastirici.Equals(tarif.Ad, ad)))
                return new Hatali<Tarif>("Bu tarif zaten kayıtlı.");

            var malzemeler = await malzemeDeposu.OkuAsync(iptal);
            var kayitliMalzemeler = malzemeler.ToLookup(malzeme => malzeme.Ad, AdKarsilastirici);
            var eksikAdlar = malzemeAdlari.Where(istenenAd => !kayitliMalzemeler.Contains(istenenAd)).ToArray();
            if (eksikAdlar.Length > 0)
                return new Hatali<Tarif>($"Önce bu malzemeleri kaydedin: {string.Join(", ", eksikAdlar)}.");

            yeniTarif = new Tarif(ad, malzemeAdlari.Select(istenenAd => kayitliMalzemeler[istenenAd].First()).ToArray());
            await tarifDeposu.YazAsync([.. tarifler, yeniTarif], iptal);
        }
        finally
        {
            yazmaKilidi.Release();
        }

        gunluk.LogInformation("Tarif eklendi: {Tarif}", ad);
        TarifEklendi?.Invoke(yeniTarif);
        return new Basarili<Tarif>(yeniTarif);
    }

    public async Task<IReadOnlyList<Tarif>> YapilabilirTarifleriBulAsync(
        IEnumerable<string> eldekiMalzemeler, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(eldekiMalzemeler);
        var malzemeAdlari = MalzemeAdlariniAyikla(eldekiMalzemeler);
        var tarifler = await tarifDeposu.OkuAsync(iptal);
        return tarifler
            .Where(tarif => tarif.GerekliMalzemeler.All(malzeme => malzemeAdlari.Contains(malzeme.Ad)))
            .ToArray();
    }

    public async Task<IReadOnlyList<Tarif>> TarifleriListeleAsync(CancellationToken iptal = default)
    {
        var tarifler = await tarifDeposu.OkuAsync(iptal);
        return tarifler.OrderBy(tarif => tarif.Ad, AdKarsilastirici).ToArray();
    }

    public async Task<IReadOnlyList<Malzeme>> MalzemeleriListeleAsync(CancellationToken iptal = default)
    {
        var malzemeler = await malzemeDeposu.OkuAsync(iptal);
        return malzemeler.OrderBy(malzeme => malzeme.Ad, AdKarsilastirici).ToArray();
    }

    public async Task<IReadOnlyList<MalzemeKullanim>> MalzemeKullanimiAsync(CancellationToken iptal = default)
    {
        var tarifler = await tarifDeposu.OkuAsync(iptal);
        var malzemeler = await malzemeDeposu.OkuAsync(iptal);
        var sayilar = new Dictionary<string, int>(AdKarsilastirici);
        foreach (var malzeme in malzemeler)
            sayilar.TryAdd(malzeme.Ad, 0);

        // Her tarifte aynı malzeme en fazla bir kez sayılır.
        var gorulenler = new HashSet<string>(AdKarsilastirici);
        foreach (var tarif in tarifler)
        {
            iptal.ThrowIfCancellationRequested();
            gorulenler.Clear();
            foreach (var malzeme in tarif.GerekliMalzemeler)
            {
                if (gorulenler.Add(malzeme.Ad) && sayilar.TryGetValue(malzeme.Ad, out int sayi))
                    sayilar[malzeme.Ad] = sayi + 1;
            }
        }

        return sayilar.Select(cift => new MalzemeKullanim(cift.Key, cift.Value))
            .OrderByDescending(kullanim => kullanim.TarifSayisi)
            .ThenBy(kullanim => kullanim.Ad, AdKarsilastirici)
            .ToArray();
    }

    private static HashSet<string> MalzemeAdlariniAyikla(IEnumerable<string> adlar)
    {
        return new HashSet<string>(
            adlar.Where(ad => !string.IsNullOrWhiteSpace(ad)).Select(ad => ad.Trim()), AdKarsilastirici);
    }

    public void Dispose() => yazmaKilidi.Dispose();
}
