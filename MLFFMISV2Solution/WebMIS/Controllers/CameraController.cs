using Microsoft.AspNetCore.Mvc;
using OpenCvSharp;
using System.Text;

namespace WebApplication3.Controllers;

[ApiController]
[Route("camera")]
public class CameraController : ControllerBase
{
    private static VideoCapture? _capture;
    private static readonly object _lock = new();

    // ⚠️ Try substream first for stability
    private const string RtspUrl =
       // "rtsp://admin:Admin@123@192.168.10.11:554/cam/realmonitor?channel=1&subtype=1";
       "rtsp://root:lediscet%40123@192.168.2.238:554/live1s1.sdp";

    private static int _badFrames = 0;

    [HttpGet("stream")]
    public async Task Stream()
    {
        Response.Headers["Cache-Control"] = "no-cache";
        Response.ContentType = "multipart/x-mixed-replace; boundary=frame";

        EnsureCamera();

        if (_capture == null || !_capture.IsOpened())
            return;

        using var raw = new Mat();

        while (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            bool ok;

            lock (_lock)
                ok = _capture.Read(raw);

            if (!ok || raw.Empty())
            {
                await Task.Delay(25);
                continue;
            }

            using var bgr = NormalizeFrame(raw);

            if (bgr.Empty())
                continue;

            // Detect corrupted gray frames
            var mean = Cv2.Mean(bgr);

            if (mean.Val0 < 15 && mean.Val1 < 15 && mean.Val2 < 15)
            {
                _badFrames++;

                if (_badFrames >= 5)
                {
                    ResetCamera();
                    await Task.Delay(800);
                    EnsureCamera();
                }

                continue;
            }

            _badFrames = 0;

            Cv2.ImEncode(".jpg", bgr, out byte[] jpg);

            var header = Encoding.ASCII.GetBytes(
                "--frame\r\nContent-Type: image/jpeg\r\n\r\n");

            await Response.Body.WriteAsync(header);
            await Response.Body.WriteAsync(jpg);
            await Response.Body.WriteAsync(
                Encoding.ASCII.GetBytes("\r\n"));

            await Response.Body.FlushAsync();

            await Task.Delay(45); // ~22 FPS
        }
    }

    // ------------------- helpers --------------------

    private static void EnsureCamera()
    {
        lock (_lock)
        {
            if (_capture != null && _capture.IsOpened())
                return;

            try
            {
                _capture?.Release();
                _capture?.Dispose();
            }
            catch { }

            _capture = new VideoCapture();

            // Try GStreamer backend first (if OpenCV build supports it)
            if (!_capture.Open(RtspUrl, VideoCaptureAPIs.GSTREAMER))
            {
                // fallback to FFmpeg backend shipped inside OpenCvSharp
                _capture.Open(RtspUrl, VideoCaptureAPIs.FFMPEG);
            }
        }
    }

    private static void ResetCamera()
    {
        lock (_lock)
        {
            try
            {
                _capture?.Release();
                _capture?.Dispose();
            }
            catch { }

            _capture = null;
        }
    }

    private static Mat NormalizeFrame(Mat src)
    {
        var dst = new Mat();

        try
        {
            if (src.Channels() == 3)
                src.CopyTo(dst);
            else if (src.Channels() == 4)
                Cv2.CvtColor(src, dst, ColorConversionCodes.BGRA2BGR);
            else if (src.Channels() == 1)
                Cv2.CvtColor(src, dst, ColorConversionCodes.GRAY2BGR);
            else
                src.CopyTo(dst);
        }
        catch
        {
            dst.Dispose();
            return new Mat();
        }

        return dst;
    }
}