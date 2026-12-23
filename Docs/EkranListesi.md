# Dükkân, menü, başarımlar, ayarlar, etiketler: ekran taraması

23 Aralık 2026. Yalnızca inceleme ve öneri. Kaynak: `tour_f5`, `tour_atr` görüntüleri ve kpweb kodu. Ayarlar, etkinlik, dosya ve keşif pencerelerinin güncel görüntüsü yoktu, onları **koddan** okudum. Kule: `KuleTasarimi.md`.

**Ölçütler:** yazı en az 28 px, dokunma en az 120 px (yaklaşık 44 pt), ekran başına tek ana eylem, renk tek başına anlam taşımaz.

---

## 1. Ekran ekran

### Ana ekran
**Ne için:** Hikâyeyi görmek, görev yapmak, masaya geçmek. **Gereken:** sıradaki görev, mühür sayısı, "Dükkânı Aç".

- **Fazla:** Resmin üstünde 9 yuvarlak düğme, altta 3, üstte balkabağı. İlk açılışta ikisi (Usta, Oyun Odası) soluk ve işe yaramaz.
- **Fazla:** Aynı anda en çok 11 kırmızı işaret (10 "!" ve dosyanın sayısı) ve 2 "YENİ" yanabilir (koddan sayım). Kalp düğmesinde ikisi birden çıkabilir.
- **Çift:** Bölüm sandığı üç yerde: ilerleme çubuğu, sandık düğmesi, başlığa dokunma.
- **Çift:** Bölümler düğmesinin simgesi hediye sandığı. "Ödül" sanılıyor, liste açılıyor. Kitap ya da harita olmalı.
- **Küçük:** Yuvarlak düğmeler 104, son bölümlerde 96 px.
- **Eksik:** Bölüm bitince görev kutusu boş kalıyor. Yerine tek büyük "Sonraki bölüm" düğmesi gelmeli.
- **Boş:** Uzun telefonda alt düğmelerin altında yaklaşık 270 px boşluk var, yani en rahat başparmak yeri kullanılmıyor.

### Üst çubuk
- **Kusur:** Yeşil "+" tek dokunuşla **sormadan 20 altın harcıyor** ve 10 enerji veriyor. Fiyat hiçbir yerde yazmıyor. 76 px, yanlışlıkla basılır.
- **Kusur:** Balkabağı Şenliği oyunun ilk günü başlar, 7 günde biter ve bir daha gelmez. Düğmesi sonsuza kadar "bitti" yazısıyla kalır.
- Seviye halkası, altın ve mühür iyi. "6g 23sa" yazısı küçük.

### Dükkân (alışveriş)
**Ne için:** Altınla enerji ve süs almak. Bugün gerçek bir dükkân ekranı yok: enerji "+"da, süs kulede.

- **Karışık:** "Dükkân" üç şey demek: masa ("Dükkânı Aç"), süs sekmesi, hikâyedeki dükkân. Süs penceresinin adı **"Süsler"** olmalı.
- **Kusur:** Süs adları 22 px ve resmin üstüne biniyor. Resim satın alınanı göstermiyor: Minder pati, Kedi Kulesi sandık, Kristal Küme yıldız.
- **Küçük:** Kat okları 60 × 56.
- **Eksik:** Süs nereye konacak, alırken görünmüyor. Yeni akış kule belgesinin 3. bölümünde.
- **Yanlış yer:** "Can dostları kuleye gelsin" bir ayar, dükkânda duruyor.
- **Öneri:** Ayrı büyük bir mağaza açmayalım. "+" küçük bir **Enerji penceresi** açsın: ne zaman dolacağı, "10 enerji: 20 altın" düğmesi, bedava yollar (mama ve su, mini oyunlar).

### Günlük Ödül
**Ne için:** Bugünün ödülünü almak. Yapısı iyi, tek eylem belli.
- **Kusur:** Yeni oyuncuda girişten hemen sonra, daha hiçbir iş yapmadan açılıyor.
- **Küçük:** "Al!" 56 px yüksek, yazı 26 px. Pencerenin altında 120 px'lik tek düğme olmalı.

### Başarımlar
**Ne için:** Uzun vadeli hedef ve küçük ödül.
- **Küçük:** Ödül yazısı 23, hedef 27, "Al" 64 px yüksek. Dar ödül metni 18 px'e kadar inebiliyor.
- **Çift:** "Bronz Rozet" 12 satırda yazıyla tekrar ediyor. Madalya zaten bunu göstermeli.
- **Kusur:** Alınmamış madalyaların hepsi gri. Renk körü oyuncu bronz, gümüş, altını ayıramaz: 1, 2, 3 yıldız konmalı.
- **Eksik:** Alınabilir olanlar en üste gelmiyor. "Hikâye Anlatıcısı" 6 bölümde bitiyor, oyunda 12 bölüm var.
- **Öneri:** Satır 128 yerine 180 px, liste kaydırılır. Sıra: alınabilir, en yakın, bitmiş. Ödül simge ve sayıyla.
- İngilizcedeki "1 customers" yanlışı yeni kodda düzeltilmiş.

### Ayarlar
**Ne için:** Ses, dil, görünüm.
- **Küçük:** Pencere 380 px, düğmeler 66 px yüksek, iki dil yan yana 162 px.
- **Kusur:** Sahne resminin üstünde açılıyor, kapatma düğmesi yok. Kapatmak için yine dişliye basılıyor.
- **Eksik:** Titreşim ya da daha az hareket seçeneği, "Can dostları" ayarı, sürüm numarası, yazı tipi lisansları. Yayına çıkmadan gizlilik ve destek satırı da gerekecek; metnini Deniz onaylar.
- **Öneri:** Öteki pencereler gibi ortada 940 px. Satırlar 120 px: ad solda, aç/kapa sağda, durum yazı **ve** şekille.

### Etiket Albümü
- **Boş:** Pencerenin alt yarısı boş. Dört set kartı 2 × 2 ve iki kat büyük olmalı.
- **Kusur:** Kapanmış büyük gri düğme ("Bütün etiketleri topla") basılacak gibi duruyor. Yerine yalnızca çubuk yeter.
- **Eksik:** Bir etiketin nereden geleceği. Boş yere dokununca tek satır söylesin.

### Dostluk Defteri
- **Çift:** Can Dostu olan kartta aynı söz iki kez yazılı.
- **Küçük:** Puan yazısı 26 px, kalpler 28 px.
- **İyi:** Okunmamış söz işareti kartta kalıyor. Bu kalmalı.

### Bölümler
- Kilitli kartlar üçer satırla aynı cümleyi yineliyor. Kilitliler 120 px'e inmeli, cümle yalnızca sıradakinde kalmalı.
- Açılışta liste bulunulan bölüme kaymalı.

### Tarif Defteri
- Kilitli tariflerin adı ve koşulu %40 görünürlükte, okunmuyor. Koyu yazı ve kilit simgesi yeter.

### Oyun Odası
- Okunur ve düzenli. Üç "Oyna" eşit: günün bedava hakkı kalan oyun üstte ve yeşil, ötekiler sade olsun.

### Usta Kedim, Kedi Evi, Eşya Bilgisi, Depo, Keşif, Etkinlik, Cadı Dosyası
- **Usta Kedim:** Durum yazısı 26 px. "Keşfe gönder" buradan yok, eklenmeli.
- **Kedi Evi:** Gri yazı açık zeminde soluk.
- **Eşya Bilgisi:** "Sv. lazım" 22 px; dört kutulu satırın son oku kenarda kesiliyor.
- **Depo:** Eşya adı 20, ipucu 24 px.
- **Etkinlik:** Gerekli balkabağı sayısı 24 px. Satırlar iyi.
- **Cadı Dosyası:** Sayılı rozeti iyi; tek sayı kullanan yer burası.

---

## 2. "!" ve "YENİ" için tek kural

> **"!"** şunu söyler: *Buraya dokun, hazır bir şeyin var ya da bir kedi seni bekliyor.*
> **"YENİ"** şunu söyler: *Bu kapı bugün açıldı, hiç girmedin.*
> Başka hiçbir şey için işaret yanmaz.

**Ana ekranda en çok 3 işaret:** 2 "!" ve 1 "YENİ". Bir düğmede asla ikisi birden olmaz; "YENİ" öndedir. Sırası gelmeyen bekler, biri sönünce öncelikteki yanar. Bekleyenin işareti pencerenin **içinde** hep görünür, ödül hiç kaybolmaz.

| Sıra | "!" | Ne zaman yanar | Ne zaman söner |
| --- | --- | --- | --- |
| 1 | Etkinlik | Alınacak basamak var **ve** son 24 saat | Hepsi alınınca |
| 2 | Bölüm sandığı | Sandık hazır | Alınınca |
| 3 | Günlük Ödül | Bugünkü alınmadı | Alınınca |
| 4 | Kule | Mama ya da su %15'in altında, **ve kule en az bir kez açıldı** | İki kap da doldurulunca |
| 5 | Etkinlik | Alınacak basamak var | Hepsi alınınca |
| 6 | Albüm | Biten set ya da büyük ödül | Alınınca |
| 7 | Başarımlar | Alınacak rozet | Hepsi alınınca |
| 8 | Dostluk Defteri | Okunmamış söz | O müşterinin sayfası açılınca |
| 9 | Usta Kedim | Yeni Usta | Pencere açılınca |
| 10 | Cadı Dosyası | Bakılmamış ipucu (sayı yerine "!") | Dosya açılınca |

**İşareti kalkanlar**
- **Oyun Odası "!":** Bedava hak her gün var, yani hep yanıyor. Hak sayısı içeride yazsın.
- **Buluşma düğmesi "!":** Göz düğmesi aynı işi yapıyor.
- **Sandık düğmesi:** Çubuktaki sandık parlarken düğmede ayrıca "!" yanmaz. Yalnızca başka bölümün sandığı bekliyorsa yanar.

**"YENİ"** bir özelliğe bir kez verilir: Oyun Odası, Dostluk Defteri, Kule, ileride Gece Sepeti ve Büyük Dilek. Pencere ilk açılınca söner. Açılmazsa **3 gün** sonra kendiliğinden söner. İki özellik aynı gün açılırsa ikincisi bekler.

**Görünüş**
- "!": 48 px kırmızı daire, beyaz ünlem, düğmenin sağ üstünde. Yanıp sönmez; yandığında bir kez hoplar.
- "YENİ": turuncu etiket, en az 28 px yazı, düğmenin altında ortada, komşuya değmez.
- Şekilleri farklıdır, renk görmeyen de ayırır.

**Tek yerden yönetim.** Bugün her düğme kendi işaretini yakıyor (`HomeScreen.Refresh`). Tek bir liste öncelik sırasıyla bakmalı ve ilk ikisini yakmalı. Yeni özellik bu listeye eklenmeden işaret alamaz.

---

## 3. Sıralı iş listesi

**Emek:** K = tek dosyada küçük değişiklik; O = birkaç dosya ya da yeni pencere; B = birden çok çizim ve kod.
**Kim:** UG = unity-gelistirici, S = sanatçı, UI = ben (ölçü ve kontrol), OT = oyun tasarımcısı, QA = test.

### (a) Açık kusurlar, şimdi

| # | İş | Emek | Kim |
| --- | --- | --- | --- |
| 1 | "+" sormadan altın harcamasın: fiyatlı onay ya da enerji penceresi | K | UG |
| 2 | "!" ve "YENİ" tek listeden, en çok 2 + 1 (bölüm 2) | O | UG, QA |
| 3 | Etkinlik bitince ve alınacak ödül kalmayınca üst çubuktaki düğme kalksın | K | UG |
| 4 | Günlük Ödül ilk görevden önce açılmasın | K | UG |
| 5 | Süs kartında ad resmin altında ve 28 px; resim, alınan süsün kendisi olsun | O | UG |
| 6 | Kulede misafir kapların önünden geçmesin, hediye yerde dursun, tabela karartının üstünde okunsun | K | UG |
| 7 | "Süsle" düğmesi ve bildirim katın üstüne binmesin (kule belgesi, bölüm 6) | K | UG |
| 8 | Ayarlar: kapatma düğmesi, 120 px satırlar, ortada pencere | O | UG |
| 9 | 28 px altındaki yazılar: 16 dosyada 35 yer (kaba kod sayımı; eşya rozetleri ayrı bakılmalı) | O | UG, UI |
| 10 | 120 px altındaki dokunma alanları: "Al" düğmeleri, kat okları, yuvarlak düğmeler. Resim büyümeden dokunma alanı büyüyebilir | O | UG |
| 11 | Dostluk kartında çift "Can Dostu", Eşya Bilgisi'nde kesik ok, soluk gri yazılar | K | UG |
| 12 | Güvenli alan: kodda çentik desteği bulamadım. Uzun telefonda üstte yaklaşık 140 px pay var, 18:9 ekranda 50 px'e iniyor | O | UG, QA |

### (b) Önerdiğimiz iyileştirmeler

| # | İş | Emek | Kim |
| --- | --- | --- | --- |
| 13 | Bölüm bitince görev kutusunda büyük "Sonraki bölüm" düğmesi | K | UG |
| 14 | Kule 1. ve 2. kat yeni resimleri; beğenilirse kalan dört kat | B | S, UG, UI |
| 15 | Süs yerleri ve yeni süsleme penceresi | B | UG, QA |
| 16 | Enerji penceresi: dolma süresi, fiyat, bedava yollar | O | UG, OT |
| 17 | Başarımlar: kaydırılan 180 px satır, alınabilir üstte, yıldızlı madalya | O | UG |
| 18 | Başarım basamakları: bölüm 1 / 6 / 12, süs 5 / 20 / 36. Alınmış rozet geri alınmaz | K | OT, UG |
| 19 | Albüm 2 × 2; etiketin nereden geldiği | O | UG |
| 20 | Bölümler düğmesine kitap simgesi; kilitli kartlar kısa; bulunulan bölüme kayma | K | S, UG |
| 21 | "Süsler" adı; "Can dostları" ayarının Ayarlar'a taşınması | K | UG |
| 22 | Usta Kedim'de "Keşfe gönder" | K | UG |
| 23 | Renkli Çıraklar katlarda oturur (yeni çizim istemez) | O | UG |

### (c) Çıkarma ve zevk: Deniz karar verir

| # | Soru | Önerimiz | Emek |
| --- | --- | --- | --- |
| 24 | Süsler sabit yerlere mi otursun, serbest mi kalsın? | Sabit yer. Eski süsler yerinde kalır | 15'in içinde |
| 25 | Usta ve Oyun Odası düğmeleri açılana kadar gizlensin mi? | Evet | K |
| 26 | Balkabağı Şenliği ilk gün yerine 2. bölümde mi başlasın? | Evet, ilk saatler sakin kalır | K |
| 27 | Şenlik bitince kalksın mı, mevsimle yeniden mi gelsin? | Şimdilik kalksın | K / O |
| 28 | Dosya, dostluk, albüm, başarımlar tek "Defter" düğmesinde birleşsin mi? | Önce işaret kuralı denensin, sonra bakılsın | B |
| 29 | Dört temadan ikisi (bir açık, bir koyu) yeter mi? | Kararsızız. Az tema, daha az okunurluk hatası demek | K |
| 30 | Oyun Odası'ndaki "!" kalksın mı? | Evet | 2'nin içinde |

**Sıra:** önce 1-4, sonra 5-8, sonra 9-12. (b) içinde 13 ve 14 en görünür olanlar.

**Geliştiriciye uyarı:** kpweb'de `GameManager.UpdateScalerMatch` içindeki ekran oranı `1080 / 2340` olarak sabitlenmiş. Projede doğru hâli (`Screen.width / Screen.height`) duruyor. Test için konmuş olmalı; kpweb'den projeye **kopyalanmamalı**, yoksa kısa ekranlı telefonlarda alt düğmeler taşar.
