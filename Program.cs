using System.Drawing.Imaging;

namespace ShapeClassifier;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new MainForm();
        if (args is ["--verify", var outputFolder])
        {
            Directory.CreateDirectory(outputFolder);
            try
            {
                form.Show();
                form.Verify(outputFolder);
            }
            catch (Exception error)
            {
                File.WriteAllText(Path.Combine(outputFolder, "hata.txt"), error.ToString());
                Environment.ExitCode = 1;
            }
            return;
        }
        Application.Run(form);
    }
}

internal sealed class MainForm : Form
{
    private readonly string storage = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-ImageClassifier");
    private readonly Classifier classifier = new();
    private readonly PictureBox preview = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
    private readonly Label result = new() { Text = "Tahmin bekleniyor", AutoSize = true, ForeColor = Color.FromArgb(20, 60, 52) };
    private readonly Label status = new() { AutoSize = true };
    private readonly Button train = new() { Text = "Modeli Eğit" };
    private readonly Button select = new() { Text = "Görüntü Seç" };
    private readonly Button predict = new() { Text = "Tahmin Et", Enabled = false };
    private string ModelPath => Path.Combine(storage, "Model.zip");
    private string DatasetPath => Path.Combine(storage, "VeriSeti");

    public MainForm()
    {
        Text = "Şekil Sınıflandırıcı | ML.NET";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(760, 560);
        MinimumSize = new Size(650, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(239, 244, 241);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 6 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.Controls.Add(new Label { Text = "Şekil Sınıflandırıcı", Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = true });
        layout.Controls.Add(new Label { Text = "Daire, kare ve üçgen • ML.NET", AutoSize = true });
        preview.Dock = DockStyle.Fill;
        layout.Controls.Add(preview);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 7, 0, 0) };
        foreach (Button button in new[] { train, select, predict })
        {
            button.Size = new Size(144, 38);
            actions.Controls.Add(button);
        }
        layout.Controls.Add(actions);
        result.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        layout.Controls.Add(result);
        layout.Controls.Add(status);
        Controls.Add(layout);

        train.Click += async (_, _) => await TrainAsync();
        select.Click += (_, _) => SelectImage();
        predict.Click += (_, _) => ShowPrediction();
        status.Text = "Başlamak için Modeli Eğit düğmesine basın.";
        try
        {
            if (File.Exists(ModelPath))
            {
                classifier.Load(ModelPath);
                status.Text = "Kayıtlı model yüklendi. Bir görüntü seçin.";
            }
        }
        catch (Exception error)
        {
            status.Text = "Model açılamadı. Yeniden eğitin.";
            System.Diagnostics.Debug.WriteLine(error);
        }
    }

    private async Task TrainAsync()
    {
        train.Enabled = select.Enabled = predict.Enabled = false;
        status.Text = "Veri seti hazırlanıyor ve model eğitiliyor…";
        try
        {
            status.Text = await Task.Run(() =>
            {
                Classifier.GenerateDataset(DatasetPath);
                return classifier.Train(DatasetPath, ModelPath);
            });
            classifier.Load(ModelPath);
            result.Text = "Model kullanıma hazır";
        }
        catch (Exception error)
        {
            status.Text = "Eğitim tamamlanamadı.";
            MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            train.Enabled = select.Enabled = true;
            predict.Enabled = classifier.Ready && preview.Image != null;
        }
    }

    private void SelectImage()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = "Görüntüler|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            LoadPreview(dialog.FileName);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, "Görüntü açılamadı. " + error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LoadPreview(string path)
    {
        using var source = Image.FromFile(path);
        var replacement = new Bitmap(source);
        preview.Image?.Dispose();
        preview.Image = replacement;
        result.Text = "Görüntü hazır";
        predict.Enabled = classifier.Ready;
    }

    private void ShowPrediction()
    {
        if (preview.Image == null || !classifier.Ready)
            return;
        try
        {
            Prediction prediction = classifier.Predict(preview.Image);
            result.Text = $"{prediction.Label}   •   Güven {prediction.Score.Max():P1}";
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    internal void Verify(string folder)
    {
        Directory.CreateDirectory(folder);
        string dataset = Path.Combine(folder, "VeriSeti");
        string model = Path.Combine(folder, "Model.zip");
        Classifier.GenerateDataset(dataset);
        status.Text = classifier.Train(dataset, model);
        classifier.Load(model);
        var lines = new List<string> { status.Text };
        foreach (string label in Classifier.Labels)
        {
            LoadPreview(Path.Combine(dataset, label, "043.png"));
            Prediction prediction = classifier.Predict(preview.Image!);
            if (prediction.Label != label)
                throw new InvalidOperationException($"Beklenen {label}, tahmin {prediction.Label}.");
            ShowPrediction();
            lines.Add(result.Text);
            if (label != "Daire")
            {
                PerformLayout();
                Application.DoEvents();
                using var screenshot = new Bitmap(Width, Height);
                DrawToBitmap(screenshot, new Rectangle(Point.Empty, Size));
                string name = label == "Kare" ? "kare.png" : "ucgen.png";
                screenshot.Save(Path.Combine(folder, name), ImageFormat.Png);
            }
        }
        File.WriteAllLines(Path.Combine(folder, "dogrulama.txt"), lines);

    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        preview.Image?.Dispose();
        base.OnFormClosed(e);
    }
}



