<div align="center">

# Distancer+

**Wardogs için tek dosya (~38 KB), kurulum gerektirmeyen Windows havan mesafe hesaplayıcı ve 20 CPS AutoClicker.**

[🇬🇧 English](README.md) · [📥 Son Sürümü İndir](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

![Distancer+ Önizleme](assets/preview.png)

</div>

---

## Özellikler

- **Oyun İçi Koordinat Yakalama (`F7` / `F8`):** Wardogs'ta **Koordinatları işaretle** (*Mark the coordinates*) ile sohbete yazılan `x..., y...` koordinatını sohbetten keserek alır, iki nokta arasındaki mesafeyi metre cinsinden hesaplar, sonucu (`...m`) sohbete geri yapıştırır ve işlem sonunda panodaki eski içeriğinizi geri yükler.
- **20 CPS AutoClicker (`F6`):** `SendInput` ile donanım seviyesinde sol tık basar; penceredeki buton ve global kısayol ile açılıp kapatılabilir.
- **Taşınabilir ve Çok Küçük (~38 KB):** `.NET Framework 4.8` üzerinde çalışır (Windows 10/11'de hazır gelir); kurulum veya ekstra paket gerektirmez.
- **Otomatik Güncelleme:** Açılışta [GitHub Releases](https://github.com/Makroselo/Distancer_/releases) üzerinden yeni sürümü kontrol eder ve onayladığınızda uygulamayı yerinde günceller.
- **Durum Hatırlama:** Aktif/pasif buton durumlarını yeniden başlatmalar arasında saklar.

---

## Hızlı Başlangıç

1. **[Releases](https://github.com/Makroselo/Distancer_/releases/latest)** sayfasından en son sürümü indirin.
2. Masaüstüne veya istediğiniz bir klasöre koyup doğrudan çalıştırın.
   > *İlk açılışta Windows SmartScreen uyarısı çıkarsa **Ek bilgi → Yine de çalıştır** seçeneğine tıklayın.*

---

## Nasıl Kullanılır?

1. **Wardogs** oynarken haritayı açın, herhangi bir noktaya sağ tıklayıp **Koordinatları işaretle** (*Mark the coordinates*) seçeneğine basın.
   - Oyun sohbeti açılır ve ilgili koordinatı (ör. `x98.43, y110.38`) otomatik olarak sohbete yazar.
2. Sohbet açıkken:
   - Kendi **Havan (Mortar)** konumunuz için **`F7`**,
   - **Hedef (Target)** konumu için **`F8`** tuşuna basın.
3. İki koordinat da geçerli formatta alındığında **Distancer+** aradaki mesafeyi metre cinsinden hesaplar ve **sonucu otomatik olarak oyun sohbetine geri yapıştırır**.
4. Uygulama içinden aktif edildiğinde **`F6`** tuşu ile **20 CPS AutoClicker**'ı başlatıp durdurabilirsiniz.

> Penceredeki butonları kullanarak `F6` ve `F7`/`F8` kısayollarını istediğiniz zaman aktif veya pasif yapabilirsiniz.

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
