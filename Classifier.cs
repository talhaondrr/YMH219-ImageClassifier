using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ShapeClassifier;

public sealed class Sample
{
    public string Label { get; set; } = "";
    [VectorType(1024)]
    public float[] Features { get; set; } = new float[1024];
}

public sealed class Prediction
{
    [ColumnName("PredictedLabel")]
    public string Label { get; set; } = "";
    public float[] Score { get; set; } = [];
}

internal sealed class Classifier
{
    public static readonly string[] Labels = ["Daire", "Kare", "Üçgen"];
    private readonly MLContext ml = new(seed: 42);
    private PredictionEngine<Sample, Prediction>? engine;

    public bool Ready => engine != null;

    public void Load(string path)
    {
        var model = ml.Model.Load(path, out _);
        var replacement = ml.Model.CreatePredictionEngine<Sample, Prediction>(model);
        engine?.Dispose();
        engine = replacement;
    }

    public Prediction Predict(Image image) =>
        (engine ?? throw new InvalidOperationException("Önce modeli eğitin.")).Predict(Extract(image));

    public string Train(string dataset, string modelPath)
    {
        var training = new List<Sample>();
        var testing = new List<Sample>();
        foreach (string label in Labels)
        {
            string[] paths = Directory.GetFiles(Path.Combine(dataset, label), "*.png");
            if (paths.Length < 10)
                throw new InvalidOperationException($"{label} için en az 10 PNG gerekli.");
            var random = new Random(42);
            random.Shuffle(paths);
            int testSize = paths.Length / 5;
            for (int index = 0; index < paths.Length; index++)
            {
                using var image = Image.FromFile(paths[index]);
                Sample sample = Extract(image);
                sample.Label = label;
                (index < testSize ? testing : training).Add(sample);
            }
        }

        IDataView trainData = ml.Data.LoadFromEnumerable(training);
        var pipeline = ml.Transforms.Conversion.MapValueToKey("Label")
            .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy(new Microsoft.ML.Trainers.SdcaMaximumEntropyMulticlassTrainer.Options { NumberOfThreads = 1, MaximumNumberOfIterations = 50 }))
            .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
        var model = pipeline.Fit(trainData);
        var metrics = ml.MulticlassClassification.Evaluate(
            model.Transform(ml.Data.LoadFromEnumerable(testing)));
        string temporaryPath = modelPath + ".tmp";
        ml.Model.Save(model, trainData.Schema, temporaryPath);
        File.Move(temporaryPath, modelPath, overwrite: true);
        return $"Eğitim: {training.Count}   •   Test: {testing.Count}   •   Doğruluk: {metrics.MicroAccuracy:P1}";
    }

    private static Sample Extract(Image image)
    {
        const int size = 32;
        using var bitmap = new Bitmap(size, size);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.White);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            double scale = Math.Min((double)size / image.Width, (double)size / image.Height);
            int width = Math.Max(1, (int)Math.Round(image.Width * scale));
            int height = Math.Max(1, (int)Math.Round(image.Height * scale));
            graphics.DrawImage(image, (size - width) / 2, (size - height) / 2, width, height);
        }

        var sample = new Sample();
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Color pixel = bitmap.GetPixel(x, y);
            sample.Features[y * size + x] = 1 - (0.299f * pixel.R + 0.587f * pixel.G + 0.114f * pixel.B) / 255;
        }
        return sample;
    }

    public static void GenerateDataset(string directory)
    {
        var random = new Random(151);
        foreach (string label in Labels)
        {
            string folder = Path.Combine(directory, label);
            Directory.CreateDirectory(folder);
            for (int index = 0; index < 100; index++)
            {
                using var bitmap = new Bitmap(128, 128);
                using var graphics = Graphics.FromImage(bitmap);
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int shade = random.Next(10, 90);
                using var brush = new SolidBrush(Color.FromArgb(shade, shade, shade));
                graphics.TranslateTransform(random.Next(57, 72), random.Next(57, 72));
                graphics.RotateTransform(random.Next(-16, 17));
                int radius = random.Next(33, 48);
                switch (label)
                {
                    case "Daire":
                        graphics.FillEllipse(brush, -radius, -radius, 2 * radius, 2 * radius);
                        break;
                    case "Kare":
                        graphics.FillRectangle(brush, -radius, -radius, 2 * radius, 2 * radius);
                        break;
                    case "Üçgen":
                        graphics.FillPolygon(brush, new Point[] { new(0, -radius), new(radius, radius), new(-radius, radius) });
                        break;
                }
                bitmap.Save(Path.Combine(folder, $"{index:000}.png"), ImageFormat.Png);
            }
        }
    }
}


