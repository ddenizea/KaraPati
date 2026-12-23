# Cadı Kulesi: iç tasarım

23 Aralık 2026. Yalnızca tasarım; kod, çizim ve proje değişmedi. Yerleşim ve istek listesi benden; sanatçının görüşü henüz alınmadı, çizime başlamadan bölüm 3, 4 ve 7 ona sorulmalı.

**Ölçüler.** Her kat 1020 × 760 (`FloorW`, `FloorH`; değişmez). x ve y, katın **ortasından** ölçülür: x -510 ile 510, y -380 ile 380. Bunlar koddaki değerlerle aynıdır. Dokunma hedefi en az 120 px (yaklaşık 44 pt), yazı en az 28 px.

**Dayanak.** Ekran görüntüleri (`tour_f5` 16-19) ve kpweb kodu. Görüntülerde kule testte yalnızca 1. kat açıkken çekilmiş. **2-6. katların açık hâlini görmedim**, onları koddan okudum. Çatı (`tower_roof`) ve bayraklar (`tower_flags`) görüntülerden sonra çizime çevrilmiş, yeni hâli iyi.

---

## 1. Bugün ne zayıf

**Hepsinde ortak**
1. Odalar düz renkli dikdörtgenlerden kurulu. Hikâye sahneleri elle çizilmiş, kule yanlarında taslak gibi duruyor.
2. Altı kat aynı kalıp: aynı pencere, aynı şerit, aynı tahta. Katı yalnızca tabeladan ayırıyoruz.
3. Işık yok. Fener ya da mum koyunca oda değişmiyor.
4. Kilitli kat %90 karanlık, tabela da karanlığın altında. Oyuncu neyi satın aldığını göremiyor.
5. "Tamir" yalnızca karartının kalkması. Onarılan bir şey görünmüyor.
6. Süs havada durabiliyor: her yere sürükleniyor, dayanağı aranmıyor.
7. Misafir kat boyunca kayıyor; kapların, minderin ve Kara Pati'nin önünden geçiyor. Hediye sandığı başının üstünde havada.
8. "Süsle" düğmesi 1. katın köşesini kapatıyor. Bildirim en üstte görünen katın tabelasına biniyor.

| Kat | Kendi sorunu |
| --- | --- |
| 1. Kara Pati'nin Odası | Usta'nın rafı pencerenin önüne çakılı. Mama ve su yazısı 24 px. Mutluluk kutusu duvarın ortasında, odanın eşyası değil arayüz gibi. En çok ziyaret edilen kat, en boş kat |
| 2. Mutfak | Kazan ocaksız, tahtanın üstünde. Raf ve dört şişe dışında mutfak yok |
| 3. Kütüphane | Kitaplar renkli çubuk, rafları yok: kitap sıraları dolabın içinde havada |
| 4. Yatak Odası | Yatak üç düz şekil; başlığı ve ayağı yok |
| 5. Teras | En iyi fikir (açık gökyüzü), ama zemini ve korkuluğu boş. Üstteki kat hiçbir şeye dayanmıyor |
| 6. Gözlem Odası | Teleskop iyi çizilmiş, ama pencereye değil duvara bakıyor. Büyü çemberi duvarda anlamsız |

---

## 2. Tek kule, altı oda

**Fikir:** Hep aynı ahşap iskelet, altı ayrı renk ve ışık. Aşağıda sıcak ev, yukarı çıktıkça gece ve gökyüzü.

| Kat | Ne için | Duvar rengi | Işık | Tek bakışta tanıtan şey |
| --- | --- | --- | --- | --- |
| Bahçe (yeni alt bant) | Misafirlerin geldiği yer | Gece yeşili | Kapı feneri | Taş yol, ağaç |
| 1. Kara Pati'nin Odası | Kediye bakmak, enerji ve altın bonusu | Sıcak erik | Tavan lambası, sarı | Kırmızı kedi yatağı |
| 2. Mutfak | Yemek ve iksir havası | Adaçayı yeşili | Ocak ateşi, turuncu | Taş ocak ve kazan |
| 3. Kütüphane | Hikâyenin kitapları | Bal kahvesi | Yeşil camlı lamba | Tavana kadar kitaplık |
| 4. Yatak Odası | Dinlenme | Lavanta mavisi | Başucu mumu, kısık | Yamalı yorganlı yatak |
| 5. Teras | Gökyüzü | Açık gece, lacivert | **Dolunay**, kulede tek ay burada | Korkuluk ve ay |
| 6. Gözlem Odası | Yıldızlar | Koyu mor | Pirinç avize, altın | Pencereye bakan teleskop |

**Her katta aynı olan iskelet**

| Parça | Yer | Not |
| --- | --- | --- |
| Tavan kirişi | y 338 ile 380 | Üst katı taşır |
| Tabela bandı | y 268 ile 338 | Buraya çizim ve süs girmez |
| Asma çıtası | y 255 ile 270, x -480 ile 480 | Süs zinciri buna bağlanır |
| Duvar ile döşeme çizgisi | y -190 | Bugün -210. Eski süslerin dibi (-242) döşemede kalır |
| Ön yol | y -340 ile -250 | Yalnızca misafir ve kediler |
| Yan duvarlar | 30 px taş, dışında sarmaşık | Kat kat aynı hizada sürer |

**Boş orta kuralı.** x -180 ile 180 arasında, döşemede büyük mobilya olmaz. Oyun bugüne kadar yeni süsü tam buraya koydu (x -60 ile 120, y -180). Taşınmamış eski süsler böylece döşemede boş yerde kalır. Eski süs zinciri de y 260'ta, yeni çıtanın tam üstünde.

---

## 3. Süs yerleri

Her katta **6 sabit yer**: 1 süs zinciri, 2 saksı, 1 kedi köşesi, 2 ışık. Kulede toplam 36. Değerler süsün `PlacedSave` konumudur (x, y).

| Kat | Süs zinciri | Saksı A (döşeme) | Saksı B | Kedi köşesi | Işık A | Işık B |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 0, 262 | -420, -180 | 60, 12 (pencere içi) | 395, -200 | -400, 60 | -190, 60 |
| 2 | 0, 262 | -115, -180 | 405, -18 (tezgâh) | 60, -200 | -330, 93 (ocak üstü) | 265, -27 (tezgâh) |
| 3 | 0, 262 | -115, -180 | 340, 52 (pencere içi) | 60, -200 | -95, 60 | 110, 60 |
| 4 | 0, 262 | -50, -180 | 405, -18 (şifonyer) | 100, -200 | -20, 60 | 270, -27 (şifonyer) |
| 5 | 0, 262 | -400, -180 | -190, 2 (korkuluk) | 60, -200 | -390, -3 (korkuluk) | 390, -3 (korkuluk) |
| 6 | 0, 262 | -80, -180 | 400, -28 (masa) | 75, -200 | -350, 120 | 265, -37 (masa) |

**Dayanma kuralı.** Süsün başlangıç noktası bugünkü gibi kalır, dip çizgisi ondan aşağıdadır:

| Süs | Dibi | Tepesi | Genişlik |
| --- | --- | --- | --- |
| Saksı | y - 62 | y + 122 | 120 |
| Kedi köşesi | y - 60 | y + 135 | 170 |
| Işık | y - 53 | y + 90 | 140 |
| Süs zinciri | asıldığı yer y | y - 112 | 420 |

Saksı ve ışık yerlerinde yüzeyin üstü tam bu dip çizgisinde olmalı. Örnek: 2. katta tezgâhın üstü y -80; saksı -18 - 62 = -80.
Işık yerinin **her zaman iki dayanağı** vardır: altta raf ya da masa (mum ve küre oturur), üstte y + 87'de demir kol (fener asılır). Aynı yer üç ışığa da uyar. Raflar ve kollar oda resminin parçasıdır, süs yokken de dururlar.

**Denetim.** Bu yerleri, mobilyaları, pencereleri ve tabelayı küçük bir hesapla karşılaştırdım. Üst üste binen yalnızca bilerek olanlar: pencere içindeki saksı (1. ve 3. kat) ve yatağındaki Kara Pati. Resim çizilince aynı denetim gerçek konumlarla yinelenmeli.

### Süsleme nasıl çalışır

1. "Süsle"ye basılır. Görünen kattaki boş yerlerde 120 px **"+" halkası** yanar.
2. Halkaya dokununca alttan alçak bir pencere açılır (yükseklik 620). Oda görünür kalır.
3. Pencerede yalnızca o yere uyan **3 süs** vardır. Kart 320 × 400: üstte resim 200 × 200, altında ad 32 px, altında "Sende 1" ya da "120 altın" 28 px. Ad resmin üstüne hiç gelmez.
4. Seçilen kart odada soluk olarak görünür. Tek ana düğme: "Yerleştir" ya da "Al ve yerleştir: 120 altın".
5. Dolu yere dokununca aynı pencere "Değiştir" ve "Kaldır" ile açılır. Kaldırılan süs envantere döner.

Envanter ve Dükkân sekmeleri, kat okları ve Çevir / Öne araç çubuğu böylece gerekmez.

### Kayıtlar

- `PlacedSave` biçimi değişmez: `id`, `floor`, `x`, `y`, `flip`. Yeni alan yok. Konumu bir yerle aynı olan süs (±1 px) o yeri dolu sayar.
- **Açılan kat açık, konmuş süs olduğu yerde kalır.** Yüklemede hiçbir süs kendiliğinden taşınmaz.
- Eski, serbest duran süs dokununca seçilir; sürüklenip bırakılınca türüne uyan en yakın boş yere oturur. Boş yer yoksa eski yerine döner.
- Süsle açıkken serbest süs varsa bir düğme çıkar: **"Süsleri yerlerine oturt"**. Yanında "Geri al" durur. Basmayan oyuncuda hiçbir şey değişmez.
- 6'dan çok süsü olan katta fazlalar olduğu yerde kalır.
- Eski serbest bir süs yeni bir mobilyanın önünde kalabilir. Bunu gizlemiyoruz, düğme bunun için var.
- "Süsçü" başarımının son basamağı 50 süs istiyor, 36 yer var. 36'ya indirilmeli. Alınmış rozetler sırayla saklandığı için bozulmaz.

---

## 4. Kat kat yerleşim ve mantık kontrolü

"Önce" sütunu tamir edilmemiş hâldir. Değerler merkez ya da x / y aralığıdır.

### Bahçe (0-320 px, 1. katın altı)

`GroundH` 90 yerine **320**. Konumlar kata göre saklandığı için kayıtlar etkilenmez.

| Parça | Yer | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- |
| Çimen ve taş yol | Tam genişlik | Kule temel taşları çimene gömülü | |
| Kapı feneri | x 130, y 230 | Temel duvarına çakılı kol | Bahçenin ışığı |
| Ağaç, sağdan uzanan kalın dal | x 340 ile 500, dal y 295 | Kökü çimde | |
| Misafir yerleri | x -330 ve -60, ayak y 40; Kontes x 340, dalda asılı | Çimde / dalda | |

### 1. Kara Pati'nin Odası (baştan açık, "önce" hâli yok)

| Parça | Yer | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- |
| Tavan lambası, küçük, kumaş | x 60, y 235 | Kirişteki kancaya asılı; süs zincirinin arkasında | Ana ışık |
| Yuvarlak pencere | 60, 45; 190 × 190 | Duvarda, altında taş iç. Camda yalnızca yıldız | |
| Kedi yatağı | -170, -235; 320 × 220 | Döşemede | |
| Kara Pati | -170, -205; 230 × 230 (`catHome` aynı) | Yatağın içinde | |
| Usta'nın rafı | x 212 ile 478, üst yüzü y 40 | İki destekle duvara vidalı, **pencereden uzakta** | |
| Usta Kedi | 345, 102; 190 × 190 | Rafta mor minderde uyur | |
| Mama ve su kabı | 75, -260 ve 230, -260 | İkisi tek kumaş altlıkta, altlık döşemede | |

Kap yazısı yerine kabın altında 130 × 18 çubuk; simgesi mama ya da damla. %15'in altında çubuk boşalır ve yanında "!" çıkar. Sayı yalnızca dokununca bildirimde görünür.

### 2. Mutfak

| Parça | Yer | Önce / sonra | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- | --- |
| Taş ocak, davlumbazlı | x -470 ile -190, y -260 ile 40 | Sönük, küllü / yanık | Döşemede, sırtı duvarda | **Ana ışık.** Ateş kazanın altında |
| Kazan | -330, -130 | Ters duruyor / ocakta kaynıyor | Demir ayakla ocak taşında | |
| Kare pencere | 0, 50; 190 × 180 | Tahta çakılı / temiz | Duvarda | |
| Tezgâh | x 185 ile 475, y -250 ile -80 | Çarşaflı / temiz | Dört ayak döşemede | |
| Kavanoz rafı | x 215 ile 470, y 130 | Bir ucu düşük, boş / düz, 4 kavanoz | İki destekle duvarda | |

### 3. Kütüphane

| Parça | Yer | Önce / sonra | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- | --- |
| Kitaplık | x -470 ile -215, y -240 ile 235 | Yarı boş, kitaplar yerde / dolu | Döşemede; her sıra kendi rafında | |
| Kemerli pencere | 340, 105; 200 × 230 | Tahta çakılı / temiz | Duvarda, geniş taş iç | |
| Okuma koltuğu | x 215 ile 465, y -260 ile -30 | Çarşaflı / açık | Döşemede | |
| Küçük lamba, yeşil camlı | -170, 60 | Sönük / yanık | Kitaplığın yan dikmesine vidalı | **Ana ışık** |

### 4. Yatak Odası

| Parça | Yer | Önce / sonra | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- | --- |
| Yatak, başlık solda | x -470 ile -115, y -270 ile -10 | Çarşaflı / yamalı yorgan | Dört ayak döşemede | |
| Perdeli pencere | -330, 110; 190 × 210 | Perde yırtık / temiz | Perde kornişte, korniş duvarda | |
| Şifonyer | x 200 ile 470, y -250 ile -80 | Çekmecesi düşük / düzgün | Döşemede | |
| Çerçeve | 355, 180; 130 × 110 | Eğri / düz | Çiviye asılı. İçinde manzara, yazı yok | |
| Başucu mumu | -145, 30 | Sönük / yanık | Yatak direğine takılı küçük tabak | **Ana ışık**, kısık |

### 5. Teras

| Parça | Yer | Önce / sonra | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- | --- |
| İki taş sütun | x -495 ve 495, y -190 ile 338 | Sarmaşık kaplı / temiz | Döşemede durur, 6. katı taşır | |
| Dolunay | 80, 60; 150 | Bulutlu / açık | Gökyüzünde | **Ana ışık** |
| Taş korkuluk, üst yüzü y -56 / -60 | x -480 ile 480 | Ortası yıkık / onarılmış | Döşemede ayaklar | |
| Tahta sıra | x -310 ile -90, y -260 ile -130 | Bacağı kırık / sağlam | Döşemede | |

Korkulukta ışık yerlerinin altı y -56, saksının altı y -60: ışık yerlerine 4 px kalınlığında taş altlık çizilir.

### 6. Gözlem Odası

| Parça | Yer | Önce / sonra | Ne neye dayanıyor | Işık |
| --- | --- | --- | --- | --- |
| Teleskop | x -440 ile -160, y -270 ile 40 | Örtülü / pirinç parlak | Üç ayak döşemede. **Ucu pencereye bakar** | |
| Yüksek pencere | 30, 50; 190 × 190 | Tahta çakılı / temiz, yıldızlı | Duvarda | |
| Yıldız haritası | x 215 ile 465, y 110 ile 235 | Kıvrılmış / açık | Çiviyle duvarda; yazısız | |
| Çalışma masası | x 195 ile 470, y -250 ile -90 | Çarşaflı / temiz | Dört ayak döşemede | |
| Yerde pirinç kakma çember | 0, -300; 260 × 60 | Tozlu / parlak | Döşemenin içine gömülü | |
| Yıldızlı avize, küçük | -120, 235 | Sönük / yanık | Kirişteki kancada | **Ana ışık** |

### Sorulacak yedi soru (teslimde)

Havada duran var mı? Işık kaynağından mı çıkıyor? Ay yalnızca Teras'ta mı? Süs yerlerinin dip çizgisi yüzeyle aynı mı? Tabela bandı boş mu? Orta alan boş mu? Resimde harf var mı?

---

## 5. Kediler ve misafirler

| Kim | Nerede | Ne zaman |
| --- | --- | --- |
| Kara Pati (küçük, şapkalı) | 1. kat, yatağı | Her zaman |
| Usta Kedi | 1. kat, rafı | Keşifte değilse |
| Renkli Çıraklar | 2. kat Turuncu, 3. Gri, 4. Beyaz, 5. Siyah-Beyaz, 6. Üç Renkli | Kat açıksa ve o Çırak'ın etiketi albümdeyse |

**Renkli Çıraklar yeni bir fikir, yeni çizim istemez** (`SideCat(2, ...)` ve r0-r4 etiketleri var). Kedi, o katın kedi köşesinde oturur: minderin üstünde, sepetin yanında (x + 110) ya da kedi kulesinin tepesinde. Süs yoksa aynı noktada döşemede uyur. Boyu 150. Süs almak böylece bir kediye yer yapmak olur. Kara Pati, Usta Kedi ve Gölge ayrı kedilerdir; Çıraklar onların yerine geçmez.

**Misafirler** dolaşmaz, sabit yerde hafifçe sallanır. Boy 140-230 (bahçede en çok 270), ayak y -340.

| 2 | 3 | 4 | 5 | 6 |
| --- | --- | --- | --- | --- |
| 330 | -345 | -290 | 330 | 330 |

Kat başına bir misafir olur, sığmayan bahçede bekler. 1. kata misafir gelmez: Kara Pati ve kaplar kapanmaz. Kontes, katın sağında kirişe asılır (x 340). Hediye başın üstünde değil, misafirin yanında **yerde** durur (x + 95, 72 × 72).

---

## 6. Ekran: tabela, kilit, kaydırma, dokunma

**Yerleşim (2060 yüksekliğe göre)**

| Bölüm | Üstten | Yükseklik |
| --- | --- | --- |
| Üst çubuk ve başlık | 12 | 246 |
| Kule penceresi | 258 | 1640 (bugün 1782) |
| Alt çubuk | 1908 | 140 |

Alt çubuk: solda "Alt kat" ve "Üst kat" okları (120 × 120), ortada **"Süsle" (520 × 120), tek ana eylem**. Hiçbiri katın üstüne binmez. Pencerede her an iki katın biraz fazlası görünür. Bildirim alt çubuğun hemen üstünde, y 1830'da çıkar.

**Tabela.** Her katta aynı yerde: solda, x -470 ile 0, y 269 ile 337; kirişten iki zincirle asılı çizilmiş tahta. Yazı oyun yazısı, 30 px, krem üstüne koyu kahve. Kilit karartısının **üstünde** kalır, her durumda okunur. Tamir düğmesi ayrı durduğu için kat adı iki kez yazılmaz.

**1. katta mutluluk** tabelanın sağına, aynı banda girer: x 40 ile 470, kalp + çubuk + para simgesi ve "+%10". Dokununca açıklama çıkar.

**Üç hâl**

| Hâl | Görünüş |
| --- | --- |
| Sıradaki kat | Gerçek oda, %50 karartma, ağlar, tahta çakılı pencere, çarşaflı eşya. Ortada tek kart (620 × 260): "Tamir et: 300 altın" düğmesi 460 × 120 |
| Daha yukarısı | Kapalı panjurlu taş duvar, okunur tabela, küçük kilit, "Önce 3. katı aç" |
| Açık | Tamamı aydınlık |

**Tamir anı (yaklaşık 1,5 sn):** tahtalar düşer, çarşaf kalkar, ağlar silinir, en son katın ana ışığı yanar. Bugünkü iki dokunuşlu onay kalır.

**Kaydırırken.** Kule boyunca aynı kiriş, aynı tabela yeri ve yan sarmaşık göz için sabit çizgidir. Her katın baskın rengi değiştiği için hızlı kaydırınca da nerede olunduğu bellidir. Arka plan ayrıca kaymaz, sade kalır.

**Dokunulanlar:** Kara Pati, Usta, iki kap (160 × 150), misafir, renkli Çırak, tamir düğmesi, mutluluk göstergesi. Süsle açıkken yalnızca süs yerleri. **Dokunulmayanlar:** mobilya, pencere, tabela. Tabelaya dokunma tepkisi de verilmez.

---

## 7. Sanatçıya çizim listesi

Stil hikâye sahneleriyle aynı: koyu kahve kontur, düz gölge. 4:3 çizilir, 1020 × 760'a kesilir. Harf yok.

| # | Çizim | Not |
| --- | --- | --- |
| 1-6 | Altı oda, "sonra" hâli | Sabit mobilya resmin içinde. Kedi, misafir, süs, tabela **yok**. Raf ve demir kollar var |
| 7 | Bahçe | 1020 × 320, saydam üst kenar |
| 8 | Kapalı panjurlu taş duvar | 1020 × 760, kapalı katların hepsinde |
| 9 | Tamir parçaları, tek sayfa | Çapraz tahtalar, iki boy çarşaf, moloz ve toz yığını, sönük kül, asılı boş tabela |
| 10 | Süsler, tek sayfa (8 parça) | Balkabağı zinciri, yıldız zinciri, ay çiçeği saksısı, peri mantarı saksısı, kristal küme (bugün yıldız çıkıyor), yumak sepeti, kedi kulesi, mumlar. Ölçüler bölüm 3 |

"Önce" hâli için ayrı oda resmi istenmez: oda + karartma + 9. sayfanın parçaları + var olan `shop_web`. Tek eşyası bozuk çizimler (düşük raf, kırık sıra) **ek iş**, ilk sürüme girmez.

**Olduğu gibi kullanılanlar:** çatı ve tepesi, `tower_flags`, `shop_bed`, `master_cushion`, `realm_cushion` (Minder süsü), `lantern_1`, `w_kure`, bütün kediler ve müşteriler, `kibble`. Oda dili için örnek: `feri_room` ve `library_bg`. Bunlar kopyalanmaz, kule kendi odalarını alır.

Toplam 10 sayfa. Önce **1. kat ve 2. kat** çizilip oyunda görülmeli. İkisi birlikte iyi durursa kalan dördü istenir.

---

## 8. Geliştirici sırası

1. Alt çubuk, bildirim yeri, sabit misafirler, yerdeki hediye, okunur tabela. Çizim beklemez.
2. Süs yerleri ve yeni süsleme penceresi; eski kayıt denemesi: 0, 6 ve 20 serbest süslü üç kayıt açılır, konumlar birebir aynı kalır.
3. Oda resimleri, `GroundH` 320, tamir anı.
4. Renkli Çıraklar.

**Deniz'e tek soru:** Süsler artık belirli yerlere otursun mu? Havada duran süs biter ama her yere koyma özgürlüğü kalkar. Önerim evet; eski süsler oyuncu isteyene kadar yerinde kalır.
