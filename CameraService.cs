using OpenCvSharp;

namespace FaceLab;

internal sealed class CameraService : IDisposable
{
    private VideoCapture? capture;

    // Windows'un varsayılan kamerası OpenCV'de 0 numaralı aygıttır.
    public void Start()
    {
        if (capture is not null)
            throw new InvalidOperationException("Kamera zaten açık.");

        const string cameraError =
            "Kamera açılamadı. Kamera bağlantısını, Windows kamera iznini ve kamerayı kullanan diğer uygulamaları kontrol edin.";
        var device = new VideoCapture();
        try
        {
            if (!device.Open(0) || !device.IsOpened())
                throw new InvalidOperationException(cameraError);

            capture = device;
        }
        catch (OpenCVException ex)
        {
            device.Dispose();
            throw new InvalidOperationException(cameraError, ex);
        }
        catch
        {
            device.Dispose();
            throw;
        }
    }

    public bool TryRead(Mat frame)
    {
        return capture is not null && capture.Read(frame) && !frame.Empty();
    }

    // Bir sonraki başlatmadan önce aygıtın yerel kaynağını bırakır.
    public void Stop()
    {
        capture?.Dispose();
        capture = null;
    }

    public void Dispose() => Stop();
}
