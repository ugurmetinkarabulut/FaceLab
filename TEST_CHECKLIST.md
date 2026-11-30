# FaceLab test kontrol listesi

Gerçek görüntü, LBPH modeli, kamera ve pencere adımlarını Windows 10/11 x64 üzerinde uygulayın. Sonuçlarla birlikte Windows sürümünü, .NET SDK sürümünü, kullanılan eşiği ve test tarihini yazın. Test fotoğraflarını ve gönüllülerin adlarını depoya eklemeyin. Rapor için `Kisi1`, `Kisi2` ve `Bilinmiyor` gibi etiketler yeterlidir.

## Kurulum ve arayüz

- [ ] `dotnet restore FaceLab.sln` başarılı. Varsa NuGet güvenlik uyarısının kodunu kaydedin.
- [ ] Debug ve Release x64 çıktıları derleniyor. Çıktıda `Assets/haarcascade_frontalface_default.xml`, `OpenCvSharpExtern.dll` ve `opencv_videoio_ffmpeg4130_64.dll` bulunuyor.
- [ ] Visual Studio veya terminalden uygulama açılıyor. Kamera kendiliğinden açılmıyor ve sayaçlar sıfır gösteriyor.
- [ ] Pencereyi minimum genişliğe getirip büyütün. Düğmeler erişilebilir, önizleme oranı doğru ve gerekirse sağ bölüm kaydırılabiliyor.
- [ ] Ekran ölçeğini %125 veya %150 yaparak görüntü ve kontrolleri tekrar kontrol edin.

## Fotoğrafta tespit

- [ ] Kamera kullanmadan, izinli tek bir önden yüz fotoğrafını seçin. Bir kutu ve 1 yüz beklenir.
- [ ] İzinli grup fotoğrafında her tespit bir kutu ve numarayla gösteriliyor. Elle sayılan yüzler ile tespit sayısı farklıysa kaçırılan ya da fazladan kutuları raporlayın.
- [ ] Yüz içermeyen bir görsel seçin. **Yüz bulunamadı** gösteriliyor, kutu yok ve sayım 0.
- [ ] Boş JPEG, bozuk JPEG ve **Tüm dosyalar** üzerinden desteklenmeyen bir dosya deneyin. Hata açıklaması görünür ve sonraki geçerli fotoğraf açılabilir.
- [ ] Türkçe karakterli bir yoldan geçerli fotoğraf açın. Çıktıyı da Türkçe karakterli bir klasörden çalıştırıp Haar modelinin yüklendiğini doğrulayın.
- [ ] Model eğitmeden geçerli fotoğraf üzerinde **Fotoğrafta Tanı** düğmesine basın. **Önce modeli eğitin** mesajı görünür ve tahmin üretilmez.

## Eğitim ve veri doğrulama

- [ ] Boş eğitim klasörü ve tek alt klasörle ayrı denemeler yapın. Eğitim reddedilir.
- [ ] İki etiketle deneyin, etiketlerden birinde yalnızca iki geçerli yüz olsun. Eğitim reddedilir ve hangi klasörde kaç fotoğrafın kullanılabilir olduğu gösterilir.
- [ ] Yüzsüz fotoğraf, çok yüzlü fotoğraf, bozuk dosya ve desteklenmeyen uzantı ekleyin. Her örnek nedeni yazılarak atlanır. Her etikette üç geçerli fotoğraf kaldığında eğitim başarılı olur.
- [ ] İki etikette üçer geçerli fotoğrafla başlayın. Başarıdan sonra model durumu, 2 etiket ve 6 eğitim fotoğrafı görünür.
- [ ] Başarılı eğitimden sonra geçersiz klasörle tekrar eğitin. Önceki model ve sayaçları kullanılabilir. Sonra farklı etiketlerle geçerli eğitim yapın ve yeni tahminlerde yeni etiketleri doğrulayın.
- [ ] Uygulamayı kapatıp tekrar açın. Eğitim sayaçları ve model durumu başlangıç değerlerine dönüyor.

## Gerçek LBPH tahminleri

Her kişi için eğitim setinde kullanılmamış fotoğraflar hazırlayın. Mümkünse her etiketten en az üç test fotoğrafı, ayrıca eğitim setinde hiç yer almayan gönüllülerden en az üç fotoğraf kullanın.

- [ ] Her eğitim etiketinden farklı bir fotoğrafla birkaç tahmin yapın. Beklenen etiket, dönen etiket ve uzaklığı kaydedin.
- [ ] Eğitim dışındaki gönüllüleri deneyin. **Bilinmiyor** beklenen denemelerde yanlışlıkla atanan etiketleri de yazın.
- [ ] Tespit edilen bir yüzün uzaklığını görün. Eşiği bu uzaklığın altına indirip **Fotoğrafta Tanı** düğmesine tekrar basın. **Bilinmiyor** görünürken uzaklık sayısal olarak kalır. Eşiğin aralığında kalıyorsa eşik yükseltildiğinde etiket kabul edilir.
- [ ] Tanıdık ve tanımadık kişileri içeren bir grup fotoğrafı deneyin. Her kutu numarası ilgili sonuç satırıyla eşleşir.
- [ ] Işık, baş açısı ve mesafeyi değiştirerek denemeleri tekrarlayın. Yanlış tanımaları, yanlış **Bilinmiyor** sonuçlarını ve tespit edilemeyen yüzleri ayrı ayrı kaydedin.

| Deneme | Beklenen etiket | Çıkan etiket | LBPH uzaklığı | Eşik | Sonuç ve koşullar |
| --- | --- | --- | --- | --- | --- |
| 1 | | | | | |
| 2 | | | | | |
| 3 | | | | | |

## Kamera ve kaynaklar

- [ ] Kamerayı model eğitmeden başlatın. Canlı görüntü ve tespit kutuları görünür. Durdurup Windows Kamera uygulamasında aygıtın tekrar açılabildiğini doğrulayın.
- [ ] Modeli eğitip kamerayı başlatın. İzinli bir tanıdık ve bir tanımadık yüzle etiket, uzaklık, kutu rengi ve eşik değişimini kontrol edin.
- [ ] Başlat’a hızlıca birden fazla tıklayın ve açılış sırasında Durdur’a basın. İkinci yakalama başlamaz ve işlem bittikten sonra düğmeler yeniden kullanılabilir.
- [ ] Kamerayı birkaç kez başlatıp durdurun. Kamera açıkken ve açılış sürerken pencereyi ayrı ayrı kapatın. Sonraki açılışta FaceLab veya Windows Kamera aygıtı kullanabilmeli.
- [ ] Kamerayı devre dışı bırakıp, kamera iznini kaldırarak ve kamerayı başka bir uygulama kullanırken ayrı ayrı deneyin. Hata okunabilir, pencere açık ve fotoğraf işleme kullanılabilir kalır.
- [ ] Kamera akışı sırasında cihazı ayırın. Uygulama okunamayan karelerden sonra hata verir ve yeniden başlatılabilir.
- [ ] Kamera sırasında pencereyi taşıyın, boyutlandırın ve durdurma düğmesini kullanın. Arayüz yanıt verir.
- [ ] Kamera açıkken pencereyi simge durumuna küçültün. Kamera durur ve pencereyi geri getirdiğinizde kendiliğinden başlamaz.
- [ ] Kamera ve eğitim sonrasında proje ve çıktı klasörlerinde yeni fotoğraf, video veya kişisel model dosyası olmadığını kontrol edin.

## OpenCV dosya hataları

Bu adımları derleme çıktısının bir kopyasında uygulayın. Her testten sonra dosyayı geri koyup uygulamayı yeniden başlatın.

- [ ] Cascade XML’i kaldırın. Fotoğraf işlenirken model dosyasının eksik olduğunu açıklayan hata görünür. Dosya geri alındığında tekrar denenebilir.
- [ ] Cascade XML’in kopyasını bozup geçerli fotoğraf seçin. Modelin yüklenemediği açıklanır.
- [ ] `OpenCvSharpExtern.dll` dosyasını kaldırın. Uygulama açılır ve ilk görüntü işlemi yerel DLL tanılamasını gösterir.

## Ekran görüntüleri

- [ ] Tespit penceresinde kutuları ve sayacı gösteren gerçek bir görüntü alın.
- [ ] Tanıma penceresinde bir sonuç satırı ve uzaklık gösteren gerçek bir görüntü alın.
- [ ] Bir görüntüyü paylaşmadan önce gönüllü yüzlerini, kişisel etiketleri ve özel yolları görünmez hâle getirin.

## macOS doğrulaması

macOS’ta .NET SDK 10.0.401 ile paketler geri yüklendi. NuGet’in doğrudan ve geçişli bağımlılık taramasında bilinen güvenlik açığı raporlanmadı. Windows hedefinin Debug ve Release derlemeleri doğrulandı.

Yerel OpenCV DLL’leri yüklenmeden 21 mantık kontrolü çalıştırıldı. Kontroller eksik ve yetersiz eğitim klasörlerini, kullanılabilir örnek sayısı kurallarını, Türkçe klasör adlarını, eğitimsiz tahminin engellenmesini, etiket eşlemesini, eşik sınırını, geçersiz uzaklıkları, boş veya eksik dosyaları ve hiç açılmamış kaynakların tekrar kapatılmasını kapsadı. Gerçek görüntü işleme, LBPH eğitimi ve tahmini, WinForms arayüzü ile kamera yukarıdaki Windows listesinden doğrulanmalıdır.
