# ADR 0002: UI temasının ScriptableObject ile yönetimi

- **Durum:** Kabul edildi
- **Tarih:** 2026-12-04

## Bağlam

UI renkleri ve fontu sahne/prefab içinde obje obje elle veriliyordu. Görsel kimliği değiştirmek onlarca objeyi tek tek düzeltmeyi gerektiriyordu ve sahne ile prefab'lar arasında renk tutarsızlıkları oluşuyordu (ör. aynı yüzey rengi için farklı değerler).

## Karar

Tüm UI görsel değerleri tek bir `UITheme` ScriptableObject asset'inde (`Assets/_DriftGame/Data/UI/UITheme.asset`) tutulur:

- **Renk rolleri:** `Primary`, `Surface`, `SurfaceRaised`, `TextMain`, `TextMuted`, `TextOnPrimary`, `Locked`
- **Font:** `TMP_FontAsset`

Objeler değeri doğrudan değil **rol üzerinden** alır:

- `ThemedGraphic`: bir `Graphic`'in (Image, TMP metin, `SlantedButtonGraphic`) rengini role göre ayarlar.
- `ThemedFont`: bir `TMP_Text`'in fontunu temadan alır.

Kurallar:

1. Sahnede veya prefab'da elle renk/font verilmez.
2. Yeni rol enum'a **her zaman sona** eklenir; aksi halde kayıtlı rol numaraları kayar.
3. Dinamik değişen durum renkleri (ör. araç durumu) ilgili bileşen içinden `UITheme.Get(role)` ile alınır (`VehicleStatusLabel`).
4. Yeni bir TMP metin oluşturulduğunda `ThemedFont` eklenir. Yeni objelerin varsayılan fontu için `TMP Settings` içindeki Default Font Asset da tema fontuyla aynı tutulur.

## Alternatifler

- **Yalnızca TMP Settings'teki varsayılan font:** Tek noktadan değişir ama renkleri kapsamaz ve fontu açıkça bir temaya bağlamaz.
- **Her objede elle ayar:** Mevcut durum; tutarsızlık ve bakım maliyeti yüksek.
- **Birden çok tema asset'i (açık/koyu, marka paketleri):** Şimdilik gereksiz. Mimari buna izin verir (bileşenler tema referansını Inspector'dan alır); ihtiyaç doğarsa ayrı ADR ile ele alınır.

## Sonuçlar

- (+) Görsel kimlik tek yerden değişir.
- (+) Sahne/prefab renk tutarsızlığı biter.
- (−) Her bileşen tema asset'ine referans taşır. Editörde `Reset()` ile otomatik doldurulur, ama çalışma zamanında yüklenen UI'da referans elle bağlanmalıdır.
- (−) Rol seti büyüdükçe disiplin gerekir; "tek seferlik özel renk" için rol eklemek yerine rolün gerçekten tekrar kullanılıp kullanılmayacağı sorgulanmalıdır.
