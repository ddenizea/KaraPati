# Geliştirme planı (23 Aralık 2026 akşamı)

Hedef: iyi bir deneme sürümünden, tanımadığımız birine rahatça verebileceğimiz bir oyuna geçmek.
Kural: yeni içerik yok, girenleri oturtuyoruz. Zevk ve çıkarma kararları Deniz'in.

## Şimdi (Deniz'in onayladığı işler)
| Sıra | İş | Kim | Bitti sayılması için |
|---|---|---|---|
| 1 | Tezgâhta Kara Pati, "Az hareket" ayarı | Unity, sonra UI | Testler geçer, UI büyüterek inceler, müşteriyi örtmez |
| 2 | Birleştirme ve teslim hissi, kısa titreşim | Oyun hissi | Önce/sonra kareleri, "Az hareket" açıkken sakin |
| 3 | Web sürümü: iPhone sayfası ve tek HTML | Claude | Açılır, boyut 60 MB altında |
| 4 | Oda resimlerinin belleği | Claude, Unity | Büyük resimler sıkıştırılmış, görüntü aynı |

## Hazırlık (oyuna girmez, Deniz seçer)
| İş | Kim | Çıktı |
|---|---|---|
| Altın birikiyor mu? | Veri analisti | Sayılar ve en çok iki öneri |
| Hikâye bitince ne var, yavruların huyları, "Sır" kartı | Oyun tasarımcısı | Kısa tasarım, seçenekli |
| Gece Sepeti, Büyük Dilek, mırlama, sipariş sesleri | Ses | Dinleme sayfası |

## Deniz oynadıktan sonra
Denge ayarı (cihazdaki sayaçlarla), ardından kule. Telefonda akıcılık, ısınma ve açılış süresi ölçümü.

## Nasıl daha iyi çalışırız (bu haftanın dersleri)
- Hiçbir çizim UI incelemesinden geçmeden Deniz'e gitmez.
- Ortak koda dokunan küçük düzeltmeden sonra da görev turu yeniden koşar.
- Resim ayarı değişince derleme boyutu ölçülür. (Mipmap web sürümünü 33 MB'tan 88 MB'a çıkardı, geç fark ettik.)
- Yeni dosyanın `.meta` dosyası da aynı committe gider.
- Robot sayıları eğlenceyi ölçmez: büyük değişiklikten sonra Deniz oynar, sonra yenisi girer.
