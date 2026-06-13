# UPSTREAM_SYNC.md — Upstream senkron haritası ve günlüğü

Orijinal repodan (Triky313/AlbionOnline-StatisticsAnalysis) neyi nereye taşıdığımızın
ve en son ne zamana kadar senkron olduğumuzun canlı kaydı. Her senkrondan sonra GÜNCELLENİR.
(Senkron işleri v1.0.0 SONRASINA bırakıldı; tablo şimdiden doldurulmaya başlanır.)

---

## 1. Upstream referansı
- Repo: Triky313/AlbionOnline-StatisticsAnalysis (GPL-3.0)
- Yerel yol: `./reference/upstream/`
- Takip edilen dal: `main`
- **Global baseline commit (en son tam senkron):** `8f1f4efcdba2dad19a839e64c2173d68d890da33` (2026-06-13)

> Diff: `git -C reference/upstream diff <baseline>..origin/main -- <yol>`

---

## 2. Modül eşleme tablosu
Upstream yolları ilk ANALİZ adımında bulunup doldurulacak.

| Modül              | Upstream yolu (kaynak) | Bizdeki yol (hedef)                  | Son senkron commit | Not |
|--------------------|------------------------|--------------------------------------|--------------------|-----|
| Dashboard          | [analiz edilecek]      | src/Core.Upstream/Dashboard/         | __________         |     |
| Logging            | [analiz edilecek]      | src/Core.Upstream/Logging/           | __________         |     |
| Dungeons           | [analiz edilecek]      | src/Core.Upstream/Dungeons/          | __________         |     |
| Damage Meter       | [analiz edilecek]      | src/Core.Upstream/DamageMeter/       | __________         |     |
| Trade Monitoring   | [analiz edilecek]      | src/Core.Upstream/TradeMonitoring/   | __________         |     |
| Open World         | [analiz edilecek]      | src/Core.Upstream/OpenWorld/         | __________         |     |
| Gathering          | [analiz edilecek]      | src/Core.Upstream/Gathering/         | __________         |     |
| Crafting           | [analiz edilecek]      | src/Core.Upstream/Crafting/          | __________         |     |
| Party              | [analiz edilecek]      | src/Core.Upstream/Party/             | __________         |     |
| Guild              | [analiz edilecek]      | src/Core.Upstream/Guild/             | __________         |     |
| Map History        | [analiz edilecek]      | src/Core.Upstream/MapHistory/        | __________         |     |
| Player Information | [analiz edilecek]      | src/Core.Upstream/PlayerInformation/ | __________         |     |
| Settings           | [analiz edilecek]      | src/App/Settings/                    | __________         |     |

---

## 3. Özellikle izlenecek alanlar (her oyun yamasında değişebilir)
Bunlar özellik değil VERİ/PROTOKOL tanımlarıdır; en sık güncellenen kısımdır.
| Alan | Upstream yolu |
|------|----------------|
| Photon event kodları / index'leri      | __________ |
| Photon operation kodları / index'leri  | __________ |
| Paket parse/handler eşlemeleri         | __________ |
| Item / data dump, ID eşlemeleri        | __________ |

---

## 4. Senkron günlüğü (en yeni üstte)
| Tarih      | Upstream commit | Etkilenen modül(ler) | Ne değişti / ne yapıldı | Build/Test |
|------------|-----------------|----------------------|-------------------------|------------|
| YYYY-AA-GG | __________      |                      |                         | ✅ / ❌    |

---

## 5. Hızlı senkron prosedürü
1. `git -C reference/upstream fetch`
2. baseline'dan ilgili yola daraltarak diff al
3. analiz et + onay bekle
4. bizim mimarimize çevir/uygula (MOD A)
5. build + test
6. bu dosyadaki commit'leri ve sync log'u güncelle
