using OpenCvSharp;

namespace FaceLab;

internal sealed class FaceDetector : IDisposable
{
    private const string ModelName = "haarcascade_frontalface_default.xml";
    private CascadeClassifier? classifier;

    // OpenCV dosya adını değil, .NET ile okunan XML içeriğini alır.
    private static CascadeClassifier LoadClassifier()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", ModelName);
        string xml;
        try
        {
            xml = File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Haar Cascade modeli okunamadı. Assets/{ModelName} dosyasını kontrol edin.", ex);
        }

        var candidate = new CascadeClassifier();
        try
        {
            using var storage = new FileStorage(xml, FileStorage.Modes.Read | FileStorage.Modes.Memory);
            using var node = storage["cascade"];
            if (node is null || !candidate.Read(node) || candidate.Empty())
                throw new InvalidOperationException($"Haar Cascade modeli yüklenemedi. Assets/{ModelName} dosyasını kontrol edin.");

            return candidate;
        }
        catch (OpenCVException ex)
        {
            candidate.Dispose();
            throw new InvalidOperationException($"Haar Cascade XML dosyası yüklenemedi. Assets/{ModelName} dosyasını kontrol edin.", ex);
        }
        catch
        {
            candidate.Dispose();
            throw;
        }
    }

    // Gri görüntüde, farklı büyüklüklerde önden görülen yüzleri arar.
    public Rect[] Detect(Mat image)
    {
        classifier ??= LoadClassifier();
        using var gray = new Mat();
        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        return classifier.DetectMultiScale(gray, scaleFactor: 1.1, minNeighbors: 5,
            minSize: new OpenCvSharp.Size(30, 30));
    }

    // ImDecode, Türkçe karakter içeren dosya yollarıyla da çalışır.
    public static Mat ReadPhoto(string path)
    {
        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException("Fotoğraf açılamadı. Dosyayı ve erişim iznini kontrol edin.", ex);
        }

        const string invalidPhoto = "Fotoğraf bozuk veya desteklenmeyen bir biçimde.";
        if (bytes.Length == 0)
            throw new InvalidDataException(invalidPhoto);

        Mat image;
        try
        {
            image = Cv2.ImDecode(bytes, ImreadModes.Color);
        }
        catch (OpenCVException ex)
        {
            throw new InvalidDataException(invalidPhoto, ex);
        }

        if (!image.Empty())
            return image;

        image.Dispose();
        throw new InvalidDataException(invalidPhoto);
    }

    public void Dispose()
    {
        classifier?.Dispose();
        classifier = null;
    }
}
