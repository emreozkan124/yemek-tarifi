using Cekirdek;
using Microsoft.Extensions.Logging;

namespace Uygulama;

public sealed class Menu(TarifServisi tarifServisi, ILogger<Menu> gunluk)
{
    public void Calistir(CancellationToken iptal)
    {
        gunluk.LogInformation("Uygulama başladı");

        while (!iptal.IsCancellationRequested)
        {
            Console.WriteLine();
            Console.WriteLine("1) Elimdeki malzemelerle yapılabilecek tarifleri göster");
            Console.WriteLine("0) Çıkış");
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine()?.Trim();
            if (secim is null or "0")
                break;

            switch (secim)
            {
                case "1":
                    TarifleriGoster();
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }
        }

        gunluk.LogInformation("Uygulama kapanıyor");
    }

    private void TarifleriGoster()
    {
        Console.Write("Malzemeleri virgülle ayırarak yazın: ");
        string? girdi = Console.ReadLine();
        if (girdi is null)
            return;

        string[] malzemeler = girdi.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        IReadOnlyList<Tarif> tarifler = tarifServisi.YapilabilirTarifleriBul(malzemeler);

        if (tarifler.Count == 0)
        {
            Console.WriteLine("Bu malzemelerle yapılabilecek tarif bulunamadı.");
            return;
        }

        foreach (Tarif tarif in tarifler)
            Console.WriteLine(tarif.Ad);
    }
}
