using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceLab;

internal sealed record TrainingResult(bool Success, int LabelCount, int PhotoCount, IReadOnlyList<string> Details);
internal sealed record FacePrediction(string Label, double? Distance, bool IsKnown);

internal sealed class FaceRecognizerService(FaceDetector detector) : IDisposable
{
    private const int MinimumLabels = 2;
    private const int MinimumPhotosPerLabel = 3;
    private static readonly OpenCvSharp.Size FaceSize = new(128, 128);
    private static readonly HashSet<string> PhotoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp"
    };

    private LBPHFaceRecognizer? model;
    private Dictionary<int, string> names = new();
    public bool IsTrained => model is not null;

    // İlk düzeydeki her alt klasör ayrı bir etikettir.
    internal static string[] FindLabelFolders(string folder)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException("Eğitim klasörü bulunamadı veya erişilemiyor.");

        return Directory.GetDirectories(folder)
            .Where(path => !Path.GetFileName(path).StartsWith('.'))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    internal static bool HasEnoughPhotos(IReadOnlyCollection<int> photoCounts)
    {
        return photoCounts.Count >= MinimumLabels && photoCounts.All(count => count >= MinimumPhotosPerLabel);
    }

    // Yalnızca tek bir yüz içeren okunabilir fotoğrafları eğitime alır.
    public TrainingResult Train(string folder)
    {
        string[] labelFolders = FindLabelFolders(folder);
        var details = new List<string>();
        if (labelFolders.Length < MinimumLabels)
        {
            details.Add($"Bulunan etiket: {labelFolders.Length}. En az iki etiket alt klasörü gerekli.");
            return new TrainingResult(false, labelFolders.Length, 0, details);
        }

        var faces = new List<Mat>();
        var labels = new List<int>();
        var counts = new List<int>();
        var newNames = new Dictionary<int, string>();

        try
        {
            for (int id = 0; id < labelFolders.Length; id++)
            {
                string labelFolder = labelFolders[id];
                string name = Path.GetFileName(labelFolder);
                int usable = 0;
                foreach (string path in Directory.GetFiles(labelFolder).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                {
                    string fileName = Path.GetFileName(path);
                    if (fileName.StartsWith('.'))
                        continue;

                    string sample = $"{name}/{fileName}";
                    if (!PhotoExtensions.Contains(Path.GetExtension(path)))
                    {
                        details.Add($"{sample}: Desteklenmeyen dosya uzantısı.");
                        continue;
                    }

                    Mat image;
                    try
                    {
                        image = FaceDetector.ReadPhoto(path);
                    }
                    catch (Exception ex) when (ex is IOException or InvalidDataException)
                    {
                        details.Add($"{sample}: {ex.Message}");
                        continue;
                    }

                    using (image)
                    {
                        Rect[] rectangles = detector.Detect(image);
                        if (rectangles.Length != 1)
                        {
                            string reason = rectangles.Length == 0 ? "Yüz bulunamadı." : "Birden fazla yüz bulundu.";
                            details.Add($"{sample}: {reason}");
                            continue;
                        }

                        faces.Add(PrepareFace(image, rectangles[0]));
                        labels.Add(id);
                        usable++;
                    }
                }

                newNames.Add(id, name);
                counts.Add(usable);
                string note = usable < MinimumPhotosPerLabel ? " En az 3 gerekli." : "";
                details.Add($"{name}: {usable} kullanılabilir fotoğraf.{note}");
            }

            if (!HasEnoughPhotos(counts))
                return new TrainingResult(false, labelFolders.Length, faces.Count, details);

            // Başarılı eğitimden sonra yeni model ve ad eşlemesi birlikte devreye girer.
            var newModel = LBPHFaceRecognizer.Create();
            try
            {
                newModel.Train(faces, labels);
            }
            catch
            {
                newModel.Dispose();
                throw;
            }

            model?.Dispose();
            model = newModel;
            names = newNames;
            return new TrainingResult(true, names.Count, faces.Count, details);
        }
        finally
        {
            foreach (Mat face in faces)
                face.Dispose();
        }
    }

    // Eğitim ve tahmin aynı kırpma, gri ton, boyut ve histogram işlemlerini kullanır.
    private static Mat PrepareFace(Mat image, Rect rectangle)
    {
        using var region = new Mat(image, rectangle);
        using var gray = new Mat();
        Cv2.CvtColor(region, gray, ColorConversionCodes.BGR2GRAY);

        var prepared = new Mat();
        try
        {
            Cv2.Resize(gray, prepared, FaceSize, interpolation: InterpolationFlags.Linear);
            Cv2.EqualizeHist(prepared, prepared);
            return prepared;
        }
        catch
        {
            prepared.Dispose();
            throw;
        }
    }

    public FacePrediction Predict(Mat image, Rect rectangle, double threshold)
    {
        if (model is null)
            throw new InvalidOperationException("Önce modeli eğitin.");

        using Mat face = PrepareFace(image, rectangle);
        model.Predict(face, out int label, out double distance);
        return InterpretPrediction(names, label, distance, threshold);
    }

    // Uzaklığı korur ve eşiği aşan sonuçları bilinmiyor olarak işaretler.
    internal static FacePrediction InterpretPrediction(
        IReadOnlyDictionary<int, string> labels, int label, double distance, double threshold)
    {
        if (!double.IsFinite(distance) || distance < 0 || distance == double.MaxValue)
            return new FacePrediction("Bilinmiyor", null, false);

        if (label < 0 || distance > threshold || !labels.TryGetValue(label, out string? name))
            return new FacePrediction("Bilinmiyor", distance, false);

        return new FacePrediction(name, distance, true);
    }

    public void Dispose()
    {
        model?.Dispose();
        model = null;
        names.Clear();
    }
}
