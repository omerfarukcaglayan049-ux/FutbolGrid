# FutbolGrid – Ülke + Kulüp = Futbolcu

**Görsel Programlama 2026-2027 Güz Dönemi Proje Ödevi**

FutbolGrid, futbol bilgisini test eden bir bilgi yarışması oyunudur. Ekranda bir **ülke bayrağı** ve bir **kulüp logosu** gösterilir; oyuncudan, o ülkenin vatandaşı olup o kulüpte forma giymiş bir futbolcunun adını yazması istenir. (Örnek: *Arjantin + Barcelona → Lionel Messi*). Her doğru cevap puan kazandırır, toplanan puanlarla seviye atlanır.

## Oyun Modları
- **Klasik:** Tek tek sorular, 4 seviye, can ve süre sistemi, dairesel saniye sayacı.
- **Grid Modu:** 3 ülke × 3 kulüp tablosu, 9 tahmin hakkı, aynı oyuncu iki kez kullanılamaz, nadir kutulara bonus. **Günün Gridi** her gün herkes için aynıdır.

## Hesap
- Kayıt, giriş, **Beni hatırla** (kullanıcı adı `ayarlar.txt` dosyasında saklanır), **Parolamı unuttum** (kullanıcı adı + kayıtlı e-posta ile yeni şifre).
- **Profilim:** unvan, hesap seviyesi, renkli istatistik kutucukları, son 15 oyun, doğru bilinen oyuncuların ülkeleri (bayraklarıyla).

## Oyun Kuralları
- **799 soru, 12300+ kabul edilen cevap, 79 bayrak, 31 kulüp**, 4 seviye: **Kolay → Orta → Zor → Efsane**.
- Her soru için **30 saniye**, oyun başında **3 can** vardır.
- Doğru cevap: **10 × seviye** puan + hız bonusu + **seri bonusu** (art arda doğrular).
- Yanlış cevap ya da süre bitimi bir can götürür. Pas geçmek 5 puana mal olur.
- Bir seviyede 3 doğru yapınca sonraki seviyeye geçilir.
- Her **100 toplam puan**, kullanıcının **hesap seviyesini** 1 artırır.
- Ad, soyad veya tam ad kabul edilir; Türkçe karakter/aksan farkı ve küçük yazım hataları önemsenmez.
- Yazarken altta **futbolcu önerileri** çıkar (ör. "mes" → Lionel Messi, Mesut Özil); ok tuşları + Enter ile seçilir.

## Tasarım ve Ses
- Ses efektleri (`Sesler/`): doğru/yanlış cevap, son 5 saniye tık sesi, seviye atlama, oyun sonu düdüğü, 3-2-1 geri sayım. Menüden **Ayarlar > Ses Efektleri** ile açılıp kapanır; tercih `ayarlar.txt` dosyasına kaydedilir.
- Yumuşak geçişler (`Animasyon.cs`): formlar solarak açılıp kapanır, kartlar kayarak gelir, bayrak/arma her soruda kayarak belirir, puan sayarak artar, süre çubuğu akıcı azalır ve renk değiştirir, seviye atlayınca ekranda bant açılır.
- Yuvarlak köşeli butonlar (`YuvarlakButon`), metin kutuları ve ilerleme çubukları (`CizgiBar`).
- Tüm ekranlarda futbol sahası arka planı ve yarı saydam kartlar (`Tema.cs`, `KartPanel`).
- Oyun logosu: futbol topu içinde bir halı saha (`Images/logo.png`, `Images/app.ico`).
- 40 ülkenin gerçek bayrağı (`Images/Bayraklar`, flag-icons MIT lisanslı SVG'lerden) ve 31 kulübün resmi renklerinde genel arma (`Images/Logolar`).
  Gerçek kulüp logolarını aynı dosya adıyla bu klasöre koyarak değiştirebilirsiniz.

## Ödev Gereksinimleri ve Karşılıkları
| Gereksinim | Projede Karşılığı |
|---|---|
| Kayıt ve giriş | `KayitForm`, `GirisForm` (şifreler SHA-256 ile saklanır) |
| Seviye ve puan sistemi | Oyun içinde 3 zorluk seviyesi + hesap seviyesi (her 100 puan) |
| Veritabanı | **SQLite** (`futbolgrid.db`: `Kullanicilar`, `Oyunlar` tabloları) |
| En az 4 form + veri aktarımı | 9 form (Giriş, Kayıt, Parolamı Unuttum, Ana Menü, Oyun, Grid, Sonuç, Profil, İstatistik); önceki sürüm notu: Giriş, Kayıt, Ana Menü, Oyun, Sonuç, İstatistik. Kullanıcı nesnesi ve oyun sonucu formlar arasında yapıcı metot ve özelliklerle taşınır |
| Menü kullanımı | Ana Menü'de `MenuStrip` (Oyun, İstatistik, Dosya, Yardım) |
| Dosyalama | Sorular `Data/sorular.txt`, öneri listesi `Data/oyuncular.txt` dosyasından okunur; skorlar .txt/.csv olarak dışa aktarılır; her oyun `oyun_log.txt`, hatalar `hata_log.txt` dosyasına yazılır |
| Grafik (Chart) | İstatistik formunda son oyunların puan (sütun) ve doğru sayısı (çizgi) grafiği |

## Kurulum
1. `FutbolGrid.sln` dosyasını **Visual Studio 2019/2022** ile açın (.NET Framework 4.8).
2. NuGet paketi (`System.Data.SQLite.Core`) ilk derlemede otomatik iner.
3. **F5** ile çalıştırın. Veritabanı ilk açılışta otomatik oluşturulur.

## Bayrak ve Logo Resimleri
Resim dosyalarını şu klasörlere ekleyin (dosya adı, soru dosyasındaki adla aynı olmalı):
- `FutbolGrid/Images/Bayraklar/Arjantin.png`, `Türkiye.png` ...
- `FutbolGrid/Images/Logolar/Barcelona.png`, `Galatasaray.png` ...

Resim bulunamazsa oyun, isim yazılı renkli bir kart gösterir; oyun yine de çalışır.

## Yeni Soru Ekleme
`Data/sorular.txt` dosyasına satır ekleyin:
```
Seviye|Ülke|Takım|Oyuncu1;Oyuncu2;Oyuncu3/Kısa Adı
```

## Proje Yapısı
```
FutbolGrid/
├── Forms/        GirisForm, KayitForm, AnaMenuForm, OyunForm, SonucForm, IstatistikForm
├── Siniflar/     Veritabani.cs (SQLite), SoruDeposu.cs (dosya + cevap kontrolü + öneriler), Tema.cs, Animasyon.cs, Ses.cs, Modeller.cs
├── Data/         sorular.txt, oyuncular.txt
├── Images/       saha.png, logo.png, app.ico, Bayraklar/, Logolar/
└── Sesler/       dogru, yanlis, seviye, tik, duduk, bip, basla (.wav)
```

- Klasik oyun her seferinde 3 kolay, 5 orta ve 5 zor soruyla başlar; sonra her seviyeden rastgele sorularla devam eder. Ulaşılan en iyi aşama kaydedilir.
- **Haftalık Süper Lig:** Her kullanıcı her hafta 2026-27 Süper Lig takımlarından birini seçer (seçilen takımı o hafta başkası alamaz). Oyunlarda kazanılan puanlar takıma yazılır; pazar gecesi en çok puanı toplayan şampiyon olur ve +2 seviye ödülü alır (hesap seviyesi için +200 puan, klasik oyun seviyesi +2). Pazartesi puanlar sıfırlanır, herkes yeniden takım seçer. Veriler `LigSecimleri` ve `LigSampiyonlari` tablolarında tutulur.
- **Geri sayım sayacı:** Soru süresi skor tabelası tarzı dijital sayaçla (00:30 → 00:00) gösterilir; son 5 saniyede salise ile kırmızı yanıp söner.
- **Takım logosu yükleme:** Ayarlar > Takım Logosu Yükle ile herhangi bir takıma kendi logo dosyanı atayabilirsin.
- Kadrolar: 31 kulübün 2006-07 ile 2026-27 arasındaki 20 sezonluk kadroları (ve 1992-2006 arası transfer kayıtları) (Transfermarkt kaynaklı açık veri setleri ve Wikipedia sezon sayfaları) eklendi.
- Okunuşa göre eşleşme: isimler duyulduğu gibi yazılsa da kabul edilir (kurtua = Courtois, levandovski = Lewandowski, haland = Haaland, snaydır = Sneijder).
