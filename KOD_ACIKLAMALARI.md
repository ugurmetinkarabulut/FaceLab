# FaceLab kod açıklamaları

## 1. OpenCV nedir?

OpenCV, görüntü işleme ve bilgisayarlı görü için kullanılan açık kaynak bir kütüphanedir. FaceLab, OpenCV’yi renk dönüşümü, yüz tespiti, yüz kutusu çizimi, tahmin ve kamera okuma işlemlerinde kullanır. Örneğin `Cv2.Rectangle(image, face, color, 3)`, tespit edilen bölgenin çevresine üç piksel kalınlığında kutu çizer.

## 2. OpenCvSharp nedir?

OpenCvSharp, OpenCV işlevlerini C# üzerinden çağırmayı sağlar. C# kodunda `using OpenCvSharp;` yazıp `Mat` ve `CascadeClassifier` sınıflarını kullanırız. Asıl görüntü işlemleri paketin taşıdığı yerel OpenCV DLL’lerinde yürütülür.

## 3. Yüz tespiti ile yüz tanımanın farkı nedir?

`detector.Detect(image)`, görüntüde yüzlerin hangi dikdörtgenlerde olduğunu bulur. `recognizer.Predict(image, faces[index], limit)` ise belirli bir yüz dikdörtgeni için eğitim etiketlerinden hangisinin en yakın olduğunu araştırır. Tespit tek başına kullanılabilir.

## 4. Haar Cascade nedir?

Haar özellikleri, bir bölgede yan yana duran açık ve koyu alanların parlaklık farklarını ölçer. Örneğin göz çevresi ve yanak arasındaki parlaklık farkı bir özellik olarak değerlendirilebilir. Cascade modeli bu özellikleri aşamalar hâlinde kontrol eder. Yüze benzemeyen alanlar erken elenir. FaceLab, OpenCV’nin önden yüz görüntüleri için hazırladığı `Assets/haarcascade_frontalface_default.xml` dosyasını kullanır.

## 5. CascadeClassifier ne işe yarar?

`FaceDetector.LoadClassifier` XML dosyasını `File.ReadAllText` ile okur. OpenCV `FileStorage`, bellekteki XML’i açar. `candidate.Read(node)` çağrısı XML içindeki `cascade` bölümünü sınıflandırıcıya yükler. Uygulamanın yolu Türkçe karakter içerse de dosyayı .NET açabilir.

## 6. DetectMultiScale ne yapar?

`classifier.DetectMultiScale(gray, scaleFactor: 1.1, minNeighbors: 5, minSize: new OpenCvSharp.Size(30, 30))` gri görüntüyü farklı ölçeklerde tarar. `1.1` ölçek değişimini, `5` kabul için gereken komşu algı sayısını, `30 × 30` en küçük arama boyutunu belirler. Sonuç, `Rect[]` türünde bir dikdörtgen dizisidir.

## 7. Mat nedir?

`Mat`, OpenCV’nin görüntü ve matris nesnesidir. Bir renkli fotoğrafta her piksel, üç kanal değerine sahiptir. `Cv2.ImDecode(bytes, ImreadModes.Color)` dosyanın baytlarını renkli bir `Mat` nesnesine dönüştürür. `new Mat(image, rectangle)` yalnızca seçilen yüz bölgesine bakan bir görünüm oluşturur.

## 8. Gri ton dönüşümü neden yapılır?

`Cv2.CvtColor(region, gray, ColorConversionCodes.BGR2GRAY)`, mavi, yeşil ve kırmızı kanallarını piksel başına tek parlaklık değerine indirir. Haar ve LBPH bu parlaklık bilgisiyle çalışır. `Cv2.EqualizeHist` parlaklık dağılımını yeniden düzenleyerek kontrastı artırabilir.

## 9. LBPH algoritması nedir?

LBPH, **Local Binary Patterns Histograms** kısaltmasıdır. Bir pikselin komşularının parlaklığını merkez pikselle karşılaştırıp küçük bir desen kodu üretir. Yüzün her hücresinde bu kodların kaç kez görüldüğünü histogram olarak özetler. `LBPHFaceRecognizer.Create()`, bu özetleri eğitim örnekleriyle karşılaştırabilen gerçek OpenCV modelini oluşturur.

## 10. Model eğitimi nasıl gerçekleştirilir?

`FindLabelFolders` ilk düzeydeki kişi klasörlerini sıralar. Eğitim döngüsü dosyayı okur ve `rectangles.Length != 1` ise dosyayı nedenini belirterek atlar. `PrepareFace` kalan yüzleri gri tonlu, kontrastı eşitlenmiş 128 × 128 görüntülere dönüştürür. `HasEnoughPhotos` en az iki etiket ve etiket başına üç geçerli örnek arar. `newModel.Train(faces, labels)`, yüz matrislerinden ve onlara karşılık gelen sayı listesinden modeli eğitir.

## 11. Tahmin ve etiket ilişkisi nasıl çalışır?

Klasör sırasındaki `id`, `labels.Add(id)` ile her yüzün sayısal etiketi olur. `newNames.Add(id, name)` sayıyı klasör adına bağlar. Örneğin sıralamada ilk klasörün 0, ikinci klasörün 1 kimliği olur. `model.Predict(face, out int label, out double distance)` sonrasında `InterpretPrediction` sözlükte bu kimliğe karşılık gelen adı arar.

## 12. Confidence/distance değeri nedir?

OpenCV’nin kimi API’lerde `confidence` adını verdiği LBPH çıktısı, iki temsil arasındaki uzaklıktır. Değer küçüldükçe örnekler genellikle daha benzerdir. Bu değer başarı yüzdesi değildir. `distance > threshold` olduğunda FaceLab **Bilinmiyor** sonucunu ve varsa uzaklığı gösterir. Model geçerli bir sayı üretmediyse uzaklık alanı çizgi gösterir.

## 13. VideoCapture ne işe yarar?

`CameraService.Start`, `device.Open(0)` ile varsayılan kamerayı açar. `capture.Read(frame)` bir kareyi `Mat` içine okur. `MainForm.RunCameraAsync`, `CaptureCamera` döngüsünü `Task.Run` ile arayüzün dışına alır. Kamera aynı iş parçacığında sırayla açılır, okunur ve kapatılır. `Invoke`, sonuçları ekrana aktarmak ve eşik değerini almak için arayüz iş parçacığına geçer. Döngü her karede durdurma isteğini kontrol eder.

## 14. PictureBox nasıl kullanılır?

`BitmapConverter.ToBitmap(image)`, çizilmiş OpenCV görüntüsünü Windows Forms’un gösterebildiği biçime çevirir. `ReplacePreview` yeni görseli `preview.Image` alanına verir ve eski görseli bırakır. `PictureBoxSizeMode.Zoom` görüntü oranını koruyarak pencereye sığdırır.

## 15. IDisposable ve Dispose neden gereklidir?

OpenCV nesneleri, kamera ve bitmap gibi kaynakların bir bölümü .NET’in çöp toplayıcısı dışında çalışır. `using var gray = new Mat()` kapsam sonunda bu kaynağı serbest bırakır. Eğitimde biriken yüz matrisleri `finally` içinde bırakılır. Form kapanışında kamera, LBPH modeli, sınıflandırıcı ve önizleme görseli kapatılır.

## 16. try-catch neden kullanılır?

Dosyanın silinmesi, kameranın açılamaması veya DLL’nin eksik olması gibi durumlarda işlem hata verebilir. Örneğin `catch (Exception ex) when (ex is IOException or InvalidDataException)`, okunamayan bir eğitim dosyasının nedenini ayrıntılara ekler ve diğer fotoğraflara geçer. Ana form, işlem seviyesinde yakalanan hatayı durum satırında gösterir. `finally`, hata olsa bile ayrılmış kaynakların bırakılmasını sağlar.

## 17. Sınıfları neden ayırdık?

| Sınıf | Görevi |
| --- | --- |
| `Program` | Windows Forms’u hazırlar ve `MainForm` nesnesini çalıştırır. |
| `MainForm` | Pencereyi kurar, düğmeleri yönetir, işlemleri çağırır ve sonuçları gösterir. |
| `FaceDetector` | Fotoğrafı okur, Haar modelini yükler ve yüz dikdörtgenlerini bulur. |
| `FaceRecognizerService` | Eğitim fotoğraflarını doğrular, LBPH modelini ve etiket sözlüğünü yönetir, tahmin yapar. |
| `CameraService` | Varsayılan kamerayı açar, kare okur ve aygıtı kapatır. |
| `TrainingResult`, `FacePrediction`, `ProcessedImage` | Eğitim durumunu, tek bir yüzün tahminini ve ekrana taşınan görüntü sonucunu tutan küçük veri kayıtlarıdır. |

Ayrım sayesinde, örneğin kamera aygıtını açma kodunu değiştirmek için fotoğraf eğitim döngüsüne dokunmak gerekmez.

## 18. Projede kullanılan OOP kavramları nelerdir?

- **Kapsülleme.** LBPH modeli `FaceRecognizerService` içinde `private` alanda tutulur. Form, modeli `Train` ve `Predict` üzerinden kullanır.
- **Soyutlama.** Form, yüz arama adımlarını `Detect` çağrısına bırakır. Çağıran kodun gri ton ve Haar ayarlarını bilmesi gerekmez.
- **Bileşim.** `MainForm`, bir tespit, bir tanıma ve bir kamera nesnesine sahiptir. Tanıma servisi eğitimi için mevcut tespit nesnesini kullanır.
- **Kalıtım ve çok biçimlilik.** `MainForm : Form`, Windows Forms pencere davranışını devralır. `OnFormClosing` ve `Dispose` metotlarını geçersiz kılar. Windows Forms bu olaylarda FaceLab’in uyguladığı sürümleri çağırır.
- **Arayüz.** Üç işlem sınıfı da `IDisposable` uygulayarak kendi kaynaklarını aynı `Dispose` işlemiyle serbest bırakır.
