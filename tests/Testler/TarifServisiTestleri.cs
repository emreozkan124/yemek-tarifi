using Cekirdek;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Testler;

public sealed class TarifServisiTestleri : IDisposable
{
    private readonly BellekDeposu<Tarif> tarifler = new();
    private readonly BellekDeposu<Malzeme> malzemeler = new();
    private readonly TarifServisi servis;

    private readonly Xunit.Abstractions.ITestOutputHelper cikti;

    public TarifServisiTestleri(Xunit.Abstractions.ITestOutputHelper cikti)
    {
        this.cikti = cikti;
        malzemeler.Kayitlar = [new("yumurta"), new("tuz"), new("ekmek"), new("peynir")];
        tarifler.Kayitlar = [new("Omlet", [new("yumurta"), new("tuz")]), new("Peynirli tost", [new("ekmek"), new("peynir")])];
        servis = new TarifServisi(tarifler, malzemeler,
            Options.Create(new TarifAyarlari { EnFazlaMalzeme = 2 }),
            NullLogger<TarifServisi>.Instance);
    }

    private static CancellationToken Iptal => CancellationToken.None;

    [Fact]
    public async Task Butun_malzemeler_varsa_yalnizca_omlet_listelenir()
    {
        var sonuc = await servis.YapilabilirTarifleriBulAsync(["yumurta", "tuz"], Iptal);

        Assert.Equal("Omlet", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public async Task Tuz_eksikse_omlet_listelenmez()
    {
        var sonuc = await servis.YapilabilirTarifleriBulAsync(["yumurta"], Iptal);

        Assert.DoesNotContain(sonuc, tarif => tarif.Ad == "Omlet");
    }

    [Fact]
    public async Task Bos_malzeme_listesiyle_hicbir_tarif_listelenmez()
    {
        Assert.Empty(await servis.YapilabilirTarifleriBulAsync([], Iptal));
    }

    [Fact]
    public async Task Fazladan_malzeme_omlet_onerisini_engellemez()
    {
        var sonuc = await servis.YapilabilirTarifleriBulAsync(["yumurta", "tuz", "domates"], Iptal);

        Assert.Equal("Omlet", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public async Task Buyuk_harfli_malzeme_adi_eslesir()
    {
        var sonuc = await servis.YapilabilirTarifleriBulAsync(["YUMURTA", "tuz"], Iptal);

        Assert.Equal("Omlet", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public async Task Yeni_malzeme_duzeltilmis_adiyla_depoya_yazilir()
    {
        var sonuc = await servis.MalzemeEkleAsync("  domates  ", Iptal);

        Assert.Equal("domates", Assert.IsType<Basarili<Malzeme>>(sonuc).Deger.Ad);
        Assert.Contains(new Malzeme("domates"), malzemeler.Kayitlar);
    }

    [Fact]
    public async Task Bos_malzeme_adi_reddedilir()
    {
        Assert.IsType<Hatali<Malzeme>>(await servis.MalzemeEkleAsync(" ", Iptal));
        Assert.Equal(4, malzemeler.Kayitlar.Count);
    }

    [Fact]
    public async Task Buyuk_harf_farkiyla_tekrarlanan_malzeme_reddedilir()
    {
        Assert.IsType<Hatali<Malzeme>>(await servis.MalzemeEkleAsync("TUZ", Iptal));
        Assert.Equal(4, malzemeler.Kayitlar.Count);
    }

    [Fact]
    public async Task Bos_tarif_adi_reddedilir()
    {
        Assert.IsType<Hatali<Tarif>>(await servis.TarifEkleAsync(" ", ["tuz"], Iptal));
    }

    [Fact]
    public async Task Malzemesi_olmayan_tarif_reddedilir()
    {
        Assert.IsType<Hatali<Tarif>>(await servis.TarifEkleAsync("Salata", [" "], Iptal));
    }

    [Fact]
    public async Task Kayitsiz_malzeme_ile_tarif_kaydedilemez_ve_olay_yayinlanmaz()
    {
        bool olayYayinlandi = false;
        servis.TarifEklendi += _ => olayYayinlandi = true;

        var sonuc = await servis.TarifEkleAsync("Salata", ["domates"], Iptal);

        Assert.Contains("domates", Assert.IsType<Hatali<Tarif>>(sonuc).Neden);
        Assert.Equal(2, tarifler.Kayitlar.Count);
        Assert.False(olayYayinlandi);
    }

    [Fact]
    public async Task Sinira_esit_tarif_kaydedilir_ve_olayda_ayni_tarif_bildirilir()
    {
        Tarif? bildirilen = null;
        servis.TarifEklendi += tarif => bildirilen = tarif;

        var sonuc = await servis.TarifEkleAsync("Yumurtalı ekmek", ["YUMURTA", "ekmek"], Iptal);

        var kayit = Assert.IsType<Basarili<Tarif>>(sonuc).Deger;
        Assert.Same(kayit, bildirilen);
        Assert.Equal(["yumurta", "ekmek"], kayit.GerekliMalzemeler.Select(malzeme => malzeme.Ad));
        Assert.Contains(kayit, tarifler.Kayitlar);
    }

    [Fact]
    public async Task Siniri_asan_tarif_reddedilir()
    {
        var sonuc = await servis.TarifEkleAsync("Karışık tost", ["ekmek", "peynir", "tuz"], Iptal);

        Assert.Contains("en fazla 2", Assert.IsType<Hatali<Tarif>>(sonuc).Neden);
        Assert.Equal(2, tarifler.Kayitlar.Count);
    }

    [Fact]
    public async Task Ayni_tarif_adi_ikinci_defa_kaydedilmez()
    {
        Assert.IsType<Hatali<Tarif>>(await servis.TarifEkleAsync(" OMLET ", ["yumurta"], Iptal));
        Assert.Equal(2, tarifler.Kayitlar.Count);
    }

    [Fact]
    public async Task Tarifler_ada_gore_siralanir()
    {
        tarifler.Kayitlar = [.. tarifler.Kayitlar.Reverse()];

        var sonuc = await servis.TarifleriListeleAsync(Iptal);

        Assert.Equal(["Omlet", "Peynirli tost"], sonuc.Select(tarif => tarif.Ad));
    }

    [Fact]
    public async Task Kullanim_raporu_malzemenin_kac_tarifte_bulundugunu_sayar()
    {
        await servis.TarifEkleAsync("Yumurtalı ekmek", ["yumurta", "ekmek", "EKMEK"], Iptal);

        var rapor = await servis.MalzemeKullanimiAsync(Iptal);

        Assert.Equal(
            [new("ekmek", 2), new("yumurta", 2), new("peynir", 1), new("tuz", 1)],
            rapor);
    }

    [Fact]
    public async Task Iptal_edilen_istek_depo_cagrisina_iletilir()
    {
        using var kaynak = new CancellationTokenSource();
        await kaynak.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servis.TarifleriListeleAsync(kaynak.Token));
    }

    [Fact]
    public async Task Virgullu_malzeme_reddedilir_ve_depo_degismez()
    {
        var sonuc = await servis.MalzemeEkleAsync("tuz, biber", Iptal);

        Assert.IsType<Hatali<Malzeme>>(sonuc);
        Assert.Equal(4, malzemeler.Kayitlar.Count);
    }

    [Fact]
    public async Task Turkce_buyuk_harflerle_peynirli_tost_bulunur()
    {
        var sonuc = await servis.YapilabilirTarifleriBulAsync(["PEYNİR", "EKMEK"], Iptal);

        Assert.Equal("Peynirli tost", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public async Task Ispanak_noktasiz_i_ile_tekrar_kaydedilemez()
    {
        Assert.IsType<Basarili<Malzeme>>(await servis.MalzemeEkleAsync("ıspanak", Iptal));
        Assert.IsType<Hatali<Malzeme>>(await servis.MalzemeEkleAsync("ISPANAK", Iptal));
    }

    [Fact]
    public async Task Kullanilmayan_malzeme_raporda_sifir_ile_gosterilir()
    {
        await servis.MalzemeEkleAsync("biber", Iptal);

        var rapor = await servis.MalzemeKullanimiAsync(Iptal);

        Assert.Contains(new MalzemeKullanim("biber", 0), rapor);
    }

    [Fact]
    public async Task Rapor_ayni_sonucla_daha_az_bellek_ayirir()
    {
        tarifler.Kayitlar = Enumerable.Range(1, 1000)
            .Select(i => new Tarif($"Tarif {i}", [new("peynir"), new("PEYNİR"), new("ekmek")]))
            .ToArray();

        // BellekDeposu tamamlanmış Task döndürür. Ölçüm boyunca iş parçacığı değişmez.
        _ = EskiRapor();
        _ = await servis.MalzemeKullanimiAsync(Iptal);

        long baslangic = GC.GetAllocatedBytesForCurrentThread();
        var eski = EskiRapor();
        long once = GC.GetAllocatedBytesForCurrentThread() - baslangic;

        baslangic = GC.GetAllocatedBytesForCurrentThread();
        var yeni = await servis.MalzemeKullanimiAsync(Iptal);
        long sonra = GC.GetAllocatedBytesForCurrentThread() - baslangic;

        cikti.WriteLine($"Önce {once} bayt, sonra {sonra} bayt.");
        Assert.Equal<MalzemeKullanim>(eski, yeni);
        Assert.Contains(new MalzemeKullanim("peynir", 1000), yeni);
        Assert.True(sonra < once, $"Önce {once}, sonra {sonra} bayt.");
    }

    private static readonly StringComparer Karsilastirici = StringComparer.Create(
        System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);

    private MalzemeKullanim[] EskiRapor()
    {
        var kullanimlar = tarifler.Kayitlar
            .SelectMany(tarif => tarif.GerekliMalzemeler.Select(malzeme => malzeme.Ad).Distinct(Karsilastirici))
            .ToLookup(ad => ad, Karsilastirici);

        return malzemeler.Kayitlar.Select(malzeme => malzeme.Ad)
            .Distinct(Karsilastirici)
            .Select(ad => new MalzemeKullanim(ad, kullanimlar[ad].Count()))
            .OrderByDescending(kullanim => kullanim.TarifSayisi)
            .ThenBy(kullanim => kullanim.Ad, Karsilastirici)
            .ToArray();
    }

    public void Dispose() => servis.Dispose();

    private sealed class BellekDeposu<T> : IDepo<T>
    {
        public IReadOnlyList<T> Kayitlar { get; set; } = [];

        public Task<IReadOnlyList<T>> OkuAsync(CancellationToken iptal)
        {
            iptal.ThrowIfCancellationRequested();
            return Task.FromResult(Kayitlar);
        }

        public Task YazAsync(IReadOnlyList<T> ogeler, CancellationToken iptal)
        {
            iptal.ThrowIfCancellationRequested();
            Kayitlar = ogeler.ToArray();
            return Task.CompletedTask;
        }
    }
}
