# Yerel Yüz Laboratuvarı

Dosya veya kamera görüntüsünde yüzleri bulan ve yerel örneklerle etiket tahmini yapan Windows Forms uygulaması.

## Teknolojiler

C#, .NET 10, WinForms ve OpenCvSharp 4.13.0.20261107 (`OpenCvSharp4`, `OpenCvSharp4.Extensions`, `OpenCvSharp4.runtime.win`).

## Kurulum ve çalıştırma

Windows'a .NET 10 SDK kur. Depo klasöründe aşağıdaki komutu çalıştır veya `FaceRecognition.csproj` dosyasını .NET 10 destekli Visual Studio'da açıp F5'e bas.

```powershell
dotnet run --project FaceRecognition.csproj
```

## Temel özellikler ve kullanım

Görüntü Seç ile dosya aç veya Kamera Başlat'a tıkla. Görüntüde tek yüz varken etiket yazıp Örnek Ekle'ye tıkla. İkinci etikete ait örnek ekleyince tahmin görüntülenir. Her etiket için farklı görüntüler ekleyebilirsin.

`FaceModel` Haar sınıflandırıcısıyla yüzleri algılar ve normalize edilmiş yüz bölgelerini LBPH ile karşılaştırır. `MainForm` görüntüyü, dikdörtgenleri ve sonuçları gösterir.

Demoyu yeniden oluşturmak için [Örnek A](docs/ornek-a.jpg) ve [Örnek B](docs/ornek-b.jpg) görsellerini sırayla yükleyip farklı etiketlerle ekleyebilirsin. İki portre ImageGen ile üretildi.

## Ekran görüntüleri

![Görüntüde yüz algılama](docs/01.png)

![İki etiketle tanıma](docs/02.png)

## Sınırlamalar ve geliştirme notları

Örnekler bellekte tutulur. LBPH uzaklığı düştükçe örnekler daha benzer. Eşik dışındaki yüzler Bilinmiyor olarak gösterilir. Kamera için Windows erişim izni ve OpenCvSharp için Windows x64 ile Visual C++ çalışma zamanı gerekir.

Algılama modeli [OpenCV'nin resmi deposundan](https://github.com/opencv/opencv/blob/4.13.0/data/haarcascades/haarcascade_frontalface_default.xml) alınmıştır. Model dosyası kendi lisans bildirimini içerir.

## Öğrenci

Mehmet Ali Kara · 260541126
