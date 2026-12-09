# Yemek Tarifi ve Malzeme

Elindeki malzemelere göre yapabileceğin yemekleri gösteren bir C# konsol uygulaması. Ara teslim sürümünde omlet ve peynirli tost olmak üzere iki örnek tarif var. Bir tarifin önerilmesi için gereken tüm malzemelerin listede bulunması yeterli.

İleri Programlama I (C# · .NET 10) dönem projesi.

## Çalıştırma

.NET 10 SDK gerekir. Proje klasöründe aşağıdaki komutları çalıştır.

```
dotnet test
dotnet run --project src/Uygulama
```

Menüde `1` seçip `yumurta, tuz` yazdığında Omlet listelenir. `0` uygulamayı kapatır.

## Proje yapısı

| Proje | Görevi |
| --- | --- |
| `Cekirdek` | Tarif ve malzeme kayıtları ile eşleştirme kuralı |
| `Altyapi` | Şablondaki JSON dosya deposu |
| `Uygulama` | Konsol menüsü ve bağımlılık kayıtları |
| `Testler` | Şablon testleri ve tarif eşleştirme testleri |

Yapay zekâ kullanım kaydı [YAPAY-ZEKA.md](YAPAY-ZEKA.md) dosyasında yer alır.
