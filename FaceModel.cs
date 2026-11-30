using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition;

internal sealed class FaceModel : IDisposable
{
    private readonly CascadeClassifier detector;
    private readonly LBPHFaceRecognizer classifier;
    private readonly List<(string Label, Mat Image)> samples = [];
    private string[] labels = [];

    public FaceModel(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Yüz modeli bulunamadı.", path);
        detector = new CascadeClassifier(path);
        if (detector.Empty())
        {
            detector.Dispose();
            throw new InvalidDataException("Yüz modeli yüklenemedi.");
        }
        try { classifier = LBPHFaceRecognizer.Create(threshold: 75); }
        catch { detector.Dispose(); throw; }
    }

    public Mat Prepare(Mat frame)
    {
        var gray = new Mat();
        try
        {
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);
            return gray;
        }
        catch
        {
            gray.Dispose();
            throw;
        }
    }

    public Rect[] Detect(Mat gray) => detector.DetectMultiScale(gray, 1.1, 5, minSize: new OpenCvSharp.Size(65, 65));

    public (int Classes, int Samples) AddSample(string label, Mat gray, Rect face)
    {
        using var sample = Normalize(gray, face);
        var nextLabels = samples.Select(item => item.Label).Append(label).Distinct().ToArray();
        if (nextLabels.Length >= 2)
            classifier.Train(samples.Select(item => item.Image).Append(sample),
                samples.Select(item => Array.IndexOf(nextLabels, item.Label)).Append(Array.IndexOf(nextLabels, label)));
        samples.Add((label, sample.Clone()));
        labels = nextLabels;
        return (labels.Length, samples.Count);
    }

    public (string Label, double? Distance) Predict(Mat gray, Rect face)
    {
        if (labels.Length < 2) return ("Yüz", null);
        using var sample = Normalize(gray, face);
        classifier.Predict(sample, out int id, out double distance);
        return id >= 0 ? (labels[id], distance) : ("Bilinmiyor", null);
    }

    private static Mat Normalize(Mat gray, Rect face)
    {
        using var region = new Mat(gray, face);
        var normalized = new Mat();
        Cv2.Resize(region, normalized, new OpenCvSharp.Size(100, 100));
        return normalized;
    }

    public void Dispose()
    {
        detector.Dispose();
        classifier.Dispose();
        foreach (var sample in samples) sample.Image.Dispose();
    }
}


