using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition;

internal sealed class MainForm : Form
{
    private readonly PictureBox picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(28, 37, 50) };
    private readonly TextBox label = new() { Width = 118, MaxLength = 32, PlaceholderText = "Örnek etiketi" };
    private readonly Label status = new() { Dock = DockStyle.Top, Height = 31, Text = "Bir görüntü seçin veya kamerayı başlatın." };
    private readonly Label result = new() { Dock = DockStyle.Bottom, Height = 32, Text = "Algılama sonucu burada görünür.", TextAlign = ContentAlignment.BottomLeft };
    private readonly Button cameraStart = new() { Text = "Kamera Başlat", AutoSize = true };
    private readonly Button cameraStop = new() { Text = "Durdur", AutoSize = true, Enabled = false };
    private readonly Button add = new() { Text = "Örnek Ekle", AutoSize = true, Enabled = false };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 75 };
    private FaceModel? model;
    private VideoCapture? camera;
    private Mat? current;

    public MainForm()
    {
        Text = "Yerel Yüz Laboratuvarı";
        ClientSize = new System.Drawing.Size(780, 530);
        MinimumSize = new System.Drawing.Size(675, 440);
        Font = new Font("Segoe UI", 10);
        Padding = new Padding(16);
        var heading = new Label { Dock = DockStyle.Top, Height = 48, Text = "Yerel Yüz Laboratuvarı", Font = new Font("Segoe UI", 20, FontStyle.Bold) };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 41 };
        var open = new Button { Text = "Görüntü Seç", AutoSize = true };
        bar.Controls.AddRange([open, cameraStart, cameraStop, label, add]);
        Controls.AddRange([picture, result, status, bar, heading]);
        open.Click += (_, _) => ChooseImage();
        cameraStart.Click += (_, _) => StartCamera();
        cameraStop.Click += (_, _) => { StopCamera(); status.Text = "Kamera durduruldu."; };
        add.Click += (_, _) => AddSample();
        timer.Tick += (_, _) => ReadCamera();
        FormClosed += (_, _) =>
        {
            StopCamera();
            timer.Dispose();
            model?.Dispose();
            current?.Dispose();
            picture.Image?.Dispose();
        };
    }

    private FaceModel Model => model ??= new FaceModel(Path.Combine(AppContext.BaseDirectory,
        "models", "haarcascade_frontalface_default.xml"));

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Görüntüler|*.jpg;*.jpeg;*.png;*.bmp" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        LoadImage(dialog.FileName);
    }

    private void LoadImage(string path)
    {
        StopCamera();
        try
        {
            using var image = Cv2.ImDecode(File.ReadAllBytes(path), ImreadModes.Color);
            if (image.Empty()) throw new InvalidDataException("Görüntü dosyası okunamadı.");
            ShowFrame(image);
            status.Text = "Dosyadan yüklenen görüntü";
        }
        catch (Exception ex) { Report($"Görüntü açılamadı · {ex.Message}"); }
    }

    private void StartCamera()
    {
        try
        {
            _ = Model;
            camera = new VideoCapture(0);
            if (!camera.IsOpened()) throw new IOException("Kamerayı ve Windows izinlerini kontrol edin.");
            cameraStart.Enabled = false;
            cameraStop.Enabled = true;
            status.Text = "Kamera açık";
            timer.Start();
        }
        catch (Exception ex) { Report($"Kamera açılamadı · {ex.Message}"); }
    }

    private void ReadCamera()
    {
        try
        {
            using var frame = new Mat();
            if (camera is null || !camera.Read(frame) || frame.Empty())
                throw new IOException("Kameradan görüntü alınamadı.");
            ShowFrame(frame);
        }
        catch (Exception ex) { Report(ex.Message); }
    }

    private void ShowFrame(Mat frame)
    {
        using var gray = Model.Prepare(frame);
        var faces = Model.Detect(gray);
        using var marked = frame.Clone();
        var predictions = new List<string>();
        foreach (var face in faces)
        {
            var (name, distance) = Model.Predict(gray, face);
            Cv2.Rectangle(marked, face, new Scalar(67, 221, 133), 3);
            predictions.Add(distance is double score ? $"{name} (uzaklık {score:F1})" : name);
        }
        var display = BitmapConverter.ToBitmap(marked);
        var previous = picture.Image;
        picture.Image = display;
        previous?.Dispose();
        current?.Dispose();
        current = frame.Clone();
        add.Enabled = faces.Length == 1;
        result.Text = faces.Length == 0 ? "Yüz bulunamadı." : $"{faces.Length} yüz · {string.Join(" | ", predictions)}";
    }

    private void AddSample()
    {
        string name = label.Text.Trim();
        if (name.Length == 0)
        {
            status.Text = "Örnek için bir etiket girin.";
            return;
        }
        if (current is null) return;
        using var frame = current.Clone();
        try
        {
            using var gray = Model.Prepare(frame);
            var faces = Model.Detect(gray);
            if (faces.Length != 1)
            {
                status.Text = "Örnek eklemek için görüntüde tek yüz olmalı.";
                return;
            }
            var (classes, samples) = Model.AddSample(name, gray, faces[0]);
            ShowFrame(frame);
            status.Text = $"{samples} örnek · {classes} etiket" +
                (classes < 2 ? " · Tanıma için ikinci bir etiket ekleyin." : "");
        }
        catch (Exception ex) { status.Text = $"Örnek eklenemedi · {ex.Message}"; }
    }

    private void Report(string message)
    {
        StopCamera();
        status.Text = message;
    }

    private void StopCamera()
    {
        timer.Stop();
        camera?.Dispose();
        camera = null;
        cameraStart.Enabled = true;
        cameraStop.Enabled = false;
    }
}
