# YMH219-FlappyBird

**Ogrenci:** Sevval Bulut | **No:** 240541125

C# ve Windows Forms kullanilarak gelistirilmis, nesne yonelimli (OOP) mimariye sahip **Flappy Bird** masaustu oyunu.

## Ozellikler
- **Fizik ve Zipla Mekanigi:** Yercekimi ivmesi, dikey hiz guncellemesi, tavan siniri korumasi ve `Space` / `Yukari Ok` ile zipla aksiyonu.
- **Dinamik Engel Sistemi:** Sagdan yaklasan ust/alt boru ciftleri, rastgele bosluk/yukseklik uretimi ve ekran disina cikan engellerin yeniden konumlandirilmasi.
- **Skor ve Carpisma Yonetimi:** Engel gecildikce artan skor sayaci, en yuksek skor takibi, boru/zemin carpismasi ve `GAME OVER` ekrani.
- **Sorunsuz Yeniden Baslatma:** Oyun bittiginde **Yeniden Baslat** butonu veya `R` tusu ile skorun, kusun ve borularin sifirlanmasi.

## Siniflar ve Mimari
- **Kus (`Kus.cs`):** Dikey konum, dikey hiz, yercekimi, zipla kuvveti, tavan siniri ve sifirlama mantigi.
- **Engel (`Engel.cs`):** Borularin yatay hareketi, rastgele bosluk/yukseklik uretimi, skor gecisi ve `Rectangle` carpisma sinirlari.
- **OyunYoneticisi (`OyunYoneticisi.cs`):** Aktif skor, en yuksek skor, oyun hizi, carpisma kontrolu ve oyun bitis durumu.
- **Form1 (`Form1.cs`, `Form1.Designer.cs`):** 20 ms `tmrOyun` dongusu, `KeyDown` olaylari ve form kontrollerinin senkronizasyonu.

## Kontroller
- **Zipla:** `Space` veya `Yukari Ok`
- **Yeniden Baslat:** Oyun bittiginde **Yeniden Baslat** butonu veya `R` tusu

## Kurulum ve Calistirma
1. Depoyu klonla: `git clone https://github.com/240541125-jpg/YMH219-FlappyBird.git`
2. Cozum dosyasini **Visual Studio** ile ac.
3. **Derle** (`Ctrl + Shift + B`) ve **`F5`** ile calistir.

## Ekran Görüntüleri
- **Oyun İçi:** ![Oyun İçi](<img width="783" height="592" alt="screenshotsoyun-ici png" src="https://github.com/user-attachments/assets/0c1b71e8-2945-4f4b-a828-712747756515" />
)
- **Oyun Bitti:** ![Oyun Bitti](<img width="783" height="592" alt="screenshotsoyun-bitti png" src="https://github.com/user-attachments/assets/aaa7762e-65d1-4acd-b472-e4b7aa3d6c3b" />
)
