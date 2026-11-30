# FaceLab

FaceLab, Fırat Üniversitesi Yazılım Mühendisliği 2. sınıf **YMH219 Nesne Tabanlı Programlama** dersi için geliştirilen bir Windows Forms uygulamasıdır. Fotoğrafta veya varsayılan kamerada gördüğü yüzleri işaretler. Yerel fotoğraflarla LBPH modeli eğitildikten sonra her bulunan yüzü eğitimdeki kişi etiketleriyle karşılaştırabilir.

| Öğrenci bilgisi | Değer |
| --- | --- |
| Adı soyadı | Uğur Metin Karabulut |
| Öğrenci numarası | 250541103 |

## Tespit ve tanıma

**Yüz tespiti**, “Görüntüde nerede yüz var?” sorusuna cevap verir. OpenCV görüntüyü gri tona dönüştürür, histogramı eşitler ve resmî Haar Cascade modeliyle farklı büyüklüklerde yüz arar. Bulduğu konumlara numaralı kutular çizer ve yüz sayısını gösterir. Bu işlev için eğitim gerekmez.

**Yüz tanıma**, “Bulunan yüz en çok hangi eğitim etiketine benziyor?” sorusuna cevap verir. Uygulama yüz bölgesini kırpar, gri tona çevirir, 128 × 128 piksele boyutlandırır ve histogramı eşitler. Eğitimde ve tahminde aynı adımlar kullanılır. LBPH, komşu piksellerin merkez piksele göre aldığı değerlerden yerel desenler çıkarır. Yüzü hücrelere bölüp her hücredeki desenleri histogramla özetler. Yeni yüzün histogramlarını eğitim örnekleriyle karşılaştırarak en yakın etiketin kimliğini ve uzaklığını döndürür. [OpenCV LBPH belgeleri](https://docs.opencv.org/4.13.0/df/d25/classcv_1_1face_1_1LBPHFaceRecognizer.html)

**LBPH uzaklığı bir başarı yüzdesi değildir.** Düşük değer genellikle daha yakın eşleşmeyi gösterir. Uzaklık arayüzdeki eşiği aşarsa etiket **Bilinmiyor** olur, sayısal uzaklık gösterilmeye devam eder. Başlangıç eşiği **70,0** örnek bir ayardır. Kendi verinizde, eğitime katılmamış tanıdık ve tanımadık yüzlerle değerlendirin. Eşik değişikliğini açık fotoğrafa uygulamak için **Fotoğrafta Tanı** düğmesine tekrar basın. Canlı kamera sonraki karelerden itibaren yeni değeri kullanır.

## Teknolojiler ve paketler

C#, .NET 10 ve Windows Forms kullanılır. Hedef `net10.0-windows`, çalışma kimliği `win-x64` ve mimari x64’tür. Arayüz C# koduyla oluşturulur.

| NuGet paketi | Sürüm | Kullanım |
| --- | --- | --- |
| `OpenCvSharp4.Windows` | `4.13.0.20261107` | Doğrudan başvuru. Tam Windows paketi, yüz tanıma ve kamera dâhil. |
| `OpenCvSharp4.Extensions` | `4.13.0.20261107` | Doğrudan başvuru. `BitmapConverter` ile `Mat` görüntüsü `Bitmap` olur. |
| `OpenCvSharp4` | `4.13.0.20261107` | Geçişli. Yönetilen C# OpenCV API’si. |
| `OpenCvSharp4.runtime.win` | `4.13.0.20261107` | Geçişli. Windows x64 yerel OpenCV DLL’leri. |
| `OpenCvSharp4.WpfExtensions` | `4.13.0.20261107` | Tam Windows paketinin geçişli bağımlılığı. Uygulama Windows Forms kullanır. |
| `System.Drawing.Common`, `Microsoft.Win32.SystemEvents` | `10.0.9` | Bu geri yüklemede çözümlenen geçişli bağımlılıklar. |

Haar Cascade dosyası kaynak sürümü ve içindeki Intel lisans bildirimiyle birlikte `Assets` klasöründedir. Derleme ve yayımlama çıktısına aynı göreli yolla kopyalanır. [OpenCV’nin resmî model dosyası](https://github.com/opencv/opencv/blob/4.x/data/haarcascades/haarcascade_frontalface_default.xml) · [Tam Windows paketi](https://www.nuget.org/packages/OpenCvSharp4.Windows/4.13.0.20261107) · [Bitmap uzantı paketi](https://www.nuget.org/packages/OpenCvSharp4.Extensions/4.13.0.20261107)

## Windows’ta kurulum

1. .NET 10’u destekleyen Windows 10/11 x64 bilgisayara **.NET 10 SDK (x64)** kurun. Visual Studio kullanıyorsanız **Visual Studio 2026** ve **.NET masaüstü geliştirme** iş yükünü kurun. [Microsoft .NET kurulum yönergesi](https://learn.microsoft.com/tr-tr/dotnet/core/install/windows)
2. OpenCV yerel çalışma zamanı için güncel **Microsoft Visual C++ Redistributable (x64)** paketinin yüklü olduğunu kontrol edin. [Microsoft Visual C++ indirmeleri](https://learn.microsoft.com/tr-tr/cpp/windows/latest-supported-vc-redist)
3. Visual Studio’da `FaceLab.sln` dosyasını açıp **Debug / x64** yapılandırmasında **F5** tuşuna basın. Terminalden çalıştırmak için proje kökünde şu komutları kullanın.

```powershell
dotnet restore FaceLab.sln
dotnet run --project FaceLab.csproj
```

Derlenmiş uygulama x64 .NET 10 Desktop Runtime gerektirir. Kamera kullanacaksanız Windows **Ayarlar → Gizlilik ve güvenlik → Kamera** bölümünde kamera erişimine ve masaüstü uygulamalarına izin verin. Windows 10’da menü **Ayarlar → Gizlilik → Kamera** altında bulunur.

## Kullanım

### Fotoğrafta yüz tespiti

**Fotoğraf Seç** ile bir JPEG, PNG veya BMP dosyası açın. Görüntü, yüz kutuları ve yüz sayısı ekranda görünür. **Yüzleri Tespit Et**, seçili fotoğrafı yalnızca tespit modunda yeniden işler. Görüntüde yüz yoksa uygulama **Yüz bulunamadı** yazar.

### Eğitim ve fotoğrafta tanıma

Eğitim fotoğraflarını kişi başına bir alt klasörde hazırlayın. Klasör adı arayüzde etiket olarak görünür.

```text
EgitimFotograflari/
    Kisi1/
        01.jpg
        02.jpg
        03.jpg
    Kisi2/
        01.jpg
        02.jpg
        03.jpg
```

1. **Eğitim Klasörü Seç** ile `EgitimFotograflari` üst klasörünü seçin. En az iki etiket ve her etikette en az üç kullanılabilir fotoğraf gerekir.
2. **Modeli Eğit** düğmesine basın. Uygulama JPEG, PNG ve BMP dosyalarını tarar. Okunamayan, yüzsüz veya birden çok yüz içeren fotoğrafları atlar. **Eğitim ayrıntıları**, atlanan her örneğin nedenini ve etiket başına kullanılabilir sayıyı gösterir.
3. Model eğitildikten sonra yeni bir fotoğraf seçin veya mevcut fotoğraf için **Fotoğrafta Tanı** düğmesine basın. Kutudaki numarayı sonuç listesindeki satırla eşleştirin. Her satırda kişi etiketi veya **Bilinmiyor** ve varsa LBPH uzaklığı görünür. Model hazır değilken **Fotoğrafta Tanı**, **Önce modeli eğitin** mesajını gösterir.

Etkin eğitim sayıları son başarılı modeli gösterir. Başarısız yeniden eğitimden sonra önceki model kullanılabilir. Model oturum boyunca bellekte yaşar ve uygulama kapandığında bırakılır.

### Canlı kamera

**Kamerayı Başlat**, Windows’un varsayılan kamerasını açar ve çizilen yüz kutularıyla canlı görüntü gösterir. Eğitim tamamlandıysa kamera karelerine tanıma da uygulanır. Mavi kutu tespit edilen yüzü, yeşil kutu kabul edilen etiketi, kırmızı kutu **Bilinmiyor** sonucunu gösterir. **Kamerayı Durdur** düğmesi, pencereyi simge durumuna küçültme veya pencereyi kapatma kamera kaynağını bırakır. Fotoğraf ve eğitim kontrolleri kamera durduğunda tekrar açılır.

## Bilinen sınırlamalar

Haar modeli önden görülen yüzler için tasarlanmıştır. Profil, maske, gölge, hareket bulanıklığı ve küçük yüzler tespiti zorlaştırabilir. LBPH tahminleri ışık, çekim açısı ve eğitim örneklerinin çeşitliliğine duyarlıdır. Benzer yüzlerde yanlış eşleşme ve bilinen bir kişide **Bilinmiyor** sonucu mümkündür. Bu proje ders amaçlıdır ve kimlik doğrulama için uygun değildir.

Kameranın ilk açılışı veya kapanışı Windows sürücüsünün yanıtına bağlıdır. Bu bekleme boyunca arayüz çalışır. macOS’ta .NET SDK Windows hedefini derleyebilir. Windows Forms, yerel Windows OpenCV işlemleri ve gerçek kamera sınaması Windows x64’te yapılır.

## Gizlilik ve gönüllü rızası

Kendi fotoğraflarınızı veya açık rıza veren gönüllülerin fotoğraflarını kullanın. Eğitim verileri, fotoğraflar ve kamera kareleri yerel olarak işlenir. Kamera elle başlatılır ve görüntü önizleme alanında görünür. Veri yükleme, otomatik kayıt ve model dışa aktarma işlevleri bulunmaz. Kişisel görüntüleri, etiketleri ve kişisel model dosyalarını GitHub’da yayımlamayın. `.gitignore` yaygın fotoğraf ve model türlerini ve yerel veri klasörlerini kapsar. Commit içeriğini paylaşmadan önce kontrol edin.

## Ekran görüntüsü ve Windows doğrulaması

Windows 11 x64 üzerinde Debug derlemesi, uygulama açılışı, derleme çıktısındaki yerel OpenCV DLL dosyası ve Haar Cascade XML dosyası doğrulandı. FaceLab, örnek astronot fotoğrafında bir yüz tespit etti. Ekran görüntüsünde tespit kutusu ve yüz sayısı görünüyor. [Fotoğraf kaynağı ve kullanım bilgisi](https://scikit-image.org/docs/0.26.x/api/skimage.data.html#skimage.data.astronaut)

![FaceLab astronot örneğinde yüz tespit kutusu ve sonuç paneli](docs/screenshots/yuz-tespiti.png)

İki etiketli uygun örnek set bulunmadığından LBPH eğitimi ve yüz tanıma sonucu doğrulanmadı. Kamera ayrıca denenmedi.

## Proje belgeleri

- [Kod açıklamaları](KOD_ACIKLAMALARI.md)
- [Windows test kontrol listesi](TEST_CHECKLIST.md)
