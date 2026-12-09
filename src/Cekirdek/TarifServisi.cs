namespace Cekirdek;

public sealed class TarifServisi
{
    private readonly Tarif[] ornekTarifler =
    [
        new("Omlet", [new("yumurta"), new("tuz")]),
        new("Peynirli tost", [new("ekmek"), new("peynir")]),
    ];

    public IReadOnlyList<Tarif> YapilabilirTarifleriBul(IEnumerable<string> eldekiMalzemeler)
    {
        ArgumentNullException.ThrowIfNull(eldekiMalzemeler);

        var malzemeAdlari = new HashSet<string>(
            eldekiMalzemeler.Select(ad => ad.Trim()),
            StringComparer.OrdinalIgnoreCase);

        
        return ornekTarifler
            .Where(tarif => tarif.GerekliMalzemeler.All(malzeme => malzemeAdlari.Contains(malzeme.Ad)))
            .ToArray();
    }
}
