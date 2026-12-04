# DriftKing

Android hedefli mobil drift oyunu. Unity 6 + URP.

**Şu anki durum (v0.3.0):** Boot → Garage akışı, araç koleksiyonu (filtre, sıralama, seçim) ve 3D araç inceleme çalışıyor. Sürüş henüz yok.

## Gereksinimler

- Unity **6000.6.5f1** (`ProjectSettings/ProjectVersion.txt`)
- Android Build Support (IL2CPP, ARM64)
- **Git LFS**: FBX, PNG, PSD gibi ikili dosyalar LFS ile tutulur. Klonlamadan önce bir kez `git lfs install` çalıştır.

## Çalıştırma

1. `git lfs install`, ardından repoyu klonla.
2. Projeyi Unity Hub ile aç (ilk açılış Library'yi yeniden üretir, birkaç dakika sürer).
3. `Assets/_DriftGame/Scenes/Boot.unity` sahnesini aç ve Play'e bas.
4. Build alırken Build Profiles → Scene List içinde `Boot` ve `Garage` sahneleri **sırayla** etkin olmalı.

Android paket kimliği: `com.rabagames.driftking`

## Klasör haritası

```
Assets/_DriftGame/
  Art/            Oyun için üretilen görsel içerik
  Data/           ScriptableObject asset'leri (araçlar, UI teması)
  Prefabs/UI/     Tekrar kullanılan UI prefab'ları
  Scenes/         Boot, Garage
  Scripts/
    Data/         DriftGame.Data assembly (VehicleDefinition)
    Frontend/     DriftGame.Frontend assembly (Boot, Garage, koleksiyon, tema)
  ThirdParty/     Harici paketler (kendi kodumuz bunların içine yazılmaz)
```

## Mimari kurallar

- **Bağımlılık yönü tek yönlüdür:** `Frontend → Data`. `Data` hiçbir katmanı bilmez. Kural asmdef ile derleyici tarafından zorlanır (bkz. [ADR 0001](docs/adr/0001-layered-assemblies.md)).
- **UI renk ve fontu tema üzerinden gelir.** Sahnede veya prefab'da elle renk/font verme; `ThemedGraphic` ve `ThemedFont` kullan (bkz. [ADR 0002](docs/adr/0002-ui-theme-scriptable-object.md)).
- **Asset'ler `.meta` dosyalarıyla birlikte taşınır.** Dosya taşıma ve silme işlemlerini Unity'nin Project penceresinden yap, dosya yöneticisinden değil.
- **Yeni üçüncü parti içerik** `ThirdParty/` altına girer.

## Çalışma düzeni

- Dal adları: `feat/...`, `fix/...`, `chore/...`. Doğrudan `main`'e commit yok, PR ile birleşir.
- Commit mesajları [Conventional Commits](https://www.conventionalcommits.org/) biçimindedir: `feat(ui): ...`, `chore: ...`.
- Önemli mimari kararlar `docs/adr/` altında kısa kayıtlar olarak tutulur.

## Planlanan işler

1. Sürümlü JSON kayıt sistemi (`ISaveService`), PlayerPrefs'ten çıkış
2. Koleksiyon mantığının saf C#'a çıkarılması + EditMode testleri
3. Garaj durum makinesi ve yerelleştirme altyapısı
4. Sürüş prototipi (ayrı sahne, ayrı assembly)

## Üçüncü parti içerik

- HellaFlush Drift Car (Free): lisans koşullarını Asset Store sayfasından doğrula, yayın öncesi bu satırı kesin bilgiyle güncelle.
- TextMesh Pro: Unity paketi (yalnızca Essentials içe aktarılmıştır).
