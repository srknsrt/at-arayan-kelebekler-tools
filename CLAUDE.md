# CLAUDE.md — At Arayan Kelebekler Tools (proje kuralları)

Repo kökünde durur; Claude Code her oturumda okur. Bağlayıcı çerçevedir.
İlk iş: bu dosyayı + docs/WORKPLAN.md + docs/UPSTREAM_SYNC.md oku.

---

## 1. Proje
- Uygulama adı: **At Arayan Kelebekler Tools**
- Tür: Albion Online için **yalnızca izleme (monitoring-only)** masaüstü aracı
- Teknoloji: **C# / .NET (WPF)**, Windows, çıktı **.exe**
- Kaynak/upstream: Triky313/AlbionOnline-StatisticsAnalysis (GPL-3.0)
- Amaç: ücretsiz, guild üyeleri için; gelir hedefi YOK
- İlk açılış arka planı: **siyah**. Arka plan görseli / logo / Windows icon SONRA eklenecek (genişleme bölümü).

## 2. Lisans — MOD A (GPL-3.0) [KARARLAŞTIRILDI]
Upstream GPL-3.0 ve 13 modülü ondan uyarlayıp herkese açık dağıtacağız. Bu yüzden bu uygulama da **GPL-3.0** olacak:
- Repo köküne GPL-3.0 LICENSE eklenir.
- Uyarlanan dosyalarda upstream telif/lisans başlıkları korunur; README'de upstream'e atıf yapılır.
- Kaynak açık tutulur (public GitHub bunu zaten sağlar).
Ücretsiz + açık dağıtım planıyla uyumlu; ek maliyeti yok.

## 3. Değişmez sınırlar (asla ihlal etme)
- Overlay YOK. Görüş alanı dışı oyuncu takibi YOK. İstemci değiştirme/enjeksiyon YOK.
- Yalnızca pasif okuma/analiz. Bir özellik bunu zorluyorsa DUR ve sor.

## 4. Yetki & onay
- Kullanıcı, proje DOSYALARI üzerindeki tüm oluşturma/düzenleme/okuma işlemleri için ÖNCEDEN onay verdi. Rutin kod/dosya işlerinde tek tek onay İSTEME, akışı bölme.
- AMA şu geri-alınamaz / kapsam-dışı işlemlerden ÖNCE açık onay iste:
  - GitHub'a push / release (özellikle v1.0.0 yayını)
  - Repo dışındaki dosya/dizinleri silme veya değiştirme
  - Git force / history yeniden yazma, dal silme
  - Sistemde geniş etkili kurulum/komutlar
- Bir şey kalıcı/yıkıcı/geri-alınamazsa: önce kısa açıkla, onay al.

## 5. Kullanıcı profili (ÖNEMLİ)
- Kullanıcı **yazılım bilmiyor**; mantık ve istek tarafında yardımcı oluyor.
- Jargon kullanma; kararları sade Türkçe açıkla.
- **Her modül/alt-görev bittiğinde** sade bir "TEST KONTROL LİSTESİ" ver: ne açacak, nereye tıklayacak, ne görmeli (doğru çalışıyor işareti), neyi görürse sorun var. Mümkünse hangi oyun-içi durumda test edebileceğini de söyle.

## 6. Diller (i18n)
- UI metinleri en baştan dışarı alınır (resource/resx tabanlı); kodda sabit metin YOK.
- **Önce İngilizce** (ana dil); her modülün metinleri İngilizce eklenir.
- En sonda **gerçekçi Türkçe** ikinci dil olarak eklenir (ayrı resource seti).
- Dil seçimi Settings'te yapılır.

## 7. Mimari
- Katmanlar: capture → parsing → domain → persistence → UI (WPF, MVVM).
- **Upstream'den türeyen kod izole edilir:** `src/Core.Upstream/<Modül>/`, orijinaline yakın.
- Kendi kodumuz `src/App/`; Core.Upstream'e yalnızca arayüzlerle bağlanır (anti-corruption layer).
- Amaç: ileride upstream senkronu sadece izole katmanı etkilesin.

## 8. Upstream takibi
- Orijinal repo yerelde salt-okunur: `./reference/upstream/`
- Baseline commit + dosya eşlemeleri: `docs/UPSTREAM_SYNC.md`
- (Güncelleme/senkron işleri v1.0.0 SONRASINA bırakıldı; altyapı yine de kurulur.)

## 9. Oturum & token protokolü
- Claude senin Pro kalan kotanı CANLI göremez. Bu yüzden:
  - Her oturum başında kullanıcıya sor: "Kullanım göstergende yaklaşık ne kadar hakkın kaldı / sıfırlanmaya ne var?"
  - Cevaba + WORKPLAN'deki efor tahminlerine göre bu oturumda hangi (alt)görevin biteceğini ÖNER.
  - **Bu oturumda bitiremeyeceğin göreve BAŞLAMA.** "Sonra dönerim" deme.
  - Sığmıyorsa: ya daha küçük görev öner, ya "şu kadar sonra sıfırlanınca başlayalım" de.
- Görevler atomiktir: başlanan (alt)görev o oturumda bitirilir, build+test yeşil bırakılır.

## 10. Çalışma kuralları
- WORKPLAN.md fazlarını ve sırasını takip et.
- Küçük, doğrulanabilir adımlar; her anlamlı adımda build al, varsa test çalıştır.
- Bağımlılığı varsaymak yerine referans koddan teyit ederek ilerle.
- Final faz: exe/installer paketle, README + LICENSE yaz, son testi yaptır, sonra (onayla) GitHub v1.0.0.
