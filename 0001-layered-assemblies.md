# ADR 0001: Katmanlı assembly yapısı

- **Durum:** Kabul edildi
- **Tarih:** 2026-12-04

## Bağlam

Tüm kod varsayılan `Assembly-CSharp` içinde derleniyordu. Bu durumda:

- Her küçük değişiklik tüm kodu yeniden derletir; proje büyüdükçe iterasyon yavaşlar.
- Katmanlar arası bağımlılığı derleyici engelleyemez; veri sınıfları kazara UI koduna bağlanabilir.
- Sürüş (Gameplay) katmanı eklendiğinde hangi kodun neyi bilebileceği belirsiz kalır.

## Karar

Kod Assembly Definition'larla katmanlara ayrılır:

| Assembly | İçerik | Bağımlılıkları |
|---|---|---|
| `DriftGame.Data` | `VehicleDefinition` gibi veri tanımları | (yok) |
| `DriftGame.Frontend` | Boot, Garage, koleksiyon, UI teması | `DriftGame.Data`, TextMeshPro, uGUI |

Kurallar:

1. Bağımlılık tek yönlüdür; `Data` hiçbir üst katmanı referans etmez.
2. Tüm asmdef'lerde **Auto Referenced kapalıdır**, yani `Assembly-CSharp` bu assembly'leri görmez.
3. `Assembly-CSharp` içine proje kodu yazılmaz. Bir script `Assembly-CSharp`'ye düşüyorsa yanlış klasördedir.
4. Yeni katmanlar (ör. `DriftGame.Gameplay`, `DriftGame.Services`) kendi asmdef'iyle eklenir ve yalnızca ihtiyacı olan alt katmanları referans eder.

## Sonuçlar

- (+) Katman ihlalleri derleme hatası olarak yakalanır.
- (+) Değişmeyen assembly'ler yeniden derlenmez, iterasyon hızlanır.
- (+) Saf mantık ileride test assembly'sinden referans edilebilir.
- (−) Her yeni klasör/katman için asmdef ve referans bakımı gerekir.
- (−) Scriptleri taşırken `.meta` dosyası korunmalıdır; aksi halde sahne ve asset referansları kopar.
