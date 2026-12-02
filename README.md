# YMH219 - ML.NET G�r�nt� S�n�fland�rma

Windows Forms uygulamas�, a��k zemin �zerindeki daire, kare ve ��gen g�rsellerini s�n�fland�r�r. Tahmin edilen s�n�f� ve modelin o s�n�fa verdi�i g�ven skorunu g�sterir.

## Kurulum ve �al��t�rma

1. Windows, .NET 10 SDK ve Visual Studio 2026'da **.NET masa�st� geli�tirme** i� y�k� gerekir.
2. `YMH219-ImageClassifier.sln` dosyas�n� a��n. NuGet, `Microsoft.ML` 3.0.1 paketini geri y�kler.
3. **Ctrl+F5** ile �al��t�r�n. Alternatif olarak proje klas�r�nde `dotnet run --project YMH219-ImageClassifier.csproj` komutunu kullan�n.
4. **Modeli E�it** d��mesine bas�n. Ard�ndan **G�r�nt� Se�** ile `Ornekler` klas�r�nden bir PNG se�in ve **Tahmin Et** d��mesine bas�n.
5. Uygulamay� kapat�p a��n. E�itilen model otomatik y�klenir ve tekrar kullan�labilir.

## Model ve veri seti

- Uygulama, her s�n�f i�in 100 PNG �retir. Boyut, konum, d�n�� ve koyuluk de�i�ir. E�itim verisi `%LOCALAPPDATA%\YMH219-ImageClassifier\VeriSeti` alt�nda olu�ur.
- S�n�f ba��na 80 g�rsel e�itim ve 20 g�rsel test i�in ayr�l�r. Her g�r�nt� en boy oran� korunarak 32 � 32 boyutuna getirilir, gri tonlu 1.024 say�dan olu�an bir vekt�re d�n��t�r�l�r.
- ML.NET SDCA Maximum Entropy �ok s�n�fl� modeli e�itilir. Ba��ms�z test b�l�m�nde 60 �rne�in 59'u do�ru s�n�fland�r�ld� (%98,3). Bu sonu� �retilen �ekil g�rselleri i�in ge�erlidir.
- Model `%LOCALAPPDATA%\YMH219-ImageClassifier\Model.zip` dosyas�na kaydedilir. G�ven skoru tek tahmine, test do�rulu�u 60 �rne�in tamam�na aittir.

## Dosyalar

- `Program.cs` Windows Forms aray�z�, g�r�nt� se�me, �nizleme ve modelin kullan�m�
- `Classifier.cs` sentetik veri �retimi, �znitelik ��kar�m�, e�itim ve tahmin
- `Ornekler/` h�zl� deneme i�in �� PNG
- `docs/` do�rulanm�� uygulama ekran g�r�nt�leri

## S�n�rlamalar

Model a��k zeminde tek ve koyu bir geometrik �ekil i�in tasarland�. Ger�ek foto�raflarda, birden fazla �ekil i�eren g�r�nt�lerde ve bu �� s�n�f�n d���ndaki girdilerde sonu� g�venilir olmayabilir. Desteklenen uzant�lar PNG, JPG, JPEG ve BMP'dir.

## Ekran g�r�nt�leri

![Kare tahmini](docs/kare.png)

![��gen tahmini](docs/ucgen.png)

