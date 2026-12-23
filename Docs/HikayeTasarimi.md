# Hikâye Tasarımı: Elinle Onar ve Bölüm 7-9

Durum: On iki bölümün 96 görevi oyunda ve elle oynanıyor (Bölüm 10-12'nin tasarımı: `HikayeSezon2.md`); Deniz Bölüm 1'i oynadı ve beğendi. Bölüm 2-12 yalnızca otomatik testten geçti. Bölüm 7-12'nin mühür sayıları başlangıç değeridir, denge denemesi bekliyor.

**Amaç:** Hikâyede oyuncu düğmeye basıp izlemesin; işi sahnede kendi parmağıyla yapsın.

**Akış:** "Yap" düğmesi → 5-20 saniyelik iş → sahne değişir → karakter konuşur.

## 0. İki kedi kuralı

| | Kara Pati | Usta Kedi |
| --- | --- | --- |
| Kim | Dükkânın ve hikâyenin kahramanı, pelerinli ve cadı şapkalı | Izgarada yavruları birleştirerek yetişen kedi |
| Adı, rengi | Hep aynı | Oyuncu seçer |
| Hikâyede işi | Yola çıkar, sırrı çözer | Dükkânda kalır, ızgarayı yönetir, yola yardım gönderir |
| Resmi | Yalnızca kendi çizimleri (`karapati_*`) | Oyuncunun seçtiği renkteki usta çizimi |

- Biri ötekinin yerine konuşmaz, resmi kullanılmaz. Siyah renkli Usta Kedi de Kara Pati değildir.
- **Gölge üçüncü kedidir:** Cadı Hanım'ın ilk kedisi; iri, koyu mor-siyah, pelerinsiz ve şapkasız. Görünüşü Bölüm 6'nın yeni çizimindeki gibidir. Konuşma resmi kendi çizimidir (`Cats/golge_sit`); yumak oyunundan sonra, sözü üzgün değilse gülümseyen hali kullanılır (`Cats/golge_happy`, görevde `happy = true`).

## 1. Mekanikler

Hepsinde: tek parmak, süre yok, kaybetme yok, ceza yok.

| Mekanik | Oyuncu ne yapar | Biter | Süre |
| --- | --- | --- | --- |
| **Dokun** | Parlayan 2-6 yere tek tek dokunur ya da parmağını üstlerinden geçirir | Hepsi yanınca / düşünce | 3-8 sn |
| **Sil** | Kiri, buğuyu ovar; aynı hareketle kediyi okşar | Yüzde 80 temizlenince kalanı kendi açılır | 5-8 sn |
| **Yerleştir** | 1-3 parçayı gölgesinin üstüne sürükler | Yakına gelince parça kendi oturur | 5-12 sn |
| **Çevir** | Anahtarı, vanayı, kadranı parmağıyla döndürür | Hedef açıya gelince "klik" | 4-8 sn |
| **Çiz** | Işıklı yolu parmağıyla izler | Yolun sonuna gelince. Parmak kalkarsa kaldığı yerden sürer | 4-10 sn |
| **3 Eşyayı Bul** | Kalabalık bir resimde istenen 3 eşyaya dokunur | Üçü de bulununca | 10-20 sn |
| **Ezgi** | Üç kurbağanın söylediği ezgiyi aynı sırayla dokunarak tekrar eder; her turda bir nota uzar | Ezginin tamamı bir kez doğru çalınınca. Yanlış dokunuş zararsızdır, çalarken dokunmak gösterimi keser | 10-18 sn |

Bazı görevler bilerek **tek dokunuş** kalır: büyük an (çan, eve dönüş) kendisi yeter.

### Ortak kurallar

- **Anlatım:** Bir mekanik ilk kez çıktığında pati işareti hareketi bir kez gösterir. Yazı en fazla bir cümle.
- **Takılana yardım:** 5 saniye hareketsizlikte sıradaki yer parlar, 10 saniyede pati hareketi yeniden gösterir.
- **Atla:** Köşede hep durur. Basınca iş kendi tamamlanır, ödül aynıdır.
- **Vazgeç:** Geri dönülürse mühür harcanmaz, sahne eski haline gelir.
- **Geri bildirim:** Her adımda küçük ses ve parıltı, sonda bugünkü mühür sesi ve patlama.
- **Ödül:** Bugünküyle aynı (15 XP, 2 balkabağı, etiket). Ek mühür veya altın yok; ekonomi değişmez. Asıl ödül, sahnenin elinin altında değişmesi.
- **Dokunma alanı:** En az 120 birim (1080 genişlikte). Hedefler yakınsa alanlar üst üste binmez.

### 3 Eşyayı Bul: ayrıntı

**Ne zaman çıkar:** Ara sıra gelen bir sürprizdir, her sahnede olmaz.
- Bir bölümde en fazla bir kez; bazı bölümlerde hiç yok.
- Hep aynı sırada gelmez, oyuncu önceden kestiremez.
- Yalnızca hikâyede gerçekten bir şey aranıyorsa kullanılır.
- On iki bölümde 6 kez var: Bölüm 1, 4, 7, 9, 10 ve 12.

**Nasıl oynanır:**
- Sahnenin önüne yakın plan bir resim açılır. Altta aranan 3 eşyanın resmi ve adı durur.
- Resimde 12-18 başka eşya vardır. Aranan eşyanın en az yarısı görünür; hiçbiri yalnızca renginden ayırt edilmez.
- **Doğru:** Eşya parlar, alttaki yerine uçar, Kara Pati kısa bir şey söyler. Sıra serbest.
- **Yanlış:** Dokunulan yerde küçük bir toz bulutu çıkar, başka bir şey olmaz.
- **İpucu düğmesi:** Sınırsız ve bedava. Bir eşyanın bulunduğu bölgeyi aydınlatır; ikinci basışta eşya kıpırdar. 12 saniye bir şey bulunmazsa düğme hafifçe zıplar. Reklam veya para istemez.
- Üç eşya hikâyede hemen işe yarar. İşe yaramayan eşya aratılmaz.

## 2. Mevcut 48 görev

Aynı mekanik art arda gelmez, bölüm geçişlerinde de. 44 görev oynanır, 4 görev tek dokunuş kalır.

### Bölüm 1: ilk deneme

Altı mekaniğin hepsi burada tanıtılır. Yeni çizim gerekmez. Çalışma sırasında sahne üstündeki yuvarlak düğmeler gizlenir; örümcek ağları tam onların altında duruyor.

| Görev | Mekanik | Ne olur | Bitince |
| --- | --- | --- | --- |
| Örümcek ağlarını temizle | Dokun | İki köşede birer ağ. İlk dokunuşta sarkar, ikincide düşer. İlk iş 3-4 saniyede biter | Kara Pati hapşırır |
| Pencereyi sil | Sil | Kirli camı ovar, temiz cam ve ay görünür | Ay ışığı içeri dolar |
| Rafları onar | Yerleştir | Eğri iki rafı yerine sürükler, her biri tok sesle oturur | Şişeler rafa zıplar, not düşer |
| Kazanı yak | Çevir | Kazanın çevresinde iki tur çevirir, her turda alev büyür. Yön serbest | Kazan fokurdar |
| Halıyı ser | Çiz | Parmağını soldan sağa çeker, halı parmağın gerisinde açılır | Dev pati izleri konuşulur |
| Fenerleri yak | Dokun | Tavandaki iki fenere dokunur | Işık yayılır, harita konuşulur |
| Tezgâhı onar | 3 Eşyayı Bul | "Çekmece sıkışmış, içini boşaltalım." Çekmecede **günlük, tüy kalem, mum** aranır | Çekmece rahatlar, tezgâh düzelir, günlük okunur |
| Kara Pati'ye yatak al | Sil (okşama) | Yatak gelir, Kara Pati oturur. Oyuncu başını okşar, gözleri kapanır | Mırlayarak uyur |

- **Çekmecedeki 3 eşyanın nedeni:** Günlük son sayfayı verir, mum onu okutur, tüy kalem yazının Cadı Hanım'a ait olduğunu gösterir.
- Tezgâhın onarım konuşmasından önce bir cümle eklenir: "Tüy kalemi de burada. Bu günlük onun!"

**Denemede bakılacaklar:**
1. Oyuncu ne yapacağını yazı okumadan anlıyor mu?
2. "Atla"ya kaç kez basıyor?
3. Hangi iş 10 saniyeyi aşıyor? (Bul hariç)
4. Bölüm bitince "bir tane daha" diyor mu?

Bölüm 1 beğenilmeden ötekilere geçilmez.

### Bölüm 2-6

| Bölüm | Görev | Mekanik | Kısaca |
| --- | --- | --- | --- |
| 2 | Mahzen kapısını aç | Çevir | Tasmadaki anahtarı kilitte döndür |
| 2 | Mumları yak | Dokun | 4 mum |
| 2 | Kavanoz rafını düzelt | Yerleştir | 3 kavanoz; ilki eline alınınca eğri raflar düzelir, her birinin yanındaki de arkasından zıplar, rafta 6 kavanoz olur |
| 2 | Çalışma masasını topla | Çiz | Masadaki kâğıtların üstünden geç, arkandan deste olur |
| 2 | Zincirli sandığı aç | Dokun | Her dokunuşta bir zincir düşer, üçüncüsü kapağı açar |
| 2 | Büyü dairesini temizle | Çiz | Dairenin çizgisini izle, ardından parlar |
| 2 | Tozlu portreyi sil | Sil | Tozun altından resim çıkar |
| 2 | Sihirli aynayı onar | Yerleştir | 3 cam parçası |
| 3 | Bahçe kapısını aç | **Tek dokunuş** | Bahçe ilk kez görünür |
| 3 | Yabani otları biç | Sil | Parmağın geçtiği ot kesilir |
| 3 | Çeşmeyi çalıştır | Çevir | Vana |
| 3 | Ay çiçeklerini dik | Dokun | Topraktaki 3 yer, dokununca çiçek açar |
| 3 | Korkuluğu giydir | Yerleştir | Şapkayı başına koy |
| 3 | Balkabağı tarlasını düzelt | Çiz | Sarmaşığı çizgi boyunca kes |
| 3 | Ateşböceği fenerlerini as | Dokun | Ateşböcekleri fenerlere girer |
| 3 | Ay kadranını kur | Çevir | İbreyi dolunaya getir |
| 4 | Sisli köprüyü onar | Yerleştir | 3 tahta |
| 4 | Sokak lambalarını yak | Dokun | Lambalar sırayla |
| 4 | Pazar tezgâhlarını kur | Yerleştir | Tente, örtü, balkabağı (direkler çizimde zaten ayakta) |
| 4 | Meydan çeşmesini temizle | 3 Eşyayı Bul | Havuzu tıkayan **notlu şişe, siyah tüy, yumak**. Üçü de Gölge'nin izi |
| 4 | Evlerin camlarını sil | Sil | Pencereleri ov, her birinde ışık yanar |
| 4 | Şenlik bayraklarını as | Çiz | İpi iki çatı arasında çek |
| 4 | Saat kulesini onar | Çevir | Akrep ve yelkovan |
| 4 | Kule çanını çal | **Tek dokunuş** | DONG, bütün kasaba döner |
| 5 | Döner merdiveni sağlamlaştır | Yerleştir | 4 basamak (çizimde dördü eksik) |
| 5 | Kitaplığı düzenle | Dokun | Devrik kitaplar dokundukça doğrulur, sonuncusu açılır |
| 5 | Yıldız haritasını as | Çiz | Yıldızları birleştir, kedi çıkar |
| 5 | Teleskobu onar | Çevir | Bulanık görüntüyü netleştir |
| 5 | Kristal küreyi parlat | Sil | Küreyi ov, Gölge görünür |
| 5 | Kule kazanını yak | Dokun | 3 damla iksir |
| 5 | Ay penceresini aç | **Tek dokunuş** | Ay ışığı dolar |
| 5 | Geçit dairesini çiz | Çiz | Daireyi çiz, sonunda pati izi mühürler |
| 6 | Kristal köprüyü kur | Yerleştir | 3 kristal |
| 6 | Yıldız fenerlerini yak | Dokun | 3 fener |
| 6 | Kırık aynaları birleştir | Yerleştir | Her aynanın bir parçası |
| 6 | Pati izli yolu takip et | Çiz | İzleri tahta kadar takip et |
| 6 | Gölge için yastık bırak | Yerleştir | Yastığı yavaşça önüne koy |
| 6 | Gölge'yle yumak oyna | Dokun | Yumak 3 kez seker, her seferinde Gölge atılır |
| 6 | Kafesin kilidini aç | Çevir | Anahtar |
| 6 | Herkesle eve dön | **Tek dokunuş** | Geçitten birlikte geçilir |

Bölüm 2-6'nın sahneleri artık "önce" ve "sonra" çiziminden kesilen parçalarla kuruluyor. Mekanik bu parçayı açar: Sil ve Çiz parmağın geçtiği yeri, Dokun dokunulan yeri gösterir; Yerleştir ve Çevir bitince parçanın tamamı belirir.

Çeşmedeki "Bul" sahnesinde havuz ve notlu şişe kendi çizimleriyle, öteki eşyalar oyundaki resimlerle duruyor; hepsi havuzun çukurunda, direğin iki yanında. Bölüm 2, 3, 5 ve 6'da hiç "Bul" yoktur.

## 3. Sezon 1'in devamı: Bölüm 7-9

### Yeni sır

Cadı Hanım ile Gölge evde. Ama kasabayı saran kalın sis hâlâ duruyor ve büyüyor. **Kayıp olan ikinci bir cadı var: Feri Hanım.** Böylece "Kayıp Cadının İzinde" adı ikinci bir anlam kazanır.

Bu sır oyunda zaten ekilmiş, müşteriler söylüyor:

- Sis Teyze: Kasabayı saran kalın sis onun örgüsü değil.
- Yarasa Kontes: Sis yüz yıl önce de gelmiş, o zaman da birinin kalbi kırılmış; sis gözyaşı gibi kokuyor.
- Kaptan Pus: Gemisi Gümüş Martı sisin içinde kaybolmuş.
- Pilot Kartal: Sis yüzünden üç mektubu yanlış bacaya atmış.
- Baykuş Kütüphaneci: Sisin kaydı "Kaybolan dostlukların gölgesi" adıyla eski bir kitapta.

### Gerçekte ne oldu (yalnızca ekip için)

1. Cadı Hanım ile Feri Hanım, Profesör Uğultu'nun iki öğrencisi ve en yakın iki dosttu. Feri Hanım denizdeki fenere bakmaya gitti. Sözleştiler: kasabanın ışığı da fenerin ışığı da her gece yanacak.
2. Yüz yıl önce fırtına kasabanın lambalarını söndürdü. Feri Hanım karanlığı görünce unutulduğunu sandı. Feneri söndü, üzüntüsü sise dönüştü.
3. Cadı Hanım olanı anlatan bir mektup yolladı. Mektubu taşıyan Gümüş Martı, fener yanmadığı için kuma oturdu. Mektup hiç varmadı.
4. Cadı Hanım adaya gitmeyi çok denedi. Sis onu her seferinde limana geri getirdi.
5. Bölüm 4'te lambalar yandı, çan çaldı. Feri Hanım umutlanıp üç mektup yazdı. Kartal onları siste yanlış bacaya attı. Cevap gelmeyince sis daha da kalınlaştı.

Kötü karakter yok; bir yanlış anlama var. Gölge'nin küskünlüğünden farkı: iki taraf da yazmış, mektuplar yolda kalmış.

### Roller

- **Kara Pati:** Yola çıkar, arar, onarır, sırrı çözer. Oyuncunun parmağı onun patisidir.
- **Gölge:** Yol arkadaşı. Unutulduğunu sanmanın ne olduğunu bilir, Feri Hanım'a ulaşan o olur.
- **Usta Kedi:** Dükkânda kalır, her bölümde masadan bir yardım yollar. Oyuncunun verdiği adla ve seçtiği renkle görünür. Oyuncunun Usta Kedisi yoksa veya keşifteyse aynı haberi Minik Boo kendi sözleriyle verir; hikâye durmaz.
- **Cadı Hanım:** Sis yalnızca onu geri ittiği için limanda bekler.

### Bölüm 7: Sisli Liman

**Sahne:** Kasabanın altındaki küçük liman. Taş rıhtım, ahşap iskele, postane, iskeleye bağlı tekne, uzakta sis.

**Açılış (Cadı Hanım):** "Dükkân açık, kediler evde... ama bu sis dağılmıyor. Yüz yıl önce de böyle başlamıştı."

| # | Görev | Mekanik | Mühür | Konuşan ve özü |
| --- | --- | --- | --- | --- |
| 1 | Liman tabelasını düzelt | Çevir | 5 | Kaptan Pus: "Ok denizi gösteriyor. Fener Adası! Adını yüz yıldır duymadım." |
| 2 | İskele fenerlerini yak | Dokun | 5 | Sis Teyze: "Bu sis ışıktan kaçmıyor canım. Işığa sokuluyor." |
| 3 | Postanede kayıp mektupları bul | **3 Eşyayı Bul** | 6 | Pilot Kartal: "Bu mektuplar yeni gelmişti! Siste üçünü de yanlış bacaya atmışım. İşte buradalar!" |
| 4 | Mektupları sıraya diz | Yerleştir | 6 | Kara Pati: "'Işığını gördüm. Cevap bekledim. Demek beni unuttun. -F.' Kim bu F.?" |
| 5 | Postane camının buğusunu sil | Sil | 6 | Cadı Hanım: "O karanlık kule... Feri'nin feneri. En eski dostum." |
| 6 | Dolaşmış ağı çöz | Çiz | 7 | Gölge: "Sis Cadı Hanım'ı geri itiyor, bizi itmiyor. Biz gideriz." |
| 7 | Tekneyi hazırla | Yerleştir | 7 | Usta Kedi: "İksirleri masadan yolladım. Dükkân bende, gözünüz arkada kalmasın." |
| 8 | Halatı çöz, denize açıl | **Tek dokunuş** | 8 | Kaptan Pus: "Yüz yıl sonra yeniden denizdeyim. Ahoy!" |

- **Bul sahnesi, postane içi:** **Ay mühürlü mektup** (açık çekmecede), **deniz kabuğu mühürlü mektup** (tezgâhta, bir paketin altından ucu çıkmış), **isli mektup** (şöminenin önünde, yerde). Nedeni: üçü tek bir mesajın parçaları; biri eksik olsa kimin yazdığı ve neden küstüğü anlaşılmaz.
- **7. görevde yüklenenler:** İksir sepeti, el feneri, Gölge'nin yastığı.
- **İpuçları:** *Eski Pul* (2. görevden sonra): deniz feneri resmi, yüz yıllık damga. *Üç Kişilik Fotoğraf* (5'ten sonra): Profesör Uğultu ve iki genç öğrencisi. *Geri Dönen Harita* (6'dan sonra): Cadı Hanım'ın adaya çizdiği yolların hepsi limanda bitiyor.
- **Bölüm sonu (Gölge):** "Bu sisin kokusunu tanıyorum. Unutulduğunu sanan birinin kokusu bu."

### Bölüm 8: Gümüş Martı'nın İzinde

**Sahne:** Sisin ortasında bir kum adası. Kuma oturmuş, hafif yana yatmış eski gemi; yanında Kara Pati'nin teknesi; arkada karanlık fener. Bu bölümde "3 Eşyayı Bul" yok.

| # | Görev | Mekanik | Mühür | Konuşan ve özü |
| --- | --- | --- | --- | --- |
| 1 | Tekneyi kıyıya bağla | Çiz | 5 | Kaptan Pus: "Bu gövdeyi nerede görsem tanırım... Gümüş Martı!" |
| 2 | Yırtık yelkeni yama | Yerleştir | 6 | Usta Kedi: "Kartal'la masadan yumak ve kumaş yolladım. Sağlam dikin." |
| 3 | Pusulayı ayarla | Çevir | 6 | Kara Pati: "İbre hep fenere dönüyor. Gemi de oraya gidiyormuş." |
| 4 | Seyir defterini oku | Dokun | 7 | Kaptan Pus: "Bu benim yazım: 'Fener söndü, hiçbir şey göremiyoruz.' Sis o geceyi bana unutturmuş!" |
| 5 | Geminin dürbününü sil | Sil | 7 | Kara Pati: "Fenerin balkonunda biri var. Bize bakıyor!" |
| 6 | Düdükle tayfayı çağır | **Tek dokunuş** | 7 | Kaptan Pus: "Tayfam! Yüz yıl beni burada mı beklediniz?" |
| 7 | Posta sandığını aç | Dokun | 8 | Gölge: "Cadı Hanım'ın mektubu. Yollamış... ama varmamış." |
| 8 | Taşları izleyip fenere geç | Çiz | 8 | Kara Pati: "İkisi de unutmamış. Bunu ona biz götüreceğiz." |

- Seyir defteri güvertedeki dümen masasında açık durur; üç dokunuşta üç sayfa çevrilir. Dürbün aynı masanın ayağına bağlıdır. Düdük Kaptan Pus'un boynundadır.
- **İpuçları:** *Tayfa Listesi* (1'den sonra): Son satırda "Yük: tek bir mektup, çok acele". *Durmuş Saat* (4'ten sonra): Kasaba lambalarının söndüğü gecede kalmış. *Yarım Fotoğraf* (7'den sonra): Mektubun içinde; genç Cadı Hanım'ın yarısı.
- **Bölüm sonu (Kara Pati):** "Fenerin kapısını yosun sarmış. İçeriden ne ışık geliyor ne ses. Gölge, yanımda kal."

### Bölüm 9: Yüz Yıllık Işık

**Sahne:** Deniz fenerinin kesiti. Altta kapı ve merdiven, ortada Feri Hanım'ın odası, tepede sönmüş büyük lamba.

| # | Görev | Mekanik | Mühür | Konuşan ve özü |
| --- | --- | --- | --- | --- |
| 1 | Kapıdaki yosunu sil | Sil | 5 | Kara Pati: "Altında bir yazı: 'Işığım, dostumun ışığı yandıkça yanar.'" |
| 2 | Merdivenin basamaklarını tak | Yerleştir | 6 | Gölge: "Yukarıda biri ağlıyor. Sessiz ağlamayı bilirim." |
| 3 | Odanın perdesini aç | Çiz | 7 | Feri Hanım: "Kapatın... O ışığa artık kimse bakmıyor ki." |
| 4 | İki yarım fotoğrafı birleştir | Yerleştir | 7 | Feri Hanım: "Öteki yarısı... Bunu saklamış mı?" |
| 5 | Mektubu Feri Hanım'a ver | **Tek dokunuş** | 8 | Gölge: "Mektupta şu yazıyor: 'Lambaları fırtına söndürdü Feri. Ben hâlâ buradayım.'" / "Ben de unutuldum sanmıştım. Meğer beni arıyorlarmış." |
| 6 | Lambanın parçalarını bul | **3 Eşyayı Bul** | 8 | Feri Hanım: "Hepsi duruyormuş. Demek içimden hiç vazgeçmemişim." |
| 7 | Büyük feneri yak | Dokun | 8 | Usta Kedi: "Dükkânın bütün ışıklarını yaktım. Oradan görünüyor mu?" |
| 8 | Işığı limana çevir | Çevir | 9 | Cadı Hanım: "Feri! Bekle, geliyorum!" |

- **Bul sahnesi, Feri Hanım'ın odası:** **Mercek** (rafta, kitapların önünde), **ipek fitil** (masadaki dikiş sepetinin kenarında), **yağ şişesi** (yerde, sandığın yanında). Nedeni: Feri Hanım mektubu okuyunca feneri yeniden yakmak ister ama yüz yıldır parçaların yerini unutmuştur. Lamba bu üçü olmadan yanmaz; bulununca kendileri yerlerine takılır.
- 4. görevde yarının biri Bölüm 8'deki posta sandığından gelir, öteki Feri Hanım'ın duvarındadır. *Yarım Fotoğraf* ipucunu bulmayan oyuncu takılmaz: parça sandıktan her durumda alınmıştır.
- **İpuçları:** *Çentikli Duvar* (2'den sonra): Beklenen her gece için bir çizgi. *Yollanmamış Mektup* (3'ten sonra): "Belki de ışık kendi sönmüştür?" *Küçük Kurbağa Tacı* (7'den sonra): Bir büyü kitabının arasında.
- **Kavuşma resmi:** 8. görevden ve Cadı Hanım'ın sözünden sonra fener sahnesi yumuşakça kavuşma resmine döner (`ReunionScene`, `Rooms/reunion_*`); kapanış konuşması onun üstünde geçer. Sonra bölüm 9'un hali bu resimdir. Sağ alttaki düğme fenere ve geri götürür; bulunmamış ipucu varsa üstünde "!" durur, göz düğmesi de fenere döndürür. Bölümü daha önce bitirmiş oyuncu resmi bir kez, ödülsüz görür (`reunion` ipucu).
- **Bölüm sonu:** Işık sisi yarar. Cadı Hanım tekneyle gelir, iki dost sarılır. Gümüş Martı'nın tayfası Kaptan Pus'a kavuşur.
- **Kapanış konuşması:**
  - Cadı Hanım: "Lambalar sönmüştü Feri. Ben seni hiç unutmadım."
  - Feri Hanım: "Yüz yıl boşuna küsmüşüz. Çay var mı?"
  - Sis Teyze: "Sabah sisini yine ben örerim canım, incecik."
  - Kara Pati: "Dükkâna dönelim. Usta Kedi tek başına bütün hayaletlere yetişemez!"
- **Sezon 2 kancası (Kurbağa Prens):** "Vırak! Bu ses... Beni kurbağaya çeviren cadı bu!" Feri Hanım: "Ay, o sen miydin?"

## 4. Çizim listesi

Bölüm 1 denemesi bunların hiçbirini beklemez. Kediler, karakterler ve sürüklenen eşyalar saydam zeminli ayrı çizimdir. Sahneler Bölüm 2-6'daki gibi birebir aynı kadrajda "önce" ve "sonra" çifti olarak istenir; görevlerin değiştirdiği yerler birbirine değmez.

### Karakterler

| Çizim | Not |
| --- | --- |
| Gölge: oturan, uyuyan | Bölüm 6 çizimindeki kedinin aynısı. Oradan kesilebiliyorsa yeni çizim gerekmez |
| Feri Hanım: üzgün, gülümseyen | Cadı Hanım'dan ilk bakışta ayrılmalı; deniz ve fener temalı |
| Gümüş Martı tayfası: 2 küçük hayalet | Gemi güvertesinde durur |

### Sahneler ve mantık kontrolü

| Sahne | Değişen parçalar | Ne neye dayanıyor |
| --- | --- | --- |
| Liman | Tabela eğri/düz, 3 fener, ağ dolaşık/düzgün, tekne boş/yüklü, cam buğulu/temiz | Tabela direğe çakılı, direk rıhtımda. Fenerler iskele direklerindeki kancalarda. İskelenin ayakları suya iniyor. Ağ iki kazığa gerili. Tekne suyun üstünde ve halatla bağlı |
| Gemi ve kum adası | Yelken yırtık/yamalı, defter kapalı/açık, sandık kapalı/açık, pusula, tayfa yok/var | Gemi kuma gömülü, altı görünmüyor. Yamalanan yelken Kara Pati'nin teknesinin, direğe bağlı. Dümen masası güverteye çakılı; defter ve pusula üstünde. Dürbün ayağına iple bağlı. Sandık güvertede. Geçiş taşları sudan çıkıyor |
| Fener kesiti | Kapı yosunlu/temiz, basamaklar eksik/tam, perde kapalı/açık, fotoğraf yarım/tam, lamba sönük/yanık ve dönebilen ışın | Kule kayanın üstünde. Katların tabanı var. Merdiven duvara bağlı. Perde kornişte, fotoğraf çivide. Lamba tepedeki kaidede |

- Her sahne 1020 × 940. Köşeler ve iki yan kenar yuvarlak düğmelere ayrılır; önemli parça oraya konmaz.
- Kedi, tayfa ve Feri Hanım sahne resmine çizilmez; oyun onları üstüne koyar.
- Işık kaynağa bağlıdır: hale fenerin üstünde durur, gökyüzünde tek başına ışık olmaz. Fenerin ışını lambadan başlar.

### 3 Eşyayı Bul resimleri

Yeni bölümler için yalnızca iki tane gerekir. Her biri: diğer eşyalar içine çizilmiş bir kalabalık resim ve aranan 3 eşyanın ayrı çizimi. Aranan eşyanın altındaki yer boş çizilir, alınınca delik kalmaz.

| Resim | Aranan 3 eşya nerede duruyor | Kalabalık |
| --- | --- | --- |
| Postane içi | Açık çekmece, tezgâh, şömine önündeki zemin | Paketler (yerde yığılı), damga ve terazi (tezgâhta), çanta (kancada), kutular (rafta) |
| Feri Hanım'ın odası | Raf, masa, zemin | Kitaplar (rafta), battaniyeli yatak, çaydanlık (ocakta), deniz kabukları (pencere önünde), sandık (yerde) |

Bölüm 1 çekmecesi ve Bölüm 4 çeşme havuzu ilk denemede eldeki resimlerle kurulur; kalıcı çizimleri sonra gelebilir.

### Küçük parçalar

- Üç kapalı mektup, birleşen iki yarım fotoğraf, iksir sepeti, el feneri, yelken yaması, mercek, fitil, yağ şişesi.
- 9 ipucu simgesi (bölüm başına 3).
- İsteğe bağlı: Bölüm 1 için rulo halı.

**Teslimde kontrol:** Havada duran eşya var mı? Işık kaynağından mı çıkıyor? Kapının iki yanı kapalı mı? Kapalı ve açık hali aynı yerde mi? Üç kedi birbirinden ayrılıyor mu? Aranan eşya telefonda seçiliyor mu?

## 5. Geliştirici notları

### Yapı

- `Core/GameData.cs`: `StoryTask`'a iş türü alanı (`Tap, Touch, Rub, Place, Turn, Trace, Find, Melody`). Parça konumları ve hedefler görev kimliğiyle ayrı bir `TaskActions` tablosunda dursun.
- `Game/TaskAction.cs`: ortak taban (`Build`, `Begin`, bitince geri çağrı, yardım sayacı, atla, vazgeç). `MiniGame` kalıbına benzer; süre ve puan içermez.
- Alt sınıflar: `TouchAction`, `RubAction`, `PlaceAction`, `TurnAction`, `TraceAction`, `FindAction`, `MelodyAction`.
- `HomeScreen.BuildTasks`: "Yap" düğmesi `GM.DoTask` yerine yeni `BeginTask(idx)` çağırır. Türü `Tap` olan ve tanımı olmayan görev doğrudan `DoTask`'a gider.
- Bölüm 2-6: sahneyi `DrawnScenes` kuruyor. Parça konumları `Rooms/*_cuts.json` içinde (`patches`, `spots`); iş katmanı aynı resmi maskeyle açabilir. Sürüklenen eşya için eldeki ayrı resimler kullanılır, sahne parçası yerinden oynatılmaz.
- Konumlar: `HomeScreen.TaskTarget` ve `ChapterScene.targets`. İş katmanı karartmanın üstünde durur.
- İş sürerken yuvarlak düğmeler, ipuçları, bölüm okları, görev listesi ve alt düğmeler kapalı olur. Dükkânda gezen kedi durdurulur.
- Bölüm 1'de iki fenerin merkezleri arası 90 birim. Dokunma alanları orta çizgiden ayrılsın.
- Yatak görevinde Kara Pati önce yatağa getirilir, sonunda `CatSleep` çağrılır; `ApplyShop` bunu bu anda kendisi yapmıyor.

### Mühür ve kayıt kuralı

1. `BeginTask`: sıra ve mühür yeterliliği kontrol edilir, hiçbir şey harcanmaz.
2. İş yalnızca geçici görseli değiştirir.
3. Bitince veya atlanınca `DoTask` **bir kez** çağrılır: yeniden kontrol eder, mührü harcar, `TasksDone` artar, kayıt yapılır.
4. Vazgeçilirse veya uygulama kapanırsa kayıt değişmez. Geri dönüşte `Refresh(false)` sahneyi düzeltir.

Yarım kalan iş kaydedilmez, kayıt biçimine yeni alan gerekmez.

### Bölüm 7-9 eklenirken (yapıldı)

- Yeni görevler yalnızca sona eklenir; kayıt, biten görev sayısını tutuyor. 48 görevi bitirmiş oyuncu Bölüm 7'nin başından sürer.
- Bir bölümün bütün ödülü (XP, altın, mühür, etiket) son görev bitince, konuşmalardan önce verilir ve kaydedilir. Oyun kapanış sırasında kapatılırsa kapanış sonraki açılışta ödülsüz yeniden oynar (`ending_<bölüm>` ipucu, `ResumeEnding`).
- Kapanış konuşmaları bölümün verisinde durur (`Chapter.epilogue`, `thanks`); `PlayEpilogue` onları oynatır, sonra yeni bölümü açar. Bölümün ilk sözü (`Chapter.opening`) bir kez duyulur ve `open_<bölüm>` ipucuyla hatırlanır. Eski kapanışı görmüş 48 görevlik kayıt onu yeniden görmez, yalnızca Bölüm 7'nin ilk sözünü duyar.
- Sahneler `DrawnScenes` içinde `harbor`, `wreck`, `lighthouse` adıyla kurulur; kesim dosyaları `Tools/scene-cut` altında. Resmi değişmeyen görevlerin (düdük, ışığı çevirme) yeri kesim dosyasındaki `spots` listesinden gelir.
- Cadı Dosyası'nın 9 sekmesi iki sıra oldu, Bölümler sayfası kayıyor.
- Feri Hanım'ın konuşma resmi mektubu alana kadar üzgün, sonra güler yüzlü.
- Usta Kedi'nin sözü olan görevde `booLine` doludur: ad ve renk `UstaDisplayName` ile `MasterColor`'dan gelir, Usta Kedi yoksa veya keşifteyse Minik Boo kendi cümlesini söyler.
- Yeni metinler `L.N` ile yazılır, `Lang/strings.csv` dosyasına Türkçe ve İngilizce eklenir.

### Bölüm 10-12 eklenirken (yapıldı)

- Bölümler yine yalnızca sona eklendi: 72 görevi bitirmiş oyuncu Bölüm 10'dan sürer. Kavuşma resmi Bölüm 9'un resmi olarak kalır.
- Sahnelerde kimin durduğu ve ne yaptığı `Game/DrawnScenesSeason.cs`, elle yapılan işler `Game/HomeScreenSeasonActions.cs` içinde. Resmi değişmeyen işler (sayfa, koro, kepçe, damla, taç, vals) `SetSeasonStage`'e gider.
- **Ezgi:** `TaskActionDef.tune` hedeflerin sırasıdır; iki nota eksik başlar, her turda bir uzar. Notalar `Sfx.Note` ile sabit perdeden çalınır (`croak`, `glass`; ikisini de `Tools/make_sounds.py` tarif eder).
- **İki cevaplı soru:** `Story.Picks` (`u_kitap` görevinden, Bölüm 11'in son sözünden ve Bölüm 12'nin kapanışından sonra). İki cevap da doğrudur, ödül aynıdır. Seçim `hintsSeen` içinde `pick_<yer>_<1|2>` olarak durur. Oyun soru açıkken kapanırsa soru yeniden gelir.
- **Müşteri haberleri:** `Story.AllNews`; her üçüncü teslimatta tanıdık bir müşteri genel teşekkür yerine son onarımdan söz eder.
- **Prens'in tacı** konuşma resminde hikâyeye bağlıdır (`GameManager.StoryLook`): Bölüm 12'nin açılışından `s_tac` görevine kadar taçsızdır.
- Resimlerde yazı yoktur: kapıdaki "Vırak" ve sayfadaki sözler oyun yazısıdır.
- Cadı Dosyası'nın 12 sekmesi iki sıradır.

### İş sırası

1. `TaskAction` tabanı, Dokun ve Sil. İlk iki görev telefonda denenir.
2. Yerleştir, Çevir, Çiz, Bul. Bölüm 1 tamamlanır.
3. **Karar noktası:** Kullanıcı Bölüm 1'i dener. Beğenilmezse burada durulur.
4. Bölüm 2-6'ya yayma (yapıldı, Deniz henüz denemedi).
5. Gölge'nin kendi konuşma resmi.
6. Bölüm 7: önce çizimler, sonra sahne, metin ve kayıt denemesi (yapıldı).
7. Bölüm 8 ve 9 aynı sırayla (yapıldı).

**Denenecekler:** yarıda çıkma, çift dokunma, tam yeten mühür, atla, eski kayıt (48 görev), Usta Kedisi olmayan, siyah Usta Kedili ve Ustası keşifte olan oyuncu, İngilizce metin taşması.

## 6. Verilen kararlar (Deniz, 22 Aralık 2026)

1. Yeni sır, ikinci kayıp cadı Feri Hanım.
2. Usta Kedi dükkânda kalır ve masadan yardım yollar.
3. "3 Eşyayı Bul" her sahnede değil, ara sıra çıkar.
