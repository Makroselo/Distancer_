<div align="center">

# Distancer+

**Wardogs için tek dosya, kurulum gerektirmeyen küçük Windows havan mesafe hesaplayıcı ve ayarlanabilir AutoClicker.**

[🇬🇧 English](README.md) · [📥 Son Sürümü İndir](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

<p align="center">
  <img src="assets/lobby.png" alt="Distancer+ Lobi" width="320" />
  &nbsp;&nbsp;&nbsp;
  <img src="assets/settings.png" alt="Distancer+ Ayarlar" width="320" />
</p>

</div>

---

## Özellikler

- **Oyun İçi Koordinat Yakalama (`F7` / `F8`):** Wardogs'ta **Koordinatları işaretle** (*Mark the coordinates*) ile sohbete yazılan `x..., y...` koordinatını sohbetten keserek alır, iki nokta arasındaki mesafeyi metre cinsinden hesaplar, sonucu (`...m`) sohbete geri yapıştırır ve işlem sonunda panodaki eski içeriğinizi geri yükler.
- **Ayarlanabilir AutoClicker (`F6`):** `SendInput` ile donanım seviyesinde sol tık basar; **Ayarlar** sekmesindeki slider ile tıklama hızı ayarlanabilir (`5–50 CPS`, varsayılan `20 CPS`). Global kısayol ve penceredeki buton ile açılıp kapatılabilir.
- **Tek Pencereli Sekmeli Arayüz:** Ek popup pencereler olmadan tek bir kompakt pencerede **Lobi**, **Ayarlar** ve **Yardım** sekmeleri.
- **Çoklu Dil ve Tema Desteği:** İlk açılışta sistem dilini otomatik algılayan **English**, **Türkçe** ve **Deutsch** desteği; **Koyu** ve **Açık** tema seçenekleri.
- **Wardogs ile Otomatik Başlatma (Steam):** Başlatma komutunu kopyalayıp Steam Özellikler penceresini açar; Distancer+ oyunla birlikte açılır ve Wardogs kapanınca otomatik kapanır.
- **Önerilen Kurulum ve Başlat Menüsü Kısayolu:** İsteğe bağlı kurulum sihirbazı uygulamayı `%LocalAppData%\Programs\Distancer+\` klasörüne taşır, önerilen ayarları açar ve Windows Başlat menüsüne kısayol ekler.
- **Sistem Tepsisi Desteği:** Küçültüldüğünde her zaman sistem tepsisine iner; isteğe bağlı **Başlangıçta gizle** ayarı bulunur.
- **Otomatik Güncelleme:** Açılışta [GitHub Releases](https://github.com/Makroselo/Distancer_/releases) üzerinden yeni sürümü kontrol eder; **Otomatik güncelle** açıkken sessizce, kapalıyken onay sorarak günceller.
- **Taşınabilir ve Çok Küçük:** `.NET Framework 4.8` üzerinde çalışır (Windows 10/11'de hazır gelir); kurulum veya ekstra paket gerektirmez.

---

## Hızlı Başlangıç

1. **[Releases](https://github.com/Makroselo/Distancer_/releases/latest)** sayfasından en son sürümü indirin.
2. `Distancer+.exe` dosyasını istediğiniz bir klasörden çalıştırın.
   > *İlk açılışta Windows SmartScreen uyarısı çıkarsa **Ek bilgi → Yine de çalıştır** seçeneğine tıklayın.*
3. *(İsteğe bağlı)* İlk açılıştaki **Önerilen Kurulum** penceresiyle uygulamayı `%LocalAppData%\Programs\Distancer+\` klasörüne taşıyıp Steam'e bağlayabilirsiniz.

---

## Nasıl Kullanılır?

1. **Wardogs** oynarken haritayı açın, herhangi bir noktaya sağ tıklayıp **Koordinatları işaretle** (*Mark the coordinates*) seçeneğine basın.
   - Oyun sohbeti açılır ve ilgili koordinatı (ör. `x98.43, y110.38`) otomatik olarak sohbete yazar.
2. Sohbet açıkken:
   - Kendi **Havan (Mortar)** konumunuz için **`F7`**,
   - **Hedef (Target)** konumu için **`F8`** tuşuna basın.
3. İki koordinat da geçerli formatta alındığında **Distancer+** aradaki mesafeyi metre cinsinden hesaplar ve **sonucu otomatik olarak oyun sohbetine geri yapıştırır**.
4. **Lobi** sekmesinden **F6**'yı açın (Beklemede); oyun içinde **`F6`** tuşu ile **AutoClicker**'ı başlatıp durdurabilirsiniz. Tıklama hızını **Ayarlar** sekmesinden değiştirebilirsiniz.

---

## Gereksinimler

- **İşletim Sistemi:** Windows 10 / Windows 11
- **Çalışma Zamanı:** .NET Framework 4.8 *(Windows ile birlikte gelir)*

---

## Kaynak Koddan Derleme

1. `Distancer_.slnx` dosyasını Visual Studio ile açın veya MSBuild ile derleyin:
   ```powershell
   msbuild Distancer_\Distancer_.csproj /t:Restore,Build /p:Configuration=Release
   ```
2. Çıktı dosyası `Distancer_\bin\Release\net48\Distancer+.exe` konumunda oluşturulur.

---

## Lisans ve Teşekkür

- Bu proje **GNU General Public License v3.0 (GPLv3)** ile lisanslanmıştır — detaylar için [LICENSE](LICENSE) dosyasına bakın.
- Arayüz buton tasarımı (`RButton`), [G-Helper](https://github.com/seerge/g-helper) (GPLv3) projesinden uyarlanmıştır.
