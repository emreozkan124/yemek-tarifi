# Yapay Zekâ Kullanım Günlüğü

**Proje** — Yemek Tarifi ve Malzeme  
**Aşama** — Ara teslim ve son teslim hazırlığı

Projenin katman yapısı, JSON deposu, örnek testleri ve GitHub Actions ayarları ders şablonundan geldi. ChatGPT desteğini tarif eşleştirme özelliğini ve bu özelliğin testlerini eklerken, ayrıca GitHub’a yükleme adımlarında kullandım.

| Tarih | Araç | Ne istedim? | Ne aldım? | Neyi kullandım ve neden? | Nasıl doğruladım? |
| --- | --- | --- | --- | --- | --- |
| 09.12.2026 | ChatGPT | Elimdeki malzemeleri kullanarak yapılabilecek tarifleri gösteren bir özellik hazırlamasını istedim. | `Tarif` ve `Malzeme` kayıtları, eşleştirme servisi ve mevcut konsol menüsüne bir seçenek eklendi. | Bir tarifi önermek için gerekli bütün malzemelerin elde bulunması kuralını kullandım. İlk sürümü malzeme adlarıyla sınırlayıp gram ve adet hesabını sonraya bıraktım. | Çalışma ortamında dört proje hatasız derlendi. `yumurta, tuz` ile Omlet listelendi, yalnızca `yumurta` ile tarif bulunamadı. |
| 09.12.2026 | ChatGPT | Tarif eşleştirmesi için beş birim testi hazırlamasını istedim. | Tam eşleşme, eksik malzeme, boş liste, fazladan malzeme ve büyük harfli giriş için testler hazırladı. | Beş yeni testi şablondaki testlerle birlikte kullandım. | Bilgisayarımda `dotnet test` çalıştırdım ve 10 testin tamamı geçti. |
| 09.12.2026 | ChatGPT | Dosyaları GitHub’a gönderirken yardım istedim. | Repoyu ayrı bir klasöre klonlamamı ve yalnızca değişen proje dosyalarını taşımamı önerdi. | Repoyu klonladım, dosyaları kopyaladım ve değişiklikleri `main` dalına gönderdim. | GitHub’da `22ca8b1` commit’inin Actions kontrolünde yeşil tik aldığını gördüm. |
| 11.12.2026 | ChatGPT | Kılavuzdaki son teslim şartlarına göre ara teslim uygulamasını geliştirmesini istedim. | Tarif ve malzeme için iki JSON deposu, asenkron servis işlemleri, bir tarif ekleme olayı, LINQ sorguları ve tarif başına malzeme sınırı eklendi. | Mevcut jenerik depo arayüzü ve sonuç tipleri kullanıldı. Sabit örnek tarifler yerine menüden girilen kayıtlar kullanıldı. JSON yazımı tamamlanana kadar eski dosyanın korunması için geçici dosya kullanıldı. | ChatGPT çalışma ortamında dört proje derlendi. Uygulama kapatılıp tekrar açıldığında kayıtlar okundu. Yapılabilir ve yapılamayan tarifler, kayıtsız malzeme ve yapılandırmadaki malzeme sınırı konsoldan denendi. |
| 11.12.2026 | ChatGPT | Yeni iş kurallarını ve önceki eşleştirme davranışını test etmesini istedim. | Beş mevcut alan testi asenkron servise uyarlandı ve 12 alan testi eklendi. | Servis testleri bellek deposuyla çalıştırıldı. Başarılı kayıt, sınır değer, hatalı girdi, olay, sıralama, kullanım raporu ve iptal durumları sınandı. | ChatGPT çalışma ortamında 17 alan testi ve 5 şablon testi olmak üzere 22 test geçti. |
| 16.12.2026 | ChatGPT | Kılavuza göre eksikleri inceleyip gerekli düzeltmeleri yapmasını istedim. | Türkçe ad eşleştirmesi, virgül kontrolü, kullanılmayan malzemelerin raporlanması ve dört test eklendi. | Önceden ayrı kaydedilen eşdeğer adlar için ilk kayıt kullanıldı. JSON dosyaları değiştirilmedi. Silme ve düzenleme kapsam dışında bırakıldı. | Kod ve test beklentileri karşılaştırıldı. Bu ortamda .NET SDK olmadığı için testler çalıştırılmadı. |
| 16.12.2026 | ChatGPT | Ara teslim slaytını projeyle karşılaştırıp eksikleri gidermesini istedim. | Kullanım raporunda sözlük ve yeniden kullanılan küme önerildi. | Eski algoritma yalnızca karşılaştırma testinde tutuldu. Dosya okuma maliyeti ölçüm dışında bırakıldı. | 1.000 tarifte sonuç eşitliğini, yinelenen peynirin tek sayılmasını ve ayrılan baytların azalmasını denetleyen test eklendi. Yerel SDK bulunmadığından çalıştırma kontrolü GitHub Actions'a bırakıldı. |

## Değişiklik isteği

Son teslimden sonra açılacak değişiklik isteğine ait yapay zekâ kullanım kaydını bu bölüme ekleyeceğim.
