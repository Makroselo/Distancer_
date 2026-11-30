<div align="center">

# Distancer+

**Tek dosya (~38 KB), kurulum gerektirmeyen Windows mesafe hesaplayıcı ve 200 CPS AutoClicker.**

[🇬🇧 English](README.md) · [📥 Son Sürümü İndir](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

![Distancer+ Önizleme](assets/preview.png)

</div>

---

## Özellikler

- **Koordinat Mesafe Hesaplayıcı (`F7` / `F8`):** `x..., y...` biçimindeki koordinatları (ör. `x98.43, y110.38`) yakalar, iki nokta arasındaki mesafeyi hesaplar ve sonucu otomatik olarak panoya kopyalar.
- **200 CPS AutoClicker (`F6`):** `SendInput` ile donanım seviyesinde sol tık basar; penceredeki buton ve global kısayol ile açılıp kapatılabilir.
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

| Kısayol | Ne İşe Yarar? |
| :---: | --- |
| **`F7`** | **Havan (Mortar) koordinatını** seçili hale getirip `F7`'ye basın (ör. `x98.43, y110.38`). |
| **`F8`** | **Hedef (Target) koordinatını** seçili hale getirip `F8`'e basın; mesafe hesaplanır ve panoya kopyalanır. |
| **`F6`** | Uygulama içinden aktif edildiğinde **200 CPS AutoClicker**'ı başlatır / durdurur. |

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
