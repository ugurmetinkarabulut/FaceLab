using System.Globalization;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using DrawingSize = System.Drawing.Size;

namespace FaceLab;

internal sealed class MainForm : Form
{
    private static readonly Color Background = Color.FromArgb(13, 23, 40);
    private static readonly Color Surface = Color.FromArgb(24, 38, 60);
    private static readonly Color Foreground = Color.FromArgb(237, 243, 252);
    private static readonly Color Muted = Color.FromArgb(176, 195, 220);
    private static readonly Color Blue = Color.FromArgb(47, 107, 204);
    private static readonly Color Green = Color.FromArgb(106, 223, 158);
    private static readonly Color Red = Color.FromArgb(255, 135, 147);

    private readonly FaceDetector detector = new();
    private readonly FaceRecognizerService recognizer;
    private readonly CameraService camera = new();

    private readonly PictureBox preview = new()
    {
        Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Color.FromArgb(7, 15, 28), AccessibleName = "Görüntü önizlemesi"
    };
    private readonly Button selectPhoto = MakeButton("Fotoğraf Seç", Blue);
    private readonly Button detectFaces = MakeButton("Yüzleri Tespit Et");
    private readonly Button recognizeFaces = MakeButton("Fotoğrafta Tanı");
    private readonly Button startCamera = MakeButton("Kamerayı Başlat");
    private readonly Button stopCamera = MakeButton("Kamerayı Durdur");
    private readonly Button selectFolder = MakeButton("Eğitim Klasörü Seç");
    private readonly Button trainModel = MakeButton("Modeli Eğit", Blue);

    private readonly Label status = MakeLabel("Hazır. Fotoğraf seçin veya kamerayı başlatın.", Muted);
    private readonly Label folderName = MakeLabel("Klasör seçilmedi.", Muted);
    private readonly Label modelStatus = MakeLabel("Model eğitilmedi.", Muted);
    private readonly Label labelCount = MakeLabel("Etiket sayısı   0", Foreground);
    private readonly Label photoCount = MakeLabel("Eğitim fotoğrafı   0", Foreground);
    private readonly Label faceCount = MakeLabel("Tespit edilen yüz   0", Foreground);
    private readonly NumericUpDown threshold = new()
    {
        Minimum = 0, Maximum = 1000, Value = 70, DecimalPlaces = 1, Increment = 1,
        Width = 83, TextAlign = HorizontalAlignment.Right, AccessibleName = "LBPH eşiği",
        BackColor = Background, ForeColor = Foreground
    };
    private readonly ListBox predictions = new()
    {
        Dock = DockStyle.Fill, BackColor = Background, ForeColor = Foreground,
        HorizontalScrollbar = true, IntegralHeight = false, AccessibleName = "Yüz tahminleri"
    };
    private readonly TextBox trainingDetails = new()
    {
        Dock = DockStyle.Fill, BackColor = Background, ForeColor = Foreground,
        Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        Text = "Eğitim tamamlandığında ayrıntılar burada görünür.",
        AccessibleName = "Eğitim ayrıntıları"
    };

    private string? photoPath;
    private string? trainingFolder;
    private bool working;
    private bool closingRequested;
    private CancellationTokenSource? cameraCancellation;

    public MainForm()
    {
        recognizer = new FaceRecognizerService(detector);
        Text = "FaceLab";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new DrawingSize(1200, 770);
        MinimumSize = new DrawingSize(1080, 710);
        Font = new Font("Segoe UI", 10);
        BackColor = Background;
        ForeColor = Foreground;

        BuildLayout();
        selectPhoto.Click += async (_, _) => await SelectPhotoAsync();
        detectFaces.Click += async (_, _) => await ShowPhotoAsync(requestRecognition: false);
        recognizeFaces.Click += async (_, _) => await ShowPhotoAsync(requestRecognition: true);
        selectFolder.Click += (_, _) => SelectTrainingFolder();
        trainModel.Click += async (_, _) => await TrainAsync();
        startCamera.Click += async (_, _) => await RunCameraAsync();
        stopCamera.Click += (_, _) => RequestCameraStop();
        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized)
                RequestCameraStop();
        };
        UpdateButtons();
    }

    private void BuildLayout()
    {
        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(22, 14, 22, 14),
            ColumnCount = 2, RowCount = 3
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 355));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = MakeLabel("FaceLab", Foreground);
        title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
        page.Controls.Add(title, 0, 0);
        page.SetColumnSpan(title, 2);
        status.AutoEllipsis = true;
        status.AccessibleName = "Uygulama durumu";
        page.Controls.Add(status, 0, 1);
        page.SetColumnSpan(status, 2);

        var viewer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5,
            Padding = new Padding(12), Margin = new Padding(0, 0, 12, 0), BackColor = Surface
        };
        viewer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        viewer.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
        viewer.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        viewer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        viewer.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
        viewer.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
        viewer.Controls.Add(MakeHeading("Görüntü"), 0, 0);
        viewer.Controls.Add(MakeLabel("Tespit yüzün yerini bulur. Tanıma, bulunan yüzü eğitim etiketleriyle karşılaştırır.", Muted), 0, 1);
        viewer.Controls.Add(preview, 0, 2);
        viewer.Controls.Add(MakeButtonRow(selectPhoto, detectFaces, recognizeFaces), 0, 3);
        viewer.Controls.Add(MakeButtonRow(startCamera, stopCamera), 0, 4);
        page.Controls.Add(viewer, 0, 2);

        var sidebar = new Panel
        {
            Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12),
            Margin = Padding.Empty, BackColor = Surface
        };
        var settings = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };
        settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void AddRow(Control control, int height)
        {
            int row = settings.RowCount++;
            settings.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            settings.Controls.Add(control, 0, row);
        }

        AddRow(MakeHeading("Eğitim"), 28);
        AddRow(MakeButtonRow(selectFolder, trainModel), 46);
        folderName.AutoEllipsis = true;
        AddRow(folderName, 24);
        AddRow(modelStatus, 25);
        AddRow(labelCount, 23);
        AddRow(photoCount, 23);
        AddRow(MakeLabel("Eğitim ayrıntıları", Muted), 23);
        AddRow(trainingDetails, 86);
        AddRow(MakeHeading("Sonuçlar"), 35);
        AddRow(faceCount, 25);
        AddRow(MakeLabel("Tanınan kişi / LBPH uzaklığı", Muted), 25);
        AddRow(predictions, 105);
        var thresholdRow = MakeButtonRow(MakeLabel("LBPH eşiği", Muted), threshold);
        threshold.Margin = new Padding(6, 7, 0, 0);
        AddRow(thresholdRow, 39);

        sidebar.Controls.Add(settings);
        page.Controls.Add(sidebar, 1, 2);
        Controls.Add(page);
    }

    private static Label MakeLabel(string text, Color color) => new()
    {
        Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = color
    };

    private static Label MakeHeading(string text)
    {
        Label label = MakeLabel(text, Foreground);
        label.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        return label;
    }

    private static Button MakeButton(string text, Color? color = null)
    {
        var button = new Button
        {
            Text = text, AutoSize = true, MinimumSize = new DrawingSize(0, 34),
            Padding = new Padding(7, 0, 7, 0), Margin = new Padding(0, 5, 7, 0),
            BackColor = color ?? Color.FromArgb(39, 60, 89), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private static FlowLayoutPanel MakeButtonRow(params Control[] controls)
    {
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
        foreach (Control control in controls)
        {
            if (control is Label label)
            {
                label.Dock = DockStyle.None;
                label.AutoSize = true;
                label.Margin = new Padding(0, 9, 0, 0);
            }
            row.Controls.Add(control);
        }
        return row;
    }

    private async Task SelectPhotoAsync()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Fotoğraf seçin",
            Filter = "Fotoğraflar (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        photoPath = dialog.FileName;
        await ShowPhotoAsync(recognizer.IsTrained);
    }

    private async Task ShowPhotoAsync(bool requestRecognition)
    {
        if (requestRecognition && !recognizer.IsTrained)
        {
            SetStatus("Önce modeli eğitin.", Red);
            return;
        }

        if (photoPath is not string path)
            return;

        ClearPreview();
        double limit = (double)threshold.Value;
        await RunWorkAsync("Fotoğraf işleniyor…", async () =>
        {
            ProcessedImage result = await Task.Run(() =>
            {
                using Mat photo = FaceDetector.ReadPhoto(path);
                return ProcessImage(photo, requestRecognition, limit);
            });
            ShowProcessedImage(result);

            if (result.FaceCount == 0)
                SetStatus("Yüz bulunamadı.", Red);
            else if (requestRecognition)
                SetRecognitionStatus(result, "Fotoğraf");
            else
                SetStatus("Fotoğraf: Yüz tespiti tamamlandı.", Green);
        });
    }

    private void SelectTrainingFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Kişi alt klasörlerini içeren eğitim klasörünü seçin.",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        trainingFolder = dialog.SelectedPath;
        folderName.Text = "Klasör   " + new DirectoryInfo(trainingFolder).Name;
        trainingDetails.Text = "Seçilen klasörü işlemek için Modeli Eğit düğmesini kullanın.";
        SetStatus("Eğitim klasörü seçildi.", Green);
        UpdateButtons();
    }

    private async Task TrainAsync()
    {
        if (trainingFolder is not string folder)
            return;

        trainingDetails.Text = "Fotoğraflar inceleniyor…";
        await RunWorkAsync("LBPH eğitimi sürüyor…", async () =>
        {
            TrainingResult result = await Task.Run(() => recognizer.Train(folder));
            trainingDetails.Lines = result.Details.ToArray();
            if (!result.Success)
            {
                SetStatus(recognizer.IsTrained
                    ? "Eğitim verisi yetersiz. Önceki model etkin. Ayrıntıları inceleyin."
                    : "Eğitim verisi yetersiz. Ayrıntıları inceleyin.", Red);
                return;
            }

            modelStatus.Text = "Model eğitildi.";
            modelStatus.ForeColor = Green;
            labelCount.Text = $"Etiket sayısı   {result.LabelCount}";
            photoCount.Text = $"Eğitim fotoğrafı   {result.PhotoCount}";
            ClearPreview();
            SetStatus("Model eğitildi. Fotoğraf seçebilir, açık fotoğrafı tanıtabilir veya kamerayı başlatabilirsiniz.", Green);
        }, isTraining: true);
    }

    // Uzun fotoğraf ve eğitim işlemleri sürerken arayüz yanıt vermeyi sürdürür.
    private async Task RunWorkAsync(string message, Func<Task> work, bool isTraining = false)
    {
        working = true;
        UpdateButtons();
        SetStatus(message);
        try
        {
            await work();
        }
        catch (Exception ex)
        {
            string error = DescribeError(ex);
            if (isTraining)
            {
                string previousModel = recognizer.IsTrained ? " Önceki model etkin." : "";
                trainingDetails.Text = error + previousModel;
                SetStatus(error + previousModel, Red);
            }
            else
            {
                SetStatus(error, Red);
            }
        }
        finally
        {
            working = false;
            FinishOperation();
        }
    }

    // Kamera aygıtı aynı arka plan iş parçacığında açılır, okunur ve kapatılır.
    private async Task RunCameraAsync()
    {
        if (cameraCancellation is not null || working || closingRequested)
            return;

        using var cancellation = new CancellationTokenSource();
        cameraCancellation = cancellation;
        CancellationToken token = cancellation.Token;
        UpdateButtons();
        SetStatus("Kamera açılıyor…");

        bool previewStarted = false;
        string? error = null;
        bool useModel = recognizer.IsTrained;
        try
        {
            await Task.Run(() => CaptureCamera(token, useModel, () =>
            {
                previewStarted = true;
                photoPath = null;
                ClearPreview();
            }));
        }
        catch (Exception ex)
        {
            error = DescribeError(ex);
        }
        finally
        {
            cameraCancellation = null;
            if (previewStarted)
                ClearPreview();
            SetStatus(error ?? "Kamera durduruldu.", error is null ? Muted : Red);
            FinishOperation();
        }
    }

    private void CaptureCamera(CancellationToken token, bool useModel, Action startPreview)
    {
        try
        {
            camera.Start();
            double limit = Invoke(() =>
            {
                if (!token.IsCancellationRequested)
                    startPreview();
                return (double)threshold.Value;
            });

            using var frame = new Mat();
            int emptyFrames = 0;
            while (!token.IsCancellationRequested)
            {
                if (camera.TryRead(frame))
                {
                    emptyFrames = 0;
                    if (token.IsCancellationRequested)
                        break;

                    ProcessedImage result = ProcessImage(frame, useModel, limit);
                    limit = Invoke(() =>
                    {
                        if (token.IsCancellationRequested)
                        {
                            result.Bitmap.Dispose();
                        }
                        else
                        {
                            ShowProcessedImage(result);
                            SetRecognitionStatus(result, "Kamera açık");
                        }
                        return (double)threshold.Value;
                    });
                }
                else if (++emptyFrames == 12)
                {
                    throw new InvalidOperationException(
                        "Kameradan görüntü alınamadı. Bağlantıyı ve kamera iznini kontrol edin.");
                }

                if (token.WaitHandle.WaitOne(80))
                    break;
            }
        }
        finally
        {
            camera.Stop();
        }
    }

    // Tahminler çizimden önce alınır. Kutular ve sonuç satırları aynı numarayı taşır.
    private ProcessedImage ProcessImage(Mat image, bool useModel, double limit)
    {
        Rect[] faces = detector.Detect(image);
        var results = new FacePrediction[useModel ? faces.Length : 0];
        for (int index = 0; index < results.Length; index++)
            results[index] = recognizer.Predict(image, faces[index], limit);

        for (int index = 0; index < faces.Length; index++)
        {
            Rect face = faces[index];
            Scalar color = new(255, 155, 66);
            if (useModel)
                color = results[index].IsKnown ? new Scalar(130, 230, 62) : new Scalar(95, 112, 255);

            Cv2.Rectangle(image, face, color, 3);
            var position = new OpenCvSharp.Point(face.X + 4, face.Y + 20);
            Cv2.PutText(image, (index + 1).ToString(CultureInfo.InvariantCulture), position,
                HersheyFonts.HersheySimplex, 0.65, Scalar.Black, 4, LineTypes.AntiAlias);
            Cv2.PutText(image, (index + 1).ToString(CultureInfo.InvariantCulture), position,
                HersheyFonts.HersheySimplex, 0.65, color, 2, LineTypes.AntiAlias);
        }

        return new ProcessedImage(BitmapConverter.ToBitmap(image), faces.Length, results);
    }

    private void ShowProcessedImage(ProcessedImage result)
    {
        ReplacePreview(result.Bitmap);
        faceCount.Text = $"Tespit edilen yüz   {result.FaceCount}";
        predictions.BeginUpdate();
        try
        {
            predictions.Items.Clear();
            if (result.FaceCount == 0)
                predictions.Items.Add("Yüz bulunamadı");
            else if (result.Predictions.Length == 0)
                predictions.Items.Add("Yalnızca yüz tespiti yapıldı.");

            for (int index = 0; index < result.Predictions.Length; index++)
            {
                FacePrediction item = result.Predictions[index];
                string distance = item.Distance?.ToString("F2") ?? "—";
                predictions.Items.Add($"{index + 1}. {item.Label}   |   {distance}");
            }
        }
        finally
        {
            predictions.EndUpdate();
        }
    }

    private void SetRecognitionStatus(ProcessedImage result, string source)
    {
        if (result.FaceCount == 0)
            SetStatus($"{source}: Yüz bulunamadı.", Red);
        else if (result.Predictions.Length == 0)
            SetStatus($"{source}: Yüz tespiti etkin.", Green);
        else if (result.Predictions.Any(item => !item.IsKnown))
            SetStatus($"{source}: En az bir yüz bilinmiyor.", Red);
        else
            SetStatus($"{source}: Yüz tanıma sonucu hazır.", Green);
    }

    private void ClearPreview()
    {
        ReplacePreview(null);
        faceCount.Text = "Tespit edilen yüz   0";
        predictions.Items.Clear();
    }

    private void ReplacePreview(Bitmap? bitmap)
    {
        Image? previous = preview.Image;
        preview.Image = bitmap;
        previous?.Dispose();
    }

    private void SetStatus(string message, Color? color = null)
    {
        status.Text = message;
        status.ForeColor = color ?? Muted;
    }

    private static string DescribeError(Exception error)
    {
        for (Exception? cause = error; cause is not null; cause = cause.InnerException)
        {
            if (cause is DllNotFoundException or BadImageFormatException or EntryPointNotFoundException)
            {
                return "OpenCV yerel DLL'leri yüklenemedi. Windows x64, NuGet çıktısını ve Visual C++ x64 çalışma zamanını kontrol edin.";
            }
        }

        return error is OpenCVException ? $"OpenCV görüntü işleme hatası: {error.Message}" : error.Message;
    }

    private void RequestCameraStop()
    {
        if (cameraCancellation is not { IsCancellationRequested: false } cancellation)
            return;

        cancellation.Cancel();
        SetStatus("Kamera kapatılıyor…");
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool idle = !working && cameraCancellation is null && !closingRequested;
        selectPhoto.Enabled = idle;
        detectFaces.Enabled = idle && photoPath is not null;
        recognizeFaces.Enabled = idle && photoPath is not null;
        selectFolder.Enabled = idle;
        trainModel.Enabled = idle && trainingFolder is not null;
        startCamera.Enabled = idle;
        stopCamera.Enabled = !closingRequested && cameraCancellation is { IsCancellationRequested: false };
        threshold.Enabled = !working && !closingRequested;
    }

    private void FinishOperation()
    {
        UpdateButtons();
        if (closingRequested && !working && cameraCancellation is null)
            BeginInvoke((Action)Close);
    }

    // Form, çalışan işlemin kaynaklara erişimi bittikten sonra kapanır.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!working && cameraCancellation is null)
            return;

        e.Cancel = true;
        closingRequested = true;
        RequestCameraStop();
        UpdateButtons();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ReplacePreview(null);
            camera.Dispose();
            recognizer.Dispose();
            detector.Dispose();
        }
        base.Dispose(disposing);
    }

    private sealed record ProcessedImage(Bitmap Bitmap, int FaceCount, FacePrediction[] Predictions);
}
