# Yemek Tarifi ve Malzeme

Elindeki malzemelerle yapabileceğin yemekleri gösteren C# konsol uygulaması. Malzemeleri kayıt altına alabilir, bu malzemelerden bir tarif oluşturabilir ve tariflerin hangi malzemeleri kullandığını görebilirsin.

**Alan** — Yemek Tarifi ve Malzeme  
**Geliştiren** — emreozkan124

İleri Programlama I (C# · .NET 10) dönem projesi.

## Çalıştırma

.NET 10 SDK ile proje klasöründe aşağıdaki komutları çalıştır.

```powershell
dotnet build
dotnet test
dotnet run --project src/Uygulama
```

## Örnek kullanım

1. Menüde `2` ile `yumurta` malzemesini ekle. Aynı seçeneği kullanarak `tuz` malzemesini ekle.
2. `3` ile tarif adını `Omlet`, malzemelerini `yumurta, tuz` olarak gir.
3. `1` ile elindeki malzemeler olarak `yumurta, tuz` yaz. Uygulama `Omlet (yumurta, tuz)` satırını gösterir. Yalnızca `yumurta` ile bu tarif önerilmez.
4. `4` tarifleri, `5` kayıtlı malzemeleri ada göre sıralar. `6` her malzemenin kaç tarifte yer aldığını gösterir. `0` uygulamayı kapatır.

İlk açılışta kayıt listeleri boştur. Uygulama kayıtları çalışma klasörüne göre `veri/Malzeme.json` ve `veri/Tarif.json` dosyalarında saklar. Tarifte kullanılacak malzeme adlarının önce kaydedilmesi gerekir. Malzeme adları baştaki ve sondaki boşluklardan arındırılır ve Türkçe büyük-küçük harf kurallarına göre karşılaştırılır. Örneğin `PEYNİR` ile `peynir` eşleşir. Virgül liste ayırıcıdır. Her malzemeyi ayrı kaydet. Kullanılmayan malzemeler raporda 0 tarif olarak görünür.

## Proje yapısı

| Proje | Görevi |
| --- | --- |
| `Cekirdek` | Tarif ve malzeme kayıtları, doğrulama, öneri ve LINQ raporları |
| `Altyapi` | Tarif ve malzemeler için ortak JSON depo uygulaması |
| `Uygulama` | Konsol menüsü, yapılandırma ve bağımlılık kayıtları |
| `Testler` | 22 proje testi ve 5 şablon testi |

`TarifServisi` iki kayıt türüne `IDepo<T>` üzerinden erişir. Depo çağrıları asenkrondur ve iptal isteği depoya iletilir. Boş ad, yinelenen kayıt, kayıtsız malzeme ve sınırı aşan tarif gibi hatalar `Sonuc<T>` ile menüye döner. Başarıyla saklanan tarif için servis `TarifEklendi` olayını yayımlar ve menü kullanıcıya bildirim gösterir.

`src/Uygulama/appsettings.json` içindeki `Tarif:EnFazlaMalzeme` ayarı, bir tarife eklenebilecek farklı malzeme sayısını belirler. Varsayılan sınır 12’dir.

Yapay zekâ kullanım kaydı [YAPAY-ZEKA.md](YAPAY-ZEKA.md) dosyasında yer alır.

## Artı puan

14. hafta kapsamında menüdeki 6. seçeneğin bellek kullanımını iyileştirdim.
`TarifServisi.MalzemeKullanimiAsync` eskiden her tarif için ayrı bir küme oluşturuyor ve tüm kullanımları grupluyordu.
Yeni sürüm bir sözlükte sayıları tutuyor ve her tarif için aynı kümeyi temizleyip yeniden kullanıyor.

Aşağıdaki komut 1.000 tarifle eski ve yeni raporu karşılaştırır. Test, iki yöntemi ısıttıktan sonra aynı iş parçacığında ayrılan baytları ölçer. JSON okuma ölçüme dahil değildir. Sonuçlar farklıysa veya yeni yöntem daha az bellek ayırmazsa test başarısız olur. Ayrıntılı çıktıda iki bayt değerini görebilirsiniz.

```powershell
dotnet test --filter "FullyQualifiedName~Rapor_ayni_sonucla" --logger "console;verbosity=detailed"
```
