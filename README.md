# YMH219-ImageClassifier

ML.NET (`Microsoft.ML.Vision`) tabanlı, transfer öğrenme (Transfer Learning) kullanan Windows Forms (WinForms) görüntü sınıflandırma uygulaması. Kullanıcı, kategori klasörlerinden oluşan bir veri seti ile kendi modelini eğitebilir, tekli veya toplu görüntü tahmini yapabilir ve sonuçları CSV/TXT formatında dışa aktarabilir.

## Ekran Görüntüleri

Sonuç
![](images/result.png)


Ana ekran
![](images/mainn.png)


Klasör seç
![](images/select.png)


csv olarak kaydet
![](images/savee.png)

---

## Kullanılan Teknolojiler ve NuGet Paketleri

- **Platform:** .NET 10.0 (`net10.0-windows`), Windows Forms (WinForms), `x64`
- **IDE:** Visual Studio Community 2022 / 2026
- **NuGet Paketleri:**
  - `Microsoft.ML` (v6.0.0)
  - `Microsoft.ML.Vision` (v6.0.0)
  - `Microsoft.ML.ImageAnalytics` (v6.0.0)
  - `SciSharp.TensorFlow.Redist` (v2.16.0)

---

## Veri Seti ve Eğitim Ortamı

Eğitim veri seti `Dataset/<KategoriAdı>/*` yapısında hazırlanır. Uygulama 2, 3 veya daha fazla kategoriyi otomatik olarak algılar.

| Özellik | Değer |
| :--- | :--- |
| **İşlemci / GPU** | `[Örn: Intel Core i7 / CPU veya NVIDIA RTX ...]` |
| **Mimari** | `MobilenetV2` (Transfer Learning) |
| **Kategori Sayısı** | `[Örn: 3 (Kedi, Köpek, Kuş)]` |
| **Toplam Görüntü Sayısı** | `[Örn: 150 (Kategori başına 50)]` |
| **Desteklenen Formatlar** | `.jpg`, `.jpeg`, `.png`, `.bmp` |

---

## Kurulum ve Çalıştırma Adımları

1. Depoyu klonlayın veya ZIP olarak indirip çıkarın.
2. `YMH219-ImageClassifier.slnx` dosyasını **Visual Studio Community** ile açın.
3. **Önemli (`x64`):** ML.NET TensorFlow yerel (native) ikili dosyaları yalnızca 64-bit ortamda çalıştığı için proje `<PlatformTarget>x64</PlatformTarget>` ve `<Prefer32Bit>false</Prefer32Bit>` olarak yapılandırılmıştır. Visual Studio araç çubuğunda çözüm platformunun **x64** (veya Any CPU ile 32-bit tercihi kapalı) olduğundan emin olun.
4. `F5` veya **Başlat** ile uygulamayı çalıştırın.
5. İlk çalıştırmada **Model Eğit (Klasör Seç)** butonuna tıklayarak `Dataset/` klasörünü seçin; eğitilen model otomatik olarak `Models/imageModel.zip` konumuna kaydedilir.

---

## Uygulamanın Temel ve İsteğe Bağlı Özellikleri

- **Kod Tabanlı Model Eğitimi:** `ModelTrainerService` ile `ImageClassification` (MobilenetV2/ResnetV250) kullanarak yerel klasörden model eğitimi ve `IProgress<string>` ile canlı durum takibi.
- **Tekli Görüntü Tahmini:** `Görüntü Seç` ile seçilen görüntünün `PictureBox` (`Zoom`) üzerinde önizlenmesi, tahmin edilen kategori, güven skoru (%) ve tüm sınıflara ait skorların azalan sırada listelenmesi.
- **Toplu Tahmin (Klasör):** `Toplu Tahmin (Klasör)` ile bir klasördeki tüm desteklenen görüntülerin asenkron (`Task.Run`) olarak sınıflandırılması.
- **Sonuçları Kaydet:** Tekli veya toplu tahmin sonuçlarının `SaveFileDialog` aracılığıyla `.csv` veya `.txt` olarak dışa aktarılması.
- **Otomatik Model Yükleme ve Hata Yönetimi:** Açılışta `Models/imageModel.zip` varsa otomatik yükleme; eksik model, bozuk/desteklenmeyen dosya durumlarında açıklayıcı Türkçe `MessageBox` uyarıları.

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- TensorFlow yerel bağımlılıkları nedeniyle uygulama yalnızca **64-bit (x64)** Windows ortamında çalışır.
- Eğitim süresi veri setindeki görüntü sayısına ve donanıma (CPU/GPU) göre değişiklik gösterir.
- Görüntü önizlemede dosya kilitlemesini önlemek için görüntüler `MemoryStream` üzerinden klonlanarak yüklenir ve önceki `Image` nesneleri bellekten temizlenir.

---

## Öğrenci Bilgileri

- **Ad Soyad:** `[Enes Zukra]`
- **Öğrenci No:** `[250541616]`
- **Ders:** YMH219 Nesne Tabanlı Programlama
