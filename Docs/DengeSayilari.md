# Öneri 3: oyuna girilecek sayılar

23 Aralık 2026. Öneri 2'nin yerine geçer. Ölçüm: her durumda 200 sahte oyuncu, iki ayrı tohum kümesi. Kod yerleri `S\kpweb\Assets\Scripts` içindedir (S: `C:\Users\wmari\AppData\Local\Temp\claude\s\672525276761\scratchpad`). Satırlar 23 Aralık'taki hâle göredir; dosya değişirse adla arayın.

**Öneri 2'den farkı dört şey:** Günün İlk Beşi 3. bölümde başlar, 1-4. bölüm bedelleri değişir, bütün görevlerin bedeli tek tek yazılıdır, ilk Çırak'a kadar yavrular yalnızca yardım eder.

## 1. Kurallar

| Kural | Bugün | Yeni | Kod yeri |
|---|---|---|---|
| Enerji çubuğu | 50, seviye başına +2, en çok 70 | **100, +8, en çok 200**: `Mathf.Min(200, 100 + (level - 1) * 8)` | Core/GameData.cs, `Levels.MaxEnergy`, 1174 |
| Enerji dolumu | 2 dakikada 1 | aynı | Game/GameManager.cs, `EnergyRegenSec`, 28 |
| Yeni oyun | 20 altın, 1 mühür, dolu enerji | aynı (enerji kendiliğinden 100 olur) | GameManager.cs, `NewGame`, 2425 |
| Mama ve su | enerji vermez | İki kap da **tamamen boşken** ikisi doldurulunca **+20**, günde en çok **2** | GameManager.cs, `FillFood` ve `FillWater` |
| Mühür, malzeme seviyesi 1-6 | 1, 1, 1, 2, 2, 3 | **1, 1, 2, 3, 5, 8** | Game/OrderPanel.cs, `StampReward`, 615 |
| Mühür, iksir | 3 | **iki malzemesinin mührü + 1**. İçindeki Sihir'e ayrıca ek yok | aynı yer; `Recipes.PotionStamps` (GameData.cs, 126) kalkar |
| Mühür ekleri | istenen Sihir +1, Can Dostu +1, Kontes +2 | aynı | aynı yer |
| Günün İlk Beşi | yok | Günün ilk **5** siparişine **+6** mühür. Yalnızca `TasksDone >= 16` iken (3. bölüm açılınca); önceki siparişler sayılmaz | OrderPanel.cs, teslim, 746 |
| Zor sipariş (tek 6. seviye eşya) | %15, 24 siparişten sonra | **%12**, 24 siparişten sonra | OrderPanel.cs, `Generate`, 523 |
| Normal sipariş | sınırsız | Toplam en çok **24 birim** (birim = 2 üzeri seviye eksi 1). Aynı siparişte iki tane 5. seviye olmaz. Kontes ve zor sipariş hariç | OrderPanel.cs, `Generate`, 565-569 |
| Büyük Dilek | yok | **128 birim**, tek zincir. Yalnızca oyuncunun kendi sepet dokunuşundan gelen eşya sayılır. Ödül **60 mühür** ve etiket ya da kule süsü | yeni; OrderPanel.cs. İşaret: BoardController.cs, `UseGenerator`, 489 |
| Büyük Dilek ne zaman | yok | En az **20** sipariş, son dilekten sonra en az **10** sipariş, o zincirin sepeti en az **3. seviye**, aynı anda bir tane | aynı |
| Gece Sepeti | yok | Oyun kapalıyken her **30 dakikaya** bir 2. seviye malzeme, en çok **6**. 4. bölüm bitince (`TasksDone >= 32`). Masada 8'den çok boş yer varken | GameManager.cs, yükleme, 2653 yanı |
| Koku izi | rastgele zincir | Usta **%60** olasılıkla bekleyen bir siparişin zincirini getirir | Game/KittenChaos.cs, `ProduceForMaster`, 515 |
| Kısa Gezinti | 5 enerji | **bedava** (`Energy = { 0, 10, 20 }`) | GameData.cs, `Expeditions`, 1276 |
| İlk yavrular | 30 saniye sonra, rastgele | İlk Çırak'a kadar itme ve uyuma yok. 1. yavru 2. görevden sonra masaya dönünce **3 saniyede**, 2. yavru **30 saniye** sonra. İkisi de bekleyen siparişin zincirinden 1. seviye eşya getirir | KittenChaos.cs, 171-178, `SpawnWild` 192, `PlanMischief` 232 |
| Yavru huyları | yok | Üç Renkli yavru: ilk sipariş **+5** altın. Gri yavru: kaynayan iksir **5** saniye erken. Turuncu yavru: beklenen zincirden 1. seviye bir malzeme | Core/Economy.cs, `HabitLuck`, `HabitBrewSeconds`; Game/KittenChaosHabits.cs |
| Kule katları | 300, 800, 1500, 2500, 4000 altın | **300, 800, 2000, 4000, 7000** altın | Core/GameData.cs, `Tower.FloorPrice` |
| Çırak ve Usta zamanı, sepet yükseltme fiyatı, altın | | aynı | |

Birlikte değişmesi gerekenler: iksirin "3 mühür" yazdığı iki yer (Game/ItemInfoPanel.cs 293, Game/RecipePanel.cs 143) aynı hesabı göstermeli. Müşteri kartı zaten `StampReward` kullanıyor (701); İlk Beş eki kartta ayrı görünmeli, yoksa kart ile ödeme tutmaz.

## 2. Görev bedelleri

Yer: Core/GameData.cs, 442-739, `cost`. Toplam 540 yerine **1851**.

**1. Tozlu Dükkân: 20 yerine 36**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Örümcek ağlarını temizle | `ag` | 442 | 1 | **1** |
| Pencereyi sil | `pencere` | 444 | 2 | **1** |
| Rafları onar | `raf` | 446 | 2 | **3** |
| Kazanı yak | `kazan` | 448 | 3 | **4** |
| Halıyı ser | `hali` | 450 | 2 | **5** |
| Fenerleri yak | `fener` | 452 | 3 | **6** |
| Tezgâhı onar | `tezgah` | 454 | 3 | **8** |
| Kara Pati'ye yatak al | `yatak` | 457 | 4 | **8** |

**2. Mahzenin Sırrı: 25 yerine 50**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Mahzen kapısını aç | `kapi` | 467 | 2 | **5** |
| Mumları yak | `mum` | 469 | 2 | **5** |
| Kavanoz rafını düzelt | `kavanoz` | 471 | 3 | **6** |
| Çalışma masasını topla | `masa` | 473 | 3 | **6** |
| Zincirli sandığı aç | `zincir` | 475 | 4 | **6** |
| Büyü dairesini temizle | `daire` | 477 | 3 | **7** |
| Tozlu portreyi sil | `portre` | 479 | 3 | **7** |
| Sihirli aynayı onar | `ayna` | 481 | 5 | **8** |

**3. Dolunay Bahçesi: 31 yerine 100**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Bahçe kapısını aç | `b_kapi` | 491 | 3 | **9** |
| Yabani otları biç | `b_ot` | 493 | 3 | **10** |
| Çeşmeyi çalıştır | `b_cesme` | 495 | 4 | **11** |
| Ay çiçeklerini dik | `b_cicek` | 497 | 3 | **12** |
| Korkuluğu giydir | `b_korkuluk` | 499 | 4 | **13** |
| Balkabağı tarlasını düzelt | `b_bal` | 501 | 4 | **14** |
| Ateşböceği fenerlerini as | `b_fener` | 503 | 5 | **15** |
| Ay kadranını kur | `b_kadran` | 505 | 5 | **16** |

**4. Hayalet Kasabası: 35 yerine 115**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Kırık köprüyü onar | `k_kopru` | 515 | 3 | **12** |
| Sokak lambalarını yak | `k_lamba` | 517 | 4 | **13** |
| Pazar tezgâhını kur | `k_tezgah` | 519 | 4 | **14** |
| Meydan çeşmesini temizle | `k_cesme` | 521 | 4 | **14** |
| Evlerin camlarını sil | `k_ev` | 523 | 5 | **15** |
| Şenlik bayraklarını as | `k_bayrak` | 525 | 4 | **15** |
| Saat kulesini onar | `k_saat` | 527 | 5 | **16** |
| Kule çanını çal | `k_can` | 529 | 6 | **16** |

**5. Kayıp Kule: 40 yerine 150**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Merdiveni sağlamlaştır | `t_merdiven` | 540 | 4 | **15** |
| Kitaplığı düzenle | `t_kitap` | 542 | 4 | **16** |
| Yıldız haritasını as | `t_harita` | 544 | 5 | **18** |
| Teleskobu onar | `t_teleskop` | 546 | 5 | **19** |
| Kristal küreyi parlat | `t_kure` | 548 | 5 | **19** |
| Kule kazanını yak | `t_kazan` | 550 | 5 | **20** |
| Ay penceresini aç | `t_pencere` | 552 | 6 | **21** |
| Geçit dairesini çiz | `t_gecit` | 554 | 6 | **22** |

**6. Aynalar Diyarı: 47 yerine 170**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Kristal köprüyü kur | `d_kopru` | 566 | 4 | **18** |
| Yıldız fenerlerini yak | `d_fener` | 568 | 5 | **19** |
| Kırık aynaları onar | `d_ayna` | 570 | 5 | **20** |
| Pati izli yolu takip et | `d_yol` | 572 | 6 | **21** |
| Gölge için yastık bırak | `d_yastik` | 574 | 6 | **22** |
| Gölge'yle yumak oyna | `d_yumak` | 576 | 6 | **23** |
| Kafesin kilidini aç | `d_kafes` | 578 | 7 | **23** |
| Herkesle eve dön | `d_eve` | 580 | 8 | **24** |

**7. Sisli Liman: 50 yerine 180**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Liman tabelasını düzelt | `l_tabela` | 591 | 5 | **19** |
| İskele fenerlerini yak | `l_fener` | 593 | 5 | **20** |
| Postanede kayıp mektupları bul | `l_postane` | 595 | 6 | **21** |
| Mektupları sıraya diz | `l_mektup` | 597 | 6 | **22** |
| Postane camının buğusunu sil | `l_cam` | 599 | 6 | **23** |
| Dolaşmış ağı çöz | `l_ag` | 601 | 7 | **24** |
| Tekneyi hazırla | `l_tekne` | 603 | 7 | **25** |
| Halatı çöz, denize açıl | `l_halat` | 606 | 8 | **26** |

**8. Gümüş Martı'nın İzinde: 54 yerine 190**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Tekneyi kıyıya bağla | `y_baglama` | 616 | 5 | **20** |
| Yırtık yelkeni yama | `y_yelken` | 618 | 6 | **21** |
| Pusulayı ayarla | `y_pusula` | 621 | 6 | **23** |
| Seyir defterini oku | `y_defter` | 623 | 7 | **24** |
| Geminin dürbününü sil | `y_durbun` | 625 | 7 | **24** |
| Düdükle tayfayı çağır | `y_duduk` | 627 | 7 | **25** |
| Posta sandığını aç | `y_sandik` | 629 | 8 | **26** |
| Taşları izleyip fenere geç | `y_taslar` | 631 | 8 | **27** |

**9. Yüz Yıllık Işık: 58 yerine 200**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Kapıdaki yosunu sil | `f_yosun` | 642 | 5 | **21** |
| Merdivenin basamaklarını tak | `f_basamak` | 644 | 6 | **23** |
| Odanın perdesini aç | `f_perde` | 646 | 7 | **24** |
| İki yarım fotoğrafı birleştir | `f_foto` | 648 | 7 | **25** |
| Mektubu Feri Hanım'a ver | `f_mektup` | 650 | 8 | **26** |
| Lambanın parçalarını bul | `f_lamba` | 653 | 8 | **26** |
| Büyük feneri yak | `f_yak` | 655 | 8 | **27** |
| Işığı limana çevir | `f_isik` | 658 | 9 | **28** |

**10. Gecikmiş Kitaplar: 56 yerine 210**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Okuma lambalarını yak | `u_lamba` | 669 | 6 | **22** |
| Gecikmiş kitapları geri ver | `u_kitap` | 671 | 6 | **24** |
| Kayıt dolabını aç | `u_dolap` | 673 | 7 | **25** |
| Yırtık sayfanın parçalarını bul | `u_parca` | 675 | 7 | **26** |
| Sayfayı altın iplikle dik | `u_dikis` | 677 | 7 | **27** |
| Satırdaki isi sil | `u_is` | 680 | 7 | **28** |
| Satırı Prens'e göster | `u_prens` | 682 | 8 | **29** |
| Kitap ayraçlarını birleştir | `u_harita` | 684 | 8 | **29** |

**11. Nilüfer Göleti: 60 yerine 220**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Sazların arasından yol aç | `g_saz` | 695 | 6 | **23** |
| Nilüferleri uyandır | `g_nilufer` | 697 | 7 | **25** |
| Okul taşındaki yosunu sil | `g_tas` | 699 | 7 | **26** |
| Kurbağa korosuna eşlik et | `g_koro` | 701 | 7 | **27** |
| İksiri hazırla | `g_malzeme` | 703 | 8 | **28** |
| İksiri karıştır | `g_kazan` | 706 | 8 | **29** |
| Prens'e üç damla serp | `g_damla` | 708 | 8 | **30** |
| Yaprak evin kapısını aç | `g_ev` | 710 | 9 | **32** |

**12. Yarım Kalan Balo: 64 yerine 230**

| Görev | Kimlik | Satır | Eski | Yeni |
|---|---|---|---|---|
| Avizeye mumları tak | `s_mum` | 722 | 7 | **24** |
| Avizeyi yak | `s_avize` | 725 | 7 | **26** |
| Duran saati kur | `s_saat` | 727 | 8 | **28** |
| Vestiyerde kalan eşyaları bul | `s_vestiyer` | 729 | 8 | **29** |
| Balo resminin tozunu sil | `s_foto` | 732 | 8 | **29** |
| Oy sandığının kurdelesini çöz | `s_oy` | 734 | 8 | **30** |
| Küçük tacı başına tak | `s_tac` | 737 | 9 | **31** |
| Balonun valsini çal | `s_vals` | 739 | 9 | **33** |

Aynı liste, kopyalamak için:

```csharp
static readonly int[] NewCost = {
    1, 1, 3, 4, 5, 6, 8, 8,   // 1
    5, 5, 6, 6, 6, 7, 7, 8,   // 2
    9, 10, 11, 12, 13, 14, 15, 16,   // 3
    12, 13, 14, 14, 15, 15, 16, 16,   // 4
    15, 16, 18, 19, 19, 20, 21, 22,   // 5
    18, 19, 20, 21, 22, 23, 23, 24,   // 6
    19, 20, 21, 22, 23, 24, 25, 26,   // 7
    20, 21, 23, 24, 24, 25, 26, 27,   // 8
    21, 23, 24, 25, 26, 26, 27, 28,   // 9
    22, 24, 25, 26, 27, 28, 29, 29,   // 10
    23, 25, 26, 27, 28, 29, 30, 32,   // 11
    24, 26, 28, 29, 29, 30, 31, 33,   // 12
};
```

## 3. Eski kayıtlar

Bedeller yaklaşık dört katına çıkıyor. Mühür olduğu gibi kalırsa eski oyuncu hiçbir şey kaybetmez gibi görünür, ama elindekiyle yapabildiği görev azalır. Bu yüzden **mühür bir kez çevrilir.**

**Kural:** eldeki mühür eski bedelle kaç görev yapıyorsa, yeni bedelle de aynı görevleri yapar.

```csharp
// SaveData'ya: public int econ;   (eski kayıtta 0). Save() her zaman econ = 1 yazar.
// Yüklemede, TasksDone okunduktan sonra ve wallet.Load'dan önce: if (s.econ == 0) s.stamps = Convert(s.stamps, TasksDone);
static int Convert(int seals, int idx)
{
    int left = seals, sum = 0, i = idx;
    while (i < OldCost.Length && left >= OldCost[i]) { left -= OldCost[i]; sum += NewCost[i]; i++; }
    sum += i < OldCost.Length ? (left * NewCost[i] + OldCost[i] - 1) / OldCost[i] : left;
    return Mathf.Max(seals, sum);
}
static readonly int[] OldCost = {
    1, 2, 2, 3, 2, 3, 3, 4,   // 1
    2, 2, 3, 3, 4, 3, 3, 5,   // 2
    3, 3, 4, 3, 4, 4, 5, 5,   // 3
    3, 4, 4, 4, 5, 4, 5, 6,   // 4
    4, 4, 5, 5, 5, 5, 6, 6,   // 5
    4, 5, 5, 6, 6, 6, 7, 8,   // 6
    5, 5, 6, 6, 6, 7, 7, 8,   // 7
    5, 6, 6, 7, 7, 7, 8, 8,   // 8
    5, 6, 7, 7, 8, 8, 8, 9,   // 9
    6, 6, 7, 7, 7, 7, 8, 8,   // 10
    6, 7, 7, 7, 8, 8, 8, 9,   // 11
    7, 7, 8, 8, 8, 8, 9, 9,   // 12
};
```

`version` alanı bunun için kullanılmamalı: alan eksikse ilk değeri 3 gelir, eski kayıt ayırt edilemez. `econ` eksikse 0 gelir.

**5. bölümün ortası (36 görev bitmiş), hesapla ve ölçümle:**

| Eldeki mühür | Bugün yaptığı görev | Çevrilmezse | Çevrilirse | Çevrilen mühür |
|---|---|---|---|---|
| 25 | 4 | 1 | **4** | 96 |
| 98 | 17 | 4 | **17** | 361 |

- 3600 sahte geçişin (3 mühür miktarı, çevirerek ve çevirmeden, 3 oyuncu, 200 tekrar) hepsi hikâyeyi bitirdi. Mühürsüz geçen oyuncu sonraki göreve ortanca 2 siparişte ulaşıyor.
- **Bedeli:** 98 mühürle gelen oyuncu 17 görevi üst üste, sipariş vermeden yapabilir. Bu, bugün de elinde olan bir hak. Daha dolu bir oyun istenirse karar Deniz'in; kural hiç kimseden bir şey almaz.
- Geçişten sonra kazanılacak görevler daha çok sipariş ister. Hikâyenin kalanı kısa oyuncuda yaklaşık 3 gün uzar. Bu dengenin amacı, kayıp değil.

**Diğerleri**
- Bitmiş görevler bitmiş kalır; ilerleme görev sırasıyla (`tasksDone`) saklanıyor.
- Enerji azalmaz, sınır yalnızca büyür. Seviye, altın, kediler, masa ve depo değişmez.
- Masadaki eski siparişler durur. Yeni mühür tablosu hiçbirinde eskisinden az vermez.
- 16 görevi geçmiş kayıtta İlk Beş hemen çalışır.
- Çırak'ı olmuş kayıtta yavrular bugünkü gibi davranır. Bunun için bir işaret gerekir: `hints` listesine `first_cirak`. Eski kayıtta `served > 0` ya da `tasksDone > 0` ise işaret konmuş sayılır.

## 4. Yerel sayaçlar

Hepsi cihazda kalır, hiçbir yere gönderilmez. Var olan `AddStat(anahtar, miktar)` yeter; yeni kayıt alanı gerekmez.

| Anahtar | Ne zaman artar | Hangi soru |
|---|---|---|
| `tap` | `UseGenerator` enerji harcayınca (BoardController.cs, 489) | Görev başına kaç dokunuş? |
| `merge` | var | Birleştirme öğreniliyor mu? |
| `sec_play` | oyun öndeyken saniyede 1 (10 saniyede bir 10 yazılabilir) | Bölüm kaç dakika? |
| `sec_zero` | aynı, masa açıkken ve enerji 0 iken | Enerji kimi durduruyor? |
| `session` | açılışta ve 5 dakikadan uzun aradan dönünce | Günde kaç oturum? |
| `ch1_sec` ... `ch12_sec` | bölüm bitince, o andaki `sec_play` | Hangi bölüm uzun? |
| `ch1_ord` ... `ch12_ord` | bölüm bitince, o andaki `Served` | Görev başına kaç sipariş? |
| `ch1_tap` ... `ch12_tap` | bölüm bitince, o andaki `tap` | 1. bölüm boş mu geçiyor? |
| `gap_max` | iki onarım arasındaki en uzun oyun süresi, saniye | Nerede sıkılınıyor? |
| `free_seal`, `free_en` | sipariş dışı mühür ve bedava enerji, miktarı kadar | Bedava ödüller toplanıyor mu? |
| `five_day`, `five_n` | kuralın kendi sayacı: gün ve o günkü sipariş | İlk Beş |
| `bowl_day`, `bowl_n` | kuralın kendi sayacı | Kaplar |
| `wish_start`, `wish_done` | Büyük Dilek gelince, bitince | Dilek bitiyor mu? |
| `first_tap_sec`, `first_merge_sec`, `first_order_sec`, `first_fix_sec` | yalnızca ilk sefer, `sec_play` | İlk dakikalar |

`five_day`, `bowl_day`, `gap_max` ve bölüm kayıtları toplanmaz, üstüne yazılır: küçük bir `SetStat` gerekir. Bölüm kayıtları yalnızca kayıt baştan bu sürümle oynandıysa anlamlıdır.

## 5. Kontrol listesi

- Yeni oyun: ilk onarım siparişsiz (başlangıç mührüyle), ikincisi 1 siparişle açılır.
- 1. ve 2. bölümde siparişler +6 vermez; 17. görev beklerken verir.
- `Convert(98, 36) == 361`, `Convert(25, 36) == 96`, `Convert(0, x) == 0`, `Convert(n, 96) == n`.
- Kayıt iki kez yüklenince mühür ikinci kez çevrilmez.
- Kartta yazan mühür ile ödenen mühür aynı.
- 1. seviyede sınır 100, 13. seviyede 196, 14. seviyede 200.
