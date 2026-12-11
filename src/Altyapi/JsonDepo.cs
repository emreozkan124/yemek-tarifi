using System.Text.Encodings.Web;
using System.Text.Json;
using Cekirdek;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Altyapi;

// IDepo<T>'nin dosya sürümü: her tip kendi JSON dosyasında durur
// (Rezervasyon → veri/Rezervasyon.json). Kayıt tipleriniz record olursa
// System.Text.Json onları kurucularıyla okur.
public sealed class JsonDepo<T> : IDepo<T>
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada ı gibi değil, ı olarak dursun
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _klasor;
    private readonly string _dosya;
    private readonly ILogger<JsonDepo<T>> _gunluk;

    public JsonDepo(IOptions<DepoAyarlari> ayarlar, ILogger<JsonDepo<T>> gunluk)
    {
        ArgumentNullException.ThrowIfNull(ayarlar);
        _klasor = ayarlar.Value.Klasor;
        _dosya = Path.Combine(_klasor, $"{typeof(T).Name}.json");
        _gunluk = gunluk;
    }

    public async Task<IReadOnlyList<T>> OkuAsync(CancellationToken iptal = default)
    {
        iptal.ThrowIfCancellationRequested();
        if (!File.Exists(_dosya))
        {
            _gunluk.LogInformation("{Dosya} henüz yok; boş liste dönülüyor", _dosya);
            return [];
        }

        await using var akis = File.Open(_dosya, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        var ogeler = await JsonSerializer.DeserializeAsync<List<T>>(akis, Secenekler, iptal);
        return ogeler ?? [];
    }

    public async Task YazAsync(IReadOnlyList<T> ogeler, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(ogeler);
        iptal.ThrowIfCancellationRequested();
        Directory.CreateDirectory(_klasor);
        string geciciDosya = Path.Combine(_klasor, $"{Guid.NewGuid():N}.tmp");

        try
        {
            await using (var akis = File.Create(geciciDosya))
            {
                await JsonSerializer.SerializeAsync(akis, ogeler, Secenekler, iptal);
            }

            iptal.ThrowIfCancellationRequested();
            File.Move(geciciDosya, _dosya, overwrite: true);
        }
        finally
        {
            File.Delete(geciciDosya);
        }
        _gunluk.LogInformation("{Sayi} kayıt {Dosya} dosyasına yazıldı", ogeler.Count, _dosya);
    }
}
