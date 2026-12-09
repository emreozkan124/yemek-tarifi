using Cekirdek;

namespace Testler;

public class TarifServisiTestleri
{
    private readonly TarifServisi tarifServisi = new();

    [Fact]
    public void Butun_malzemeler_varsa_yalnizca_omlet_listelenir()
    {
        var tarifler = tarifServisi.YapilabilirTarifleriBul(["yumurta", "tuz"]);

        Assert.Equal("Omlet", Assert.Single(tarifler).Ad);
    }

    [Fact]
    public void Tuz_eksikse_omlet_listelenmez()
    {
        var tarifler = tarifServisi.YapilabilirTarifleriBul(["yumurta"]);

        Assert.DoesNotContain(tarifler, tarif => tarif.Ad == "Omlet");
    }

    [Fact]
    public void Bos_malzeme_listesiyle_hicbir_tarif_listelenmez()
    {
        var tarifler = tarifServisi.YapilabilirTarifleriBul([]);

        Assert.Empty(tarifler);
    }

    [Fact]
    public void Fazladan_malzeme_omlet_onerisini_engellemez()
    {
        var tarifler = tarifServisi.YapilabilirTarifleriBul(["yumurta", "tuz", "domates"]);

        Assert.Equal("Omlet", Assert.Single(tarifler).Ad);
    }

    [Fact]
    public void Buyuk_harfli_malzeme_adi_eslesir()
    {
        var tarifler = tarifServisi.YapilabilirTarifleriBul(["YUMURTA", "tuz"]);

        Assert.Equal("Omlet", Assert.Single(tarifler).Ad);
    }
}
