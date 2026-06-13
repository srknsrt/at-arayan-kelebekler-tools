# WORKPLAN.md — At Arayan Kelebekler Tools yol haritası

Claude Code bu sırayı takip eder. `docs/` altında durur.

---

## Oturum & token protokolü (önce oku)
- Claude senin Pro kalan kotanı canlı göremez.
- Oturum başında kullanıcıya kalan kotayı/sıfırlanma süresini SOR.
- Aşağıdaki efor tahminlerine göre bu oturumda hangi (alt)görevin biteceğini öner.
- Bitmeyecekse BAŞLAMA: daha küçük görev öner veya "şu kadar sonra başlayalım" de. Yarım iş bırakma.

## Efor tahmini nasıl okunmalı
Token tüketimi kesin tahmin edilemez (hata, dosya boyutu, build döngüsü değiştirir). 3 kademe:
- 🟢 Küçük: tek oturumda rahat biter
- 🟡 Orta: tek oturum, dolu geçebilir
- 🔴 Büyük: tek oturuma sığmayabilir → atomik alt-görevlere bölünür
Sıralama önce bağımlılığa saygı duyar; aynı kademe içinde küçükten büyüğe gidilir. Kademeler analiz sonrası netleşir.

---

## FAZ 0 — Temel (önce bunlar; çoğu modülün ön koşulu)
- F0.1 ✅ Proje iskeleti + boş WPF uygulaması, **siyah arka planlı** ana pencere, uygulama adı, derlenebilir.
- F0.2 ✅ .exe build/paketleme zinciri çalışır durumda (çıktı alınabiliyor).
- F0.3 ✅ i18n altyapısı (resource tabanlı, İngilizce varsayılan), dil seçimine hazır.
- F0.4 ✅ Paket yakalama çekirdeği + Photon parse hattı (socket + Npcap).
- F0.5 ✅ Event/operation/index ve oyun verisi tanımları (data eşlemeleri).
- F0.6 ✅ **Settings** (sunucu seçimi, yakalama modu socket/Npcap, dil seçimi).

## FAZ 1 — Veri modülleri (çekirdek bittikten sonra, küçükten büyüğe)
Her modül: izole `src/Core.Upstream/<Modül>/` + App entegrasyonu + İngilizce metinler + test listesi.
1. ✅ Player Information
2. ✅ Party
3. ✅ Logging (loot, fame, silver, kill/death log; vault/CSV export sonraya)
4. 🟡 Gathering
5. 🟡 Crafting
6. 🟡 Open World
7. 🟡 Guild
8. 🟡 Map History
9. 🔴 Dungeons
10. 🔴 Damage Meter
11. 🔴 Trade Monitoring
12. 🟡 Dashboard (diğerlerini topladığı için sona yakın)

> **UI notu:** Sol sidebar + stats bar (Fame/Silver/Gold/Might/Faction) + STATUS göstergesi eklendi. İkonlar şimdilik Unicode placeholder; kullanıcı gerçek ikonları sonra ekleyecek.

## FAZ 2 — Türkçeleştirme
- 🟡 Tüm İngilizce metinler için gerçekçi Türkçe resource seti; Settings'ten dil değişimi testi.

## FAZ 3 — Paketleme & yayına hazırlık
- 🟡 exe/installer (Npcap gereksinimi / yönetici olarak çalıştırma notu dahil), README (EN+TR), LICENSE (GPL-3.0), upstream atfı.
- 🟢 Uçtan uca son test listesi (kullanıcı için sade).

## FAZ 4 — Yayın (ONAY GEREKLİ)
- 🟢 GitHub'a **v1.0.0** push + release. **Bundan önce kullanıcıdan açık onay al.**
- Guild üyelerine paylaş (ücretsiz).

## Genişleme bölümü (sonra)
- Arka plan görseli, logo, Windows icon.
- Upstream güncelleme senkronları (UPSTREAM_SYNC.md prosedürü).
- Yeni modüller / iyileştirmeler.

---

## Her (alt)görev sonunda rutin
1. Build + test yeşil bırak.
2. Kullanıcıya sade TEST KONTROL LİSTESİ ver (ne aç, nereye tık, ne görmeli, sorun işareti).
3. UPSTREAM_SYNC.md ve bu dosyada ilerlemeyi işaretle.
4. Sonraki görev için oturum/token kontrolü yap.
