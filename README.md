# YMH219 — ML.NET Görüntü Sınıflandırma

Windows Forms uygulaması, açık zemin üzerindeki daire, kare ve üçgen görsellerini sınıflandırır. Tahmin edilen sınıfı ve modelin o sınıfa verdiği güven skorunu gösterir.

## Kurulum ve çalıştırma

1. Windows, .NET 10 SDK ve Visual Studio 2026'da **.NET masaüstü geliştirme** iş yükü gerekir.
2. `YMH219-ImageClassifier.sln` dosyasını açın. NuGet, `Microsoft.ML` 3.0.1 paketini geri yükler.
3. **Ctrl+F5** ile çalıştırın. Alternatif olarak proje klasöründe `dotnet run --project YMH219-ImageClassifier.csproj` komutunu kullanın.
4. **Modeli Eğit** düğmesine basın. Ardından **Görüntü Seç** ile `Ornekler` klasöründen bir PNG seçin ve **Tahmin Et** düğmesine basın.
5. Uygulamayı kapatıp açın. Eğitilen model otomatik yüklenir ve tekrar kullanılabilir.

## Model ve veri seti

- Uygulama her sınıf için 100 PNG üretir. Boyut, konum, dönüş ve koyuluk değişir. Eğitim verisi `%LOCALAPPDATA%\YMH219-ImageClassifier\VeriSeti` altında oluşur.
- Sınıf başına 80 görsel eğitim ve 20 görsel test için ayrılır. Her görüntü, en boy oranı korunarak 32 × 32 boyutuna getirilir ve 1.024 gri ton değerinden oluşan bir vektöre dönüştürülür.
- ML.NET SDCA Maximum Entropy çok sınıflı modeli eğitilir. Test için ayrılan 60 örneğin 59'u doğru sınıflandırıldı (%98,3). Bu sonuç, üretilen şekil görselleri için geçerlidir.
- Model `%LOCALAPPDATA%\YMH219-ImageClassifier\Model.zip` dosyasına kaydedilir. Güven skoru tek tahmine, test doğruluğu 60 örneğin tamamına aittir.

## Dosyalar

- `Program.cs` — Windows Forms arayüzü, görüntü seçme, önizleme ve modelin kullanımı
- `Classifier.cs` — Sentetik veri üretimi, öznitelik çıkarımı, eğitim ve tahmin
- `Ornekler/` — Hızlı deneme için üç PNG
- `docs/` — Uygulama ekran görüntüleri

## Sınırlamalar

Model açık zeminde tek ve koyu bir geometrik şekil için tasarlandı. Gerçek fotoğraflarda, birden fazla şekil içeren görüntülerde ve bu üç sınıfın dışındaki girdilerde sonuç güvenilir olmayabilir. Desteklenen uzantılar PNG, JPG, JPEG ve BMP'dir.

## Ekran görüntüleri

<img src="docs/daire.png" alt="Daire tahmini" width="360">
<img src="docs/kare.png" alt="Kare tahmini" width="360">
<img src="docs/ucgen.png" alt="Üçgen tahmini" width="360">
