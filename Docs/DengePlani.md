# Denge Planı: enerji, siparişler, mühürler, yardımcı kediler

23 Aralık 2026. Öneri belgesidir. Oyunda hiçbir şey değiştirilmedi. Sayılar Deniz onaylayınca koda girer.

**Sayıların kaynağı**
- **[Kod]**: `Assets/Scripts` içinden okundu.
- **[Hesap]**: koddaki şanslardan hesaplandı.
- **[Benzetim]**: küçük bir taslak programda 200 sahte oyuncu oynatıldı. Oyuncunun hızı benim varsayımım, bu yüzden gün sayıları tahmindir (bölüm 6).
- **Kaynak bağlantısı olanlar**: herkese açık sayfalardan. Oyuncu yorumları birer kişinin görüşüdür, bütün oyuncuları temsil etmez.

---

## 1. Araştırma

### 1.1 Haunted Merge: Horror Story (Deniz'in bıraktığı oyun)

Adı ve yaşananlar uyuşuyor, ama Deniz mağaza sayfasına bakıp "evet, bu" demeli.

| Konu | Bulgu |
|---|---|
| Neden seviliyor | Korku hikâyesi, çizim ve seslendirme övülüyor. Bazıları ödülleri diğer merge oyunlarından cömert buluyor ([ABD mağazası](https://apps.apple.com/us/app/-/id6752369665), [Avustralya mağazası](https://apps.apple.com/au/app/haunted-merge-horror-story/id6752369665?see-all=reviews&platform=iphone)) |
| Neden bırakılıyor | Enerji çabuk bitiyor, sonra uzun bekleme ya da satın alma geliyor ([Avustralya mağazası](https://apps.apple.com/au/app/haunted-merge-horror-story/id6752369665?see-all=reviews&platform=iphone)) |
| Sipariş zorluğu | 26. seviyedeki bir oyuncu: bir sipariş yüzlerce enerji istiyor, günde ancak bir sipariş bitiyor, üstelik hep aynı ürünler isteniyor ([ABD mağazası](https://apps.apple.com/us/app/-/id6752369665)). Deniz'in "500 enerji" anlatımıyla aynı yönde |
| Hikâye hızı | Bir oyuncu, 300 yıldıza yalnızca bir battaniyenin kalktığını yazmış ([ABD mağazası](https://apps.apple.com/us/app/-/id6752369665)) |
| Bulmacalar | Ana karakter bulmacayı kendisi çözüyor, oyuncu yalnızca dokunuyor; bu zayıf bulunmuş ([Avustralya mağazası](https://apps.apple.com/au/app/haunted-merge-horror-story/id6752369665?see-all=reviews&platform=iphone)) |
| Enerji sayısı | Bir yorumda "2 dakikada 1" geçiyor ([Rusya sürümü, Google Play](https://play.google.com/store/apps/details?id=com.whalejoy.horrorstory.gp.ru)). Sayfayı açamadım, bunu yalnızca arama özetinde gördüm |
| Ödül kaybı | Bir oyuncu 300 enerji kazanmış, 94'ü sınırı aştığı için silinmiş ([Avustralya mağazası](https://apps.apple.com/au/app/haunted-merge-horror-story/id6752369665?see-all=reviews&platform=iphone)) |
| Gidiş | Günlük oyuncusunun yaklaşık %45'ini temmuzdaki zirveden beri kaybetmiş ([PocketGamer.biz](https://www.pocketgamer.biz/the-rise-of-merge-2-and-whats-driving-competition-in-the-27bn-market/), pazar verisi, tahmin) |

Bulamadığım: enerji çubuğunun üst sınırı, yardımcı karakter olup olmadığı, ilk on dakikanın ayrıntısı.

### 1.2 Beş büyük oyun

**Seçim.** İlk üç sıra kaynaklı: Gossip Harbor, Tasty Travels, Travel Town ([PocketGamer.biz](https://www.pocketgamer.biz/the-rise-of-merge-2-and-whats-driving-competition-in-the-27bn-market/), 2026'nın ilk 11 ayı). Dördüncü ve beşinci için kesin sıralama bulamadım. Seaside Escape'i ve Merge Mansion'ı tanınmış oldukları ve yorumları okunabildiği için ben seçtim. Merge Mansion'ın geliri düşüyor ([AppMagic](https://appmagic.rocks/research/casual-report-H12026?hl=en)).

| Oyun | Neden kalıyorlar | Neden bırakıyorlar | Enerji |
|---|---|---|---|
| **Gossip Harbor** (1. sıra, 1,09 milyar dolar, tahmin; [kaynak](https://www.pocketgamer.biz/the-rise-of-merge-2-and-whats-driving-competition-in-the-27bn-market/)) | Dizi gibi hikâye, küçük ilk siparişler, yenilenen restoran ([inceleme](https://orcz.com/gossip-harbor-review-a-cozy-cafe-mystery-with-a-cash-register-behind-the-counter/)) | Sonlarda enerji bekleme duygusu, daralan masa, tekrar eden sipariş ([inceleme](https://orcz.com/gossip-harbor-review-a-cozy-cafe-mystery-with-a-cash-register-behind-the-counter/)) | Sınır 100, 2 dakikada 1 ([çözümleme](https://st-231.github.io/Gossip-Harbor-analysis/)). Tek bir en üst seviye ürün yaklaşık 640 enerji ([Deconstructor of Fun](https://www.deconstructoroffun.com/blog/2024/8/19/finding-genre-success-the-case-of-gossip-harbor), yazarın hesabı, 2024) |
| **Tasty Travels** (2.) | Oyuna doğrudan masadan başlıyor, ilk ödüller cömert, aynı anda birkaç hedef var ([AppMagic](https://appmagic.rocks/research/casual-report-H12026?hl=en)) | Bedava oynayan günde 1-2 pahalı sipariş bitirebiliyor; günlük görevler ağır; son güncellemeler oyunu yavaşlatmış ([yorumlar](https://apps.apple.com/us/app/tasty-travels-merge-game/id6471045672)) | Bir yorumda 100 sınırı ve 2 dakikada dolum geçiyor ([yorumlar](https://apps.apple.com/us/app/tasty-travels-merge-game/id6471045672)) |
| **Travel Town** (3.) | Dönünce enerji dolu ve masada yer var, ilk birleştirme saniyeler içinde ([Naavik](https://naavik.co/digest/why-travel-town-is-dominating-mobile-merge/), 2024) | Enerji 1-2 dakikada bitiyor; zor siparişler günler alıp az ödüyor ([yorumlar](https://apps.apple.com/us/app/travel-town/id1521236603)) | 2 dakikada 1, 100'de duruyor ([rehber](https://appgamer.com/travel-town-free-energy-guide); yalnızca arama özetinde gördüm) |
| **Seaside Escape** | Grafik, sakin tempo, küçük hikâyeler ve mini oyunlar ([yorumlar](https://apps.apple.com/us/app/-/id6443755785)) | Bir oyuncu tek ürüne 250 enerji harcamış; yeni zincirler masaya sığmıyor ([yorumlar](https://apps.apple.com/us/app/-/id6443755785)) | Aynı yorumda "100 enerji 3 saatte" (oyuncu ifadesi) |
| **Merge Mansion** | Stres atıyor, bölümler görevlerle birlikte açılıyor ([yorumlar](https://apps.apple.com/gb/app/merge-mansion/id1484442152)) | Oyun yaklaşık 5 dakikada bitiyor; bir seviye üç hafta; iki günlük etkinlikler yetişmiyor ([yorumlar](https://apps.apple.com/gb/app/merge-mansion/id1484442152)) | Sınır 100 ([rehber](https://www.levelwinner.com/merge-mansion-beginners-guide-tips-tricks-strategies/)). Bir oyuncu, seviyeyle 100'den 150'ye çıkmasını önermiş ([yorumlar](https://apps.apple.com/gb/app/merge-mansion/id1484442152)) |

**Etkinlikler.** Gossip Harbor'da etkinlikler ana masanın üstünde yürüyor, ayrı zaman istemiyor ([Deconstructor of Fun](https://www.deconstructoroffun.com/blog/2024/8/19/finding-genre-success-the-case-of-gossip-harbor)). Ama erken seviyelerde birkaçı aynı anda açılınca ekran kalabalıklaşıyor ([PocketGamer.biz](https://www.pocketgamer.biz/how-gossip-harbor-builds-live-ops-from-day-one/)).

**İlk on dakika.** Ayrıntılı bilgi yalnızca Gossip Harbor için var: kolay siparişler, hızlı seviye, iki oturumda 10. seviye. İlk satış teklifi yaklaşık 10. dakikada, etkinlikler yaklaşık bir saat sonra ([Deconstructor of Fun](https://www.deconstructoroffun.com/blog/2024/8/19/finding-genre-success-the-case-of-gossip-harbor)). Merge Mansion'da öğretici zayıf, başlangıç yavaş kalabiliyor ([rehber](https://www.levelwinner.com/merge-mansion-beginners-guide-tips-tricks-strategies/)). Diğer üçü için dakika dakika bilgi bulamadım.

**Yardımcılar.** Okuduğum kaynakların hiçbirinde oyuncuya iş yapan bir yardımcı karakter yok. Bu "kesinlikle yok" demek değil. Yine de bizim kedilerimiz ayırt edici görünüyor.

### 1.3 Sıkılmanın ortak yolu

1. İlk günler kolaydır, eşyanın bedeli her seviyede ikiye katlanır.
2. Ödül aynı hızda büyümez. Oyuncu çok harcayıp az alır.
3. Enerji biter, oturum hiçbir şey tamamlanmadan kapanır.
4. Aynı siparişler tekrar eder, hikâye uzaklaşır.

Biz bu dört adımın her birini ayrı bir kuralla kırıyoruz (bölüm 2-5).

---

## 2. Ne alıyoruz, neyi farklı yapıyoruz

| # | Karar | Fayda | Emek | Risk |
|---|---|---|---|---|
| 1 | **Farklı:** kedilere iş verme (bölüm 3) | En sevilen yanımız büyür, tekrar hissi azalır | Büyük, parça parça yapılır | Kediler oyunu oyuncunun yerine oynarsa oyun boşalır |
| 2 | **Farklı:** ödül emekle büyür | "Çok harcadım, az aldım" duygusu biter | Küçük | Hikâye hızlanır, bölüm bedeli birlikte ayarlanmalı |
| 3 | **Farklı:** büyük sipariş nadir, isteğe bağlı ve süresiz | Zorluk isteyen bulur, istemeyen takılmaz | Orta | Üç müşteri yerinden birini tutmamalı |
| 4 | **Alıyoruz:** dönünce dolu enerji ve boş yer | İlk saniyelerde birleştirme | Küçük | Yok denecek kadar az |
| 5 | **Alıyoruz:** oturum bitmiş bir işle kapanır | Kısa oyuncu da ilerlediğini hisseder | Küçük | Yanlış ölçülürse siparişler hep aynı kolaylıkta kalır |
| 6 | **Farklı:** kazanılan enerji sınırı aşsa da silinmez | Haunted Merge'deki kayıp yaşanmaz | Yok, bugün de böyle [Kod] | Yok |
| 7 | **Farklı:** iki günlük yetişmeyen etkinlik ve üst üste binen teklif yok | Sakin oyun, güven | Yok | Uzun oyuncuya ikinci hedef başka yerden gelmeli (bölüm 5.4) |

---

## 3. Kalbimiz: yardım eden kediler

### 3.1 Bugün ne yapıyorlar [Kod]

| Kedi | Yardımı | Oyuncu iş veriyor mu |
|---|---|---|
| Yavru | İkisi birleşip Çırak olur | Hayır |
| Çırak (2 saat kalır) | Dokununca 12 saniyede bir malzeme; iksiri hızlı karıştırır; yaramazları kovalar | Biraz |
| Usta | Mor yastıktan 45-35 saniyede bir, 2. seviye malzeme; yavru eğitir; keşfe çıkar | Keşif ve eğitimde evet, malzemede **hayır** |
| Minik Çırak | "Yaptır" ile iksir malzemesini taşır | Evet |
| Yıldızlı / Kelebekli Minik Çırak | "Hazırla" ile bütün siparişi hazırlar | Evet, ama nadir gelir |

**Üç sorun**
- Usta'nın getirdiği malzeme dört zincirden rastgele. Aranan şey dörtte bir gelir.
- Oyun kapalıyken kediler, keşif dışında, bir şey biriktirmez. Kısa oyuncu yardımın çoğunu kaçırır.
- Usta açık oyunda saatte yaklaşık 160-200 birim getirir; enerji ise saatte 30 dolar [Hesap]. Uzun oyuncunun asıl kaynağı bugün de kedilerdir, ama oyun bunu göstermiyor.

### 3.2 İş verme: tek ve basit kural

- Oyuncu kediyi **bir müşterinin ya da makinenin üstüne sürükler**. Kedi o işi alır, başında küçük bir resimle gezer.
- Bir kedinin tek işi olur. İş bitince ya da kedi yastığına geri sürüklenince boşa çıkar.
- İşsiz kedi bugünkü gibi davranır. Hiç iş vermeyen oyuncu bir şey kaybetmez.
- **Kedi hazırlar, oyuncu bitirir:** "Ver" düğmesine her zaman oyuncu basar.
- Kedi başka bir iş için ayrılmış eşyaya dokunmaz.

### 3.3 Bölümlere göre büyüme

Her bölüm yeni bir kedi değil, **eldeki kedilere yeni bir iş** getirir. Yeni işi bölüm sonunda o bölümün konuğu ya da Usta anlatır. Usta yolculuktaysa Minik Boo konuşur.

| Bölüm | Yeni iş | Dayandığı şey | Durum |
|---|---|---|---|
| 1 | Yavruları Kedi Evi'ne götür, Çırak yap | Yavru, Çırak | Var |
| 2 | Usta yastığında çalışır; keşfe gönderilir | Usta | Var |
| 3 | **Koku izi:** Usta'yı bir müşteriye sürükle, getirdiklerinin %60'ı onun istediği zincirden olsun | Usta | Yeni, ilk yapılacak |
| 4 | **Gece Sepeti:** Kedi Evi'ndeki kediler sen yokken malzeme toplar | Kedi Evi | Yeni, ilk yapılacak |
| 5 | **Kazan nöbeti:** Çırak'ı simya kazanına bırak, biten iksiri kendisi masaya koysun | Çırak | Yeni |
| 6 | Minik Çırak "Yaptır" sırasına iki iksir alır | Minik Çırak | Yeni |
| 7 | **Derleyici:** Çırak, 1. ve 2. seviye çiftleri birleştirir | Yıldızlı kedinin birleştirme kodu | Yeni |
| 8 | Keşif yönü: hangi zincirin aranacağını sen seçersin | Keşif | Yeni |
| 9 | İki kedi birlikte çalışır: Usta getirir, Çırak birleştirir | Önceki işler | Yeni |
| 10 | Sıradan Minik Çırak da günde bir kez "Hazırla" yapar | Minik Çırak | Yeni |
| 11 | Gece Sepeti'nin zincirini sen seçersin | Gece Sepeti | Yeni |
| 12 | **Balo ekibi:** büyük siparişte bütün kediler aynı işe verilebilir | Hepsi | Yeni |

**Sınır.** Kediler, kullanılan malzemenin yaklaşık üçte ikisini geçmemeli. Bugün oran iki oyuncu türünde de yarı civarında; A planında kısa oyuncuda %63'e çıkıyor [Benzetim]. Yani pay sınıra yakın, sonraki işler ölçmeden eklenmez.

**Sıra önerisi.** Önce yalnızca Koku izi ve Gece Sepeti. İkisi beğenilirse kalanı.

---

## 4. Enerji

### 4.1 Bugün ve öneri

| | Bugün [Kod] | Öneri |
|---|---|---|
| Başlangıç | 50 | **100** |
| Artış | Seviye başına 2 | **Seviye başına 8** |
| En çok | 70 | **200** |
| Dolum | 2 dakikada 1 | Aynı |
| Boştan dolma | 1 saat 40 dakika (50 iken) | 100 iken 3 saat 20 dakika; 200 iken 6 saat 40 dakika |
| Dokunuş bedeli | 1 | Aynı |

**Neden 5 değil 8?** Deneyim puanı yalnızca hikâyeden gelir ve 12. bölümün sonunda oyuncu 13. seviyede olur [Kod]. Seviye başına 5 ile 160'ta kalır, 200'ü kimse görmez. 8 ile 13. seviyede 196 olur, bir sonraki seviyede 200'e ulaşır.

**Neden 200'den çok değil?** 100 dokunuş, birleştirmelerle yaklaşık 4-5 dakika sürer (tahmin). 200, kısa oyuncunun bir oturumda zaten bitiremeyeceği kadar çoktur.

### 4.2 Her gün güvenilen kaynak: Kara Pati'nin kapları

- Mama ve su kaplarının ikisi de dolunca **+20 enerji**. En erken 8 saatte bir, günde en çok iki kez.
- Kaplar zaten 8 saatte boşalıyor [Kod], yani yeni ekran gerekmez.
- Şansa ve etkinliğe bağlı değildir. "Kediye bak, o da sana baksın" hikâyeye uyar.
- Kaçırılan gün ceza getirmez, seri sayacı yoktur.

### 4.3 Gece Sepeti (4. bölümden sonra)

- Oyun kapalıyken 30 dakikada bir 2. seviye malzeme, en çok 12 adet. Yani 6 saatte dolar.
- 12 adet, 24 birim eder: yaklaşık 13-21 dokunuşluk iş, sepet seviyesine göre [Hesap].
- Eşyalar masaya saçılmaz, Kedi Evi'nde bekler. Oyuncu istediği kadarını alır.

### 4.4 Enerji sıfırken yapılacaklar

1. Birleştirme, sipariş verme ve hikâye görevleri. Hiçbiri enerji istemez [Kod].
2. Usta ve Çırak'ın getirdikleriyle küçük siparişler.
3. Günde iki bedava mini oyun; Fare Avı 15'e kadar enerji verir [Kod].
4. İksir kaynatma, yavru eğitimi, kule süsleme, etiket albümü.
5. Usta'yı keşfe göndermek enerji ister (5/10/20). **Öneri: kısa gezinti bedava olsun.** Böylece enerjisi biten oyuncunun son bir hamlesi kalır.

---

## 5. Siparişler ve mühürler

### 5.1 Bir eşya gerçekte kaç dokunuş

"Birim", 1. seviye bir malzemedir. Sepet bazen 2. ya da 3. seviye verir, bu dokunuşu azaltır. Ama her sepet iki zincir verir, bu da artırır. İlk sayı bütün malzeme işe yararsa, ikinci sayı boş masada tek zincir aranırsa [Hesap]:

| Eşya | Birim | Sepet 1 | Sepet 3 | Sepet 5 |
|---|---|---|---|---|
| Seviye 4 | 8 | 8 - 15 | 6 - 12 | 5 - 9 |
| Seviye 5 | 16 | 15 - 29 | 12 - 23 | 9 - 17 |
| Seviye 6 ya da iki tane seviye 5 | 32 | 29 - 58 | 23 - 45 | 17 - 34 |
| **Seviye 7** | 64 | 58 - 115 | **45 - 90** | 34 - 68 |
| Seviye 8 (bugün yok) | 128 | 115 - 229 | 90 - 180 | 68 - 136 |

**Önemli sonuç:** Deniz'in istediği "arada bir 128 dokunuşluk" sipariş için seviye 8 gerekmez. Bugünkü en üst eşya olan **seviye 7** tek zincirde 68-115 dokunuş ister. Yeni çizim de gerekmez.

### 5.2 Sipariş kuralları

| Tür | Toplam birim | Sıklık | Not |
|---|---|---|---|
| Normal | En çok 24 | Siparişlerin çoğu | İki tane seviye 5 aynı siparişte istenmez |
| Zor | 32 (bir tane seviye 6) | %12, 24 siparişten sonra | Bugün %15 |
| **Büyük Dilek** | 64 (bir tane seviye 7) | En az 20 siparişte bir, 30 siparişten sonra | İsteğe bağlı |

**Tek siparişin enerji sınırı:** normal sipariş, boş masada bile enerji çubuğunun yarısını geçmez. Ortalama sipariş üçte birin altında kalır.

**Büyük Dilek**
- Dördüncü, ayrı bir yerde durur. Üç normal müşterinin yerini tutmaz.
- Süresi yoktur, reddedilebilir, aynı anda tek tane olur.
- İlerleme çubuğu vardır ve küçük eşyalar parça parça verilebilir. Masa kilitlenmez.
- Ödül: 20 mühür, müşterinin özel sözü ve bir kule süsü ya da etiket.
- İstenen malzemenin sepeti en az 3. seviye olmadan gelmez.

### 5.3 Mühür: bugün nerede tıkanıyor

| Eşya | Emek (birim) | Bugünkü mühür | Mühür başına emek | Öneri | Yeni oran |
|---|---|---|---|---|---|
| Seviye 1 | 1 | 1 | 1 | 1 | 1 |
| Seviye 2 | 2 | 1 | 2 | 1 | 2 |
| Seviye 3 | 4 | 1 | 4 | 2 | 2 |
| Seviye 4 | 8 | 2 | 4 | 3 | 2,7 |
| Seviye 5 | 16 | 2 | **8** | 5 | 3,2 |
| Seviye 6 | 32 | 3 | **10,7** | 8 | 4 |
| Seviye 7 | 64 | istenmiyor | - | 20 (Büyük Dilek) | 3,2 |

**Tıkanma üç yerde**
1. Seviye 5, seviye 4'ün iki katı emek ister ama aynı 2 mührü verir. Oyuncu ilerledikçe emeği değersizleşir.
2. Her iksir 3 mühür. En kolayı 4 birim, en zoru 16 birim ister.
3. Sipariş sayısı arttıkça görev bedeli 2'den 9'a çıkar, sipariş ödülü yerinde sayar.

**İksir ödülü:** malzemelerinin yeni mühür toplamı + 1. Sırayla 3, 4, 5, 6, 5, 8 mühür. Sihirli malzemenin +1'i, can dostunun +1'i ve Kontes'in +2'si aynen kalır.

**Günün İlk Beşi:** her gün ilk 5 sipariş **+3 mühür** verir. Kısa oyuncu bunu neredeyse her gün tamamlar. Uzun oyuncu da alır ama toplamının küçük bir parçası olur. İki oyuncuyu ceza vermeden yaklaştıran kural budur. Sonraki siparişlerin ödülü hiç düşmez.

**Bölüm bedelleri.** Ödül büyüdüğü için bedel de büyümeli, yoksa hikâye çok çabuk biter:

| Bölüm | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | Toplam |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Bugün | 20 | 25 | 31 | 35 | 40 | 47 | 50 | 54 | 58 | 56 | 60 | 64 | 540 |
| **A: bugünkü uzunluk** | 20 | 35 | 60 | 85 | 110 | 140 | 150 | 160 | 175 | 170 | 180 | 190 | 1475 |
| **B: daha uzun hikâye** | 20 | 35 | 95 | 135 | 175 | 225 | 240 | 255 | 280 | 270 | 290 | 305 | 2325 |

Bitmiş görevler geri açılmaz. Yeni bedel yalnızca yapılmamış görevlere uygulanır. Eldeki mühürler korunur.

### 5.4 Hedef: bölüm başına gün

- **Kısa oyuncu:** günde 3 kez 5 dakika.
- **Uzun oyuncu:** günde 30 + 75 dakika.

12 bölümün bitiş günü [Benzetim, ortanca]. İlk sayı normal hızda, ikinci sayı yavaş oynayan içindir:

| | Kısa | Uzun | Sipariş sayısı (kısa) |
|---|---|---|---|
| Bugün | 11 - 14 | 3 - 3,5 | 143 |
| A | 12,5 - 15,5 | 3 - 4 | 217 |
| B | 17 - 21 | 4,5 - 5,5 | 355 |

**Bölüm başına hedef**

| | Kısa | Uzun |
|---|---|---|
| 1. bölüm | İlk gün | İlk oturum |
| A | 1 - 1,3 gün | Günde 3 - 4 bölüm |
| B | 1,5 - 1,8 gün | Günde 2 - 3 bölüm |

**Dürüst not.** Koddaki "hikâye 2-3 hafta sürer" hedefi bugünkü sayılarla uzun oyuncu için tutmuyor. Uzun oyuncu 7 kat fazla oynuyor. Onu hikâyeyle 2 hafta tutmak ancak yüzlerce tekrar siparişle olur, bu da Deniz'i sıkan şeyin kendisidir. Uzun oturumun ikinci hedefi bu yüzden hikâye dışında olmalı ve hepsi oyunda var: Usta'nın seviyesi, müşteri dostlukları, tarif ve etiket albümü, kule, Büyük Dilek.

**Önerim A ile başlamak.** Enerji ve kediler güçlenirken hikâyenin süresi yaklaşık aynı kalır. Oyuncu görev başına 2-3 sipariş yapar. B'de bu 3-4'e çıkar.

### 5.5 Enerjiyi tek başına artırmak hikâyeyi kısaltır mı

Kısa oyuncuda neredeyse hayır: beş dakikada onu sınırlayan enerji değil, zaman. Uzun oyuncuda biraz: yaklaşık 3 günden 2,5 güne [Benzetim]. Yani enerji 100'e hemen çıkarılabilir, mühür ayarı arkasından gelebilir. Enerjinin asıl kazancı hikâye hızı değil, **uzun oyuncunun eli boş beklememesi**.

---

## 6. Sahte oyuncu: neyi ölçecek

Benim taslağım kuralları sadeleştirdi: sihir zinciri, Kontes, balon, masadaki yer sıkıntısının tamamı ve mini oyunlar yok. Eşya eşleştirmesi de insandan iyi. Oyuncunun Usta'yı her oturum arasında keşfe yolladığı varsayıldı. Gün sayıları bu yüzden gerçekte daha uzun çıkabilir. Karar için gerçek kodla çalışan bir sürüm yazılmalı.

### 6.1 Girdiler

| Girdi | Değerler |
|---|---|
| Oyuncu türü | Kısa 3x5 dk; orta 5+10+20 dk; uzun 30+75 dk |
| Hız | Normal ve yavaş. Taslakta bir dokunuş 1 sn, birleştirme 1,5 sn, sipariş verme 5 sn, görev 35-40 sn; normalde 1,8 ile, yavaşta 2,6 ile çarpıldı |
| Boşa giden dokunuş | %15 ve %30 |
| Kedi kullanımı | Hiç, ara sıra, her zaman |
| Kaplar | Hiç, günde 1, günde 2 |
| Büyük Dilek | Hiç kabul etmez, her zaman kabul eder |
| Ayarlar | Enerji, sipariş dağılımı, mühür tablosu, bölüm bedelleri |
| Tekrar | Her birleşim için en az 200 oyuncu, sabit rastgele tohumla |

### 6.2 Çıktılar

Her bölüm için: geçen gün, etkin dakika, sipariş sayısı, harcanan enerji, kedilerden gelen birim, sepet seviyeleri.
Her oturum için: biten sipariş, biten görev, enerjisiz geçen süre, masa dolu kalan süre.
Her sipariş için: gerçek dokunuş sayısı ve kazanılan mühür.
Hepsinde ortanca, en hızlı %10 ve en yavaş %10.

### 6.3 Kabul sınırları

| # | Ölçü | Sınır |
|---|---|---|
| 1 | 1. bölüm | Kısa oyuncuda ilk gün, uzun oyuncuda ilk oturum |
| 2 | Kısa oyuncu, 3. bölümden sonra (A) | Bölüm başına 0,9 - 1,6 gün |
| 3 | Uzun oyuncu, 3. bölümden sonra (A) | Bölüm başına 0,2 - 0,5 gün |
| 4 | En az bir siparişle biten oturum | Kısa oyuncuda en az %95 |
| 5 | En az bir görevle biten oturum | Kısa oyuncuda en az %80 |
| 6 | Görev başına sipariş | Hiçbir bölümde ortanca 5'i geçmez |
| 7 | Normal siparişin gerçek dokunuşu | %95'i en çok 32 |
| 8 | Büyük Dilek'in gerçek dokunuşu | Ortanca 128'i geçmez |
| 9 | Aynı anda Büyük Dilek | Hiçbir zaman 1'den çok değil |
| 10 | Uzun oyuncuda enerjisiz ve işsiz süre | En çok %10 |
| 11 | Kedilerin malzemedeki payı | Her oyuncu türünde en çok %65 |
| 12 | Kedilere hiç iş vermeyen oyuncu | En çok %25 daha yavaş |
| 13 | Büyük Dilek'i hiç almayan oyuncu | En çok %15 daha yavaş |
| 14 | En yavaş %10 ile ortanca arası | En çok %30 |
| 15 | Bölümler arası sıçrama (3. bölümden sonra, etkin dakika) | Bir bölüm öncekinden en çok %40 uzun |

Bir sınır tutmazsa önce bölüm bedeli, sonra mühür tablosu, en son enerji değiştirilir. Aynı anda tek şey değişir.

**Benzetim eğlenceyi ölçemez.** Sınırlar tutunca 3-5 kişi oynamalı ve tek soru sorulmalı: "Nerede bırakmak istedin?"

---

## 7. Yapılacak sıra

1. Enerji 100 / +8 / 200 ve kaplardan +20.
2. Gerçek kodla sahte oyuncu; önce bugünkü sayılar ölçülür.
3. Mühür tablosu, Günün İlk Beşi ve bölüm bedelleri **birlikte** girer. Biri tek başına girerse denge bozulur.
4. Koku izi ve Gece Sepeti.
5. Büyük Dilek.
6. 5. bölümden sonraki kedi işleri, birer birer ve ölçerek.

**Çıkarılacak bir şey önermiyorum.** Bu iş yalnızca sayıları ve kedi işlerini kapsıyor.

---

## 8. Deniz'in kararları

1. Hikâye uzunluğu: A (bugünkü gibi) mı, B (daha uzun, daha çok sipariş) mı? Önerim A.
2. Enerji 100'den başlasın, seviye başına 8 artsın, en çok 200 olsun mu?
3. Büyük Dilek seviye 7 ile mi başlasın? Önerim evet, seviye 8 gerekmiyor.
4. İlk iki kedi işi Koku izi ve Gece Sepeti mi olsun?
5. Oynadığın oyun gerçekten bu "Haunted Merge: Horror Story" mu?
