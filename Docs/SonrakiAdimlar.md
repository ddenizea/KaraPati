# Sonraki adımlar: hikâyenin sonu, yavru huyları, "Sır" kartı

23 Aralık 2026. Yalnızca tasarım, kod değişmedi. Karar Deniz'in. Emek: **küçük** = 1 gün altı, **orta** = 1-3 gün (tahmin).

## Karar verildi (Deniz)

- **Bitiş ekranı:** evet, iki hedefli hâli (bölüm 1).
- **Yavru huyları:** evet, beşi birden (bölüm 2).
- **"Sır" kartı:** evet, bölüm sonunda. 12. bölümde **yok** (bölüm 3).
- **Kule fotoğrafı:** yok.
- **Kule katları:** 4, 5 ve 6. kat 2000 / 4000 / 7000 altın.

Açık kalan konu: **Yıldız ve Mühür** (bölüm 5). Bölüm 4 beklemede, oradaki küçük seçenek olarak duruyor. Aşağıdaki "küçük seçenek"ler artık yalnızca kayıt için duruyor.

## 1. Hikâye bitince

**Bugün.** Ekranda "Hikâye tamamlandı! ... Yeni maceralar yakında..." yazıyor ve yalnızca kartpostal düğmesi var. İki sorun:
- Söz veriyoruz ama tarih yok, oyuncunun yapacağı şey de görünmüyor.
- **Pati Mührü yalnızca hikâye görevlerinde harcanıyor.** 12. bölümden sonra siparişler, albüm ve Büyük Dilek (60 mühür) işe yaramayan bir ödül verir.

Tahminim: oyuncu sevdiği karakterlerle kalmak ve yarım işini bitirmek ister. İkisi de oyunda var, gösterilmiyor.

**Önerim (orta, çizim yok): aynı yerde iki küçük hedef.** Balo resmi üstte kalır, görevlerin üç satırı şöyle olur:

| Satır | Tam olarak ne yazar | Düğme |
|---|---|---|
| 1 | **Hikâye tamamlandı! Dükkân artık senin.** / The story is complete! The shop is yours now. | Kartpostal / Postcard |
| 2 | Bir sonraki basamağına en yakın müşterinin resmi. **Minik Boo ile dostluk: 7/9** / Friendship with Little Boo: 7/9 | Git (Dostluk Defteri) |
| 3 | Sırayla, bitmemiş ilk iş: **Büyük Dilek: 40/128**, **Usta Kedi: 3. seviye**, **Kule: 4. kat 2000 altın**, **Albüm: 19/25** | Git (o işin bugünkü penceresi) |

- Dilek yoksa 3. satır Usta'ya geçer. Biten işin yerine sıradaki gelir.
- Hepsi bitince iki satırın yerinde: "Bütün işler bitti. Kara Pati kucağında uyumak istiyor." / "All done. Kara Pati wants to nap on your lap."
- **Mühür:** bölüm 4'e bak. Buradaki eski önerim (mühür yerine 5 altın) geri çekildi.

**Küçük seçenek (küçük, çizim yok):** yalnızca yazı değişir: "Hikâye tamamlandı! Dükkân artık senin. Dostların seni bekliyor." Altında "Dükkâna dön" düğmesi. Mühür sorunu kalır.

## 2. Yavruların huyları

**Bugün [kod].** Beş rengin yeteneği var (şanslı, karıştırıcı, çalışkan, çevik, sadık), ama yalnızca yavru **Çırak olunca** görünüyor. Yavruyken hepsi aynı: 10-16 saniyede bir eşya iter ya da eşyanın üstünde uyur. Usta yastığındaysa yavruyu yaklaşık 10. saniyeden sonra kovalar, yani huyu görmeye vakit kalmaz.

**Önerim (orta, çizim yok): her yavru gelince bir kez kendi huyunu gösterir.** Büyüyünce göreceği yeteneğin küçük hâlidir. Bugünkü oturma, yürüme ve uyuma çizimleri yeter.

| Renk (gelme olasılığı) | Huyu | Yardımı | Anlattıracak an |
|---|---|---|---|
| Turuncu Tekir (%35) | **Hediyeci:** ağzında 1. seviye bir malzemeyle gelir, eşinin yanına bırakır | Bekleyen siparişin zincirinden 1 malzeme. Bu davranış ilk iki yavruda zaten var | "Bana hediye getirdi!" |
| Gri (%30) | **Kazan bekçisi:** kaynayan kazanın önüne oturur, gözünü ayırmaz | İksir 5 saniye erken biter. Kazan boşsa içine bakıp "Miyav?" der | Boş kazana hayretle bakması |
| Beyaz (%20) | **Titiz:** iki eş malzemeyi patisiyle yan yana getirir, sonra oturup bakar | Birleştirmeyi oyuncu yapar | Masayı düzelten kedi |
| Siyah-Beyaz (%12) | **Kuyruk avcısı:** kendi kuyruğunu kovalar, başı döner, oturur | Yok, yalnızca güldürür | Dönüp oturduğu an |
| Üç Renkli (%3) | **Uğurlu:** ilk sıradaki müşteriye gidip oturur, müşteri sevinir | O sipariş 5 altın fazla verir | Nadir geldiği için ekran görüntüsü |

**Kurallar**
- Huy 2-4 saniye sürer, ziyaret başına bir kez olur. Usta huy bitmeden kovalamaz.
- Huy hiçbir eşyayı kilitlemez, birleştirmez, harcamaz. Yer yoksa huy atlanır.
- Oyuncu eşya tutarken huy başlamaz; yavruyu tutunca biter.
- Yazı her renkte yalnızca ilk kez çıkar, örneğin "Bu yavru hediye getirmeyi seviyor!"
- İlk Çırak'a kadar bugünkü ilk dakikalar aynen kalır. "Az hareket" açıkken kuyruk avcısı yalnızca oturur.

**Küçük seçenek (küçük, çizim yok):** yalnızca Turuncu ve Beyaz. İkisi yavruların yarısından fazlası, ikisinin de kodu büyük ölçüde hazır (`Bring`, `DoPush`).

## 3. "Sır" kartı

**Önerim (küçük, çizim yok): yeni pencere yok.** Bölüm bitince "Bölüm tamamlandı!" satırının altında tek soru çıkar. Aynı soru Cadı Dosyası'nda o bölümün üstünde durur.

**Küçük seçenek (küçük):** soru yalnızca Cadı Dosyası'nda durur. Ama dosyayı açmayan oyuncu görmez.

| Bölüm | Soru (TR) | Soru (EN) | Cevap |
|---|---|---|---|
| 1 | Mahzenin anahtarı hangi kedide? | Which cat has the cellar key? | 2 |
| 2 | Cadı aynanın içine nasıl düştü? | How did the Witch end up inside the mirror? | 3, 6 |
| 3 | Bu dev kedi Cadı'yı neden götürdü? | Why did the giant cat take the Witch? | 5, 6 |
| 4 | Gölge neden evine dönmedi? | Why didn't Shadow go back home? | 6 |
| 5 | Kara Pati, Gölge'ye ne söyleyecek? | What will Kara Pati say to Shadow? | 6 |
| 6 | Bu kalın sis nereden geliyor? | Where does this thick fog come from? | 7-9 |
| 7 | Feri neden unutulduğunu sanıyor? | Why does Feri think she was forgotten? | 8, 9 |
| 8 | Feri, yüz yıl geciken mektuba ne diyecek? | What will Feri say to a letter that is a hundred years late? | 9 |
| 9 | Feri Hanım, Kurbağa Prens'i nereden tanıyor? | How does Miss Feri know the Frog Prince? | 10-12 |
| 10 | Yanık satırda eksik olan ne? | What is missing from the burnt line? | 11 |
| 11 | O gece baloda ne oldu? | What happened at the ball that night? | 12 |

**Denetim.** Her soru, o bölümün sonuna kadar söylenen sözlere, oyundaki metinlere ve `HikayeSezon2.md`'ye göre yazıldı. Bilerek kaçındıklarım:
- 2'de "kim kapattı" demedim, birinin yaptığını ele verirdi.
- 9'da "neden kurbağaya çevirdi" demedim, bu yanlış bilgi olurdu.
- 11'de Prens'in kaçtığını ve oylamayı anmadım; ikisi de 12. bölümün sırrı.
- 12. bölümde kart yok (Deniz'in kararı); yalnızca bitiş ekranı görünür.

## 4. Mühür (beklemede; yerine bölüm 5 tartışılıyor)

**Deniz'in fikri:** Pati Mührü, başka oyunlardaki elmas gibi enerji alsın.

**Görüşüm:** fikir doğru, ama yalnızca **hikâye bitince**. O zaman mühür boşa gitmez, yeni pencere ve para gerekmez.

**Hikâye sürerken neden olmasın?**
- Mühür hikâyenin bedelidir. 9-12. bölümlerde bir görev 21-33 mühür ister. Yanlışlıkla enerjiye harcayan oyuncu tamamen kilitlenmez, siparişler hep mühür verir. Ama hikâyesini kendi eliyle geciktirir, bunu da tuzak gibi hisseder.
- Gerek de yok. 5. seviye bir eşya 80 altın verir [kod], bugünkü "+" ile bu 40 enerji eder. O eşya 9-29 dokunuş ister. Yani altın, enerjiyi zaten fazlasıyla karşılıyor.

**Önerim (küçük, çizim yok)**

| Durum | "+" düğmesi ne teklif eder |
|---|---|
| Hikâye sürüyor | Bugünkü gibi: 10 enerji, 20 altın |
| Hikâye bitti, en az 10 mühür var | **20 enerji, 10 mühür** |
| Hikâye bitti, mühür yetmiyor | Bugünkü altın teklifi |

- Her seferinde tek teklif çıkar, seçim karmaşası olmaz. Altın kuleye kalır.
- **Büyük Dilek'in 60 mührü 120 enerji eder:** yarım çubuktan fazlası, yani bir sonraki dileğe başlamaya yeter. Ödül yeniden anlamlı olur.
- Mühür yerine 5 altın kuralı kalkar. Ödül ekranları hiç değişmez.
- Enerji bitince pencere kendiliğinden açılmaz; teklifi oyuncu "+" ile ister. Gerçek para yoktur.
- Sonradan yeni bölüm eklenirse teklif altına döner, eldeki mühür hikâyede kullanılır.

**Açık söylenmesi gereken yan etki:** kedilerin yardımıyla hikâyeden sonra enerji neredeyse hiç bitmez. Bence sorun değil: Deniz öteki oyunu tam bu yüzden bıraktı. Ama altın bunu bugün de yapıyor; "enerji gerçekten sınır mı?" sorusu ayrıca ölçülmeli.

**Yazılar**

| Yer | TR | EN |
|---|---|---|
| Soru (Kara Pati) | 20 enerji 10 mühür tutuyor. Hikâye tamam, mühürlerin artık kazanı da yakar. Beklersen her 2 dakikada 1 enerji kendiliğinden gelir. | 20 energy costs 10 seals. The story is complete, so your seals can light the cauldron now. If you wait, 1 energy comes by itself every 2 minutes. |
| Düğme | 10 mühre al | Buy for 10 seals |
| Öteki düğme | Vazgeç | (bugünkü çeviri) |
| Alınca | +20 enerji! Kazan fokurduyor. | +20 energy! The cauldron is bubbling. |
| Bitiş ekranı ilk açılınca, bir kez | Mühürlerin boşa gitmez! Enerjin azalınca + düğmesine dokun. | Your seals won't go to waste! When energy runs low, tap the + button. |

**Diğer seçenek:** hikâye sürerken de açık olsun, ama yalnızca **artan** mühür satılsın: satıştan sonra sıradaki görevin bedeli elde kalmalı. Güvenlidir, ama görevi yapabilen oyuncu zaten görevi yapar. Teklif seyrek görünür, neden bazen çıktığını anlatmak zorlaşır.

**Fikrin olduğu gibi yapılmasındaki sorun:** başka oyunlarda elmas hikâyenin bedeli değildir, bizde mühür öyledir. İki işi aynı anda yaparsa oyuncu "hikâye mi, enerji mi?" diye seçmek zorunda kalır.

## 5. Yıldız ve Mühür (tartışma, karar yok)

**Deniz'in fikri:** müşteriye malzeme verdikçe yıldız gelir, hikâye yıldızla ilerler. Pati Mührü az bulunan, değerli bir şey olur.

### 5.1 Dürüst cevap

- **Yıldız tek başına yenilik değildir.** Bugün mühür ne yapıyorsa onu yapar: siparişten gelir, onarımı öder. Yalnızca adı ve resmi değişir.
- **Asıl kazanç nadir mühürdür.** Büyük Dilek, bölüm sonu ve son albüm ödülü bugün siparişle aynı şeyi veriyor. Nadir mühürle bu anlar özel olur. Hikâye parasını enerjiye harcama tehlikesi de kalkar.
- **Kayıp:** öğrenilecek üçüncü sayı ve biraz "satış oyunu" havası. İlk dakikalar ağırlaşmamalı.
- **Gözden kaçan sorun:** hikâye bitince bu kez yıldız işe yaramaz olur. Çözümü 5.3'te.
- **Haunted Merge:** oyuncu yorumlarına göre hikâye yıldızla ilerliyor ve yıldız bedelinin çok yükselmesi şikâyet konusu; yeşil elmas bitince ödeme isteniyor ([ABD](https://apps.apple.com/us/app/-/id6752369665), [Avustralya](https://apps.apple.com/au/app/haunted-merge-horror-story/id6752369665?see-all=reviews&platform=iphone) mağaza yorumları). Yıldızın orada siparişten geldiğini Deniz söylüyor, kaynakta doğrulayamadım. Elmasın orada neye harcandığını bilmiyorum.

**Görüşüm:** yön doğru, kazancı orta. Yapmaya değer, ama Deniz oynadıktan sonra ve aşağıdaki sınırlarla.

### 5.2 Yıldız değil, "Işık"

Yıldız bizde dolu: altın paranın üstünde, seviye resminde, Yıldızlı Yavru'da ve Yıldız Tozu'nda var. Önerim **Işık** (EN: Light). Hikâyenin kendisi ışık: lambalar, fenerler, Feri'nin feneri, avize. "Siparişler Işık getirir, Işıkla dükkânı onarırsın."
- Çizim: **camgöbeği alevli küçük fener**. Altın ve şimşek sarı olduğu için sarı olmamalı. Bir yeni çizim.
- Deniz yıldız isterse: camgöbeği, kedi kulaklı bir yıldız. Paradaki yıldızdan böyle ayrılır.

### 5.3 Nereden gelir, nereye gider

| | **Işık** (bugünkü mührün yerine) | **Pati Mührü** (nadir) |
|---|---|---|
| Gelir | Siparişler, ilk beş +6, ipuçları, keşif, dost hediyeleri, Büyük Dilek 60 | Bölüm sonu 3, büyük son 10, seviye 1, Büyük Dilek 5, albüm seti 3, tam albüm 10, takvim haftada 3, Can Dostu olunca 3 |
| Sıklık | Bugünkü kadar | Oynanan günde kabaca 2-4 (tahmin) |
| Gider | Yalnızca hikâye görevleri | Aşağıdaki üç şey |
| Hikâye bitince | Biriken her 50 Işık kendiliğinden 1 mühür olur | Aynı |

Gece Sepeti mühür vermez; her gün gelen şey nadir olmaz. Mühre geçen küçük ödüller Işık gelirini biraz azaltır. Bölüm süresi yeniden ölçülmeli.

**Mühür ne alır (ilk sürümde yalnızca üç şey)**

| Ne | Bedel | Neden |
|---|---|---|
| Enerji çubuğunu doldur | 5 | 100-200 enerji. "+" sorusunda bugünkü altın teklifinin yanında ikinci düğme olur; "Vazgeç" kalır, oyuncu seçer |
| Usta'yı keşiften hemen çağır | 2 | Ödülü tam gelir |
| Nadir kule süsü | 20 | Altınla alınmaz, süresi dolmaz. Bir yeni çizim |

Baloncuk ve iksiri hemen bitirme altınla kalır; altın son bölümlerde zaten birikiyor (`AltinDengesi.md`).

**Mühür asla istemez:** hikâye görevi, sipariş, ipucu, Büyük Dilek, yavru ya da Usta, depo yeri, masada takılınca kurtulmak. Süreli teklif, kendiliğinden açılan pencere ve "az kaldı" baskısı yok.

**İleride gerçek parayla satış:** tasarım buna engel değil, çünkü oyunu bitirmek için mühür hiç gerekmez. Bu ayrı bir karar; burada ne öneriyorum ne de sayıları ona göre kuruyorum.

### 5.4 Üst çubuk (390 px)

Bugün dolu: seviye, altın, mühür, balkabağı, enerji. Altıncı sayı sığmaz, sığdırılırsa yazılar okunmaz.
- **Işık, mührün bugünkü yerine geçer.** Hikâye ve sipariş bu sayıya bakar.
- **Nadir mühür çubukta durmaz.** "+" sorusunda, keşif penceresinde ve süs satın alınan yerde "Sende: 12 mühür" yazar. Kazanılınca kısa bildirimde görünür.

### 5.5 Yazılar ve hikâye

- "Mühür" geçen 41 metin satırı var, birkaçı konu dışı (Mühürlü Mektup gibi). Kalanı iki dilde elden geçer.
- Kara Pati'nin geçidi pati iziyle mühürlemesi aynen kalır; nadir mühre daha da uyar.
- Böcek, Baykuş, Profesör ve Kontes'in günlük hediye sözleri mühür diyor. Bu dört söz Işık'a göre yeniden yazılır.
- Usta mühür vermez. Keşiften getirdiği 2 ya da 4 mühür Işık olur.
- İlk dakikalarda yalnızca Işık anlatılır. Nadir mühür ilk kez 1. bölümün sonunda gelir: "Pati Mührü! Az bulunur. Enerjini doldurur, Usta'yı eve çağırır." / "A Paw Seal! These are rare. They refill your energy and call the Master home."

### 5.6 Eldeki kayıt

- Bugünkü bütün mühürler **bire bir Işık** olur. Hikâyede kimse geri düşmez.
- Üstüne geçmişin hakkı verilir: biten her bölüm için 3, birinci seviyeden sonraki her seviye için 1 nadir mühür. 12 bölümü bitiren 13. seviye oyuncu 48 alır.
- Bir kez çıkan yazı: "Mühürlerin Işık oldu, hiçbir şey kaybetmedin! Emeğin için {0} nadir Pati Mührü de senin." / "Your seals turned into Light, so you lost nothing! And here are {0} rare Paw Seals for all your work."

### 5.7 Sıra ve emek

1. Deniz bugünkü hâliyle 2-3 gün oynar. Aynı anda iki şey değişirse neyin iyi geldiğini bilemeyiz.
2. Sonra Işık ve Mühür: **4-6 gün** (tahmin; kod, yazılar, iki çizim, kayıt geçişi, yeniden denge ölçümü).
3. Kule bundan **sonra**. Nadir süs kuleye gireceği için çizimi bir kez yapılır.
4. Oyunu yabancılar oynamadan önce bitmeli. Kayıt geçişi o zaman çok daha kolay.

**Önerim:** yukarıdaki gibi, oynadıktan sonra yap. **Karar ölçüsü:** Deniz oynarken Büyük Dilek ve bölüm sonu ödülleri sıradan geliyorsa yapılır; gelmiyorsa küçük seçenek yeter.

**Küçük seçenek (1 günden az):** mühür bugünkü gibi hikâyeyi öder, hikâye bitince "+" 10 mühre 20 enerji verir (bölüm 4). Yeni para, çizim ve kayıt geçişi yok. Eksiği: hikâye sürerken Büyük Dilek özel bir şey vermez.

## Işık ve Pati Mührü: minyonların ortak önerisi (23 Aralık 2026, Deniz'in kararını bekliyor)

Tasarımcı, veri analisti ve UI iki turda tartıştı. Yukarıdaki "Yıldız ve Mühür" bölümüyle çelişen yerde bu özet geçerlidir.

- **Işık** (küçük fener): bugünkü mührün yerini alır. Aynı yerlerden, aynı miktarda gelir; hikâye onunla ilerler.
- **Pati Mührü** az bulunur: günlük ödül 1 (7. gün 3), günün 5. siparişi 1, Dolunay Seferi 1, Büyük Dilek 3, bölüm sonu 2, büyük final 7, etiket takımı 3, bütün etiketler 5.
- **Harcama:** 5 mühür = 50 enerji; 5 mühür = istenen türden 3 eşya (4. seviye); 25 mühür = nadir kule süsü. Hikâye, sipariş ve kediler asla mühür istemez. Her harcama iki dokunuş.
- **Altınla enerji** kapanmaz, gün içinde pahalanır: 3 kez 20, sonra 40, 60, 80, en çok 100; ertesi gün yine 20.
- **Hikâyeden sonra:** 250 Işık = 1 mühür, günde en çok 1.
- **Eski kayıt:** mühürler bire bir Işık olur, üstüne 10 mühür.
- **Üst çubuk:** mühür balkabağının yerine, balkabağı yan düğmelere.
- **Zaman:** Deniz 2-3 gün oynadıktan sonra, kuleden önce. 4-6 gün (tahmin), iki çizim.
- **Fikir ayrılığı:** UI eşya sandığını sonraya bırakmak istiyor; analist mührün değerini asıl onun taşıdığını ölçtü. Tasarımcı Büyük Dilek için 5 istedi, analist 3.
