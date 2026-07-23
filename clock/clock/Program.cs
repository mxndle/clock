using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.LightGbm;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text;
using static clock.Program;
namespace clock
{
    internal class Program
    {
        const string filePath = @"C:\work\clockFiles";
        static void Main(string[] args)
        {
            //GenerateImages();
            //GenerateData();
            //Learn();
            Test();
        }

        public class MLModelInput
        {
            [LoadColumn(0)]
            [ColumnName("Data")]
            public string Data {  get; set; }
            [LoadColumn(1)]
            [ColumnName("Result")]
            public string Result { get; set;  }
        }

        public class MLModelOutput
        {
            [ColumnName("Data")]
            public float[] Data { get; set; }
            [ColumnName("Result")]
            public uint Result { get; set; }
            [ColumnName("Features")]
            public float[] Features { get; set; }
            [ColumnName("PredictedLabel")]
            public string PredictedLabel { get; set; }
            [ColumnName("Score")]
            public float[] Score { get; set; }
        }

        static void Test()
        {
            var testFile = "9_56_3.png";            
            var mlContext = new MLContext();
            var mlModel = mlContext.Model.Load(Path.Combine(filePath, "model.zip"), out var inputSchema);
            var predictor = mlContext.Model.CreatePredictionEngine<MLModelInput, MLModelOutput>(mlModel);

            var normalFile = ResizeImage(Path.Combine(filePath, "test", testFile), 100, 100);            
            var token = Tokenization(normalFile);

            var result = predictor.Predict(new MLModelInput()
            {
                Data = Tokenization(normalFile)
            });
            Console.WriteLine(result.PredictedLabel);
            var t = result.Score.Select((a, i) => new { a, i }).MaxBy(a => a.a);
            var ttt = result.Data[t.i];

            var labelBuffer = new VBuffer<ReadOnlyMemory<char>>();
            predictor.OutputSchema["Score"].Annotations.GetValue("SlotNames", ref labelBuffer);

            var labels = labelBuffer.DenseValues().Select(l => l.ToString()).ToArray();
            labels
  .ToDictionary(
    l => l,
    l => (decimal)result.Score[Array.IndexOf(labels, l)]
  )
  .OrderByDescending(kv => kv.Value)
  .Take(10).ToList().ForEach(a => Console.WriteLine(a));
        }

        static void Learn()
        {
            var mlContext = new MLContext();
            var loader = mlContext.Data.CreateTextLoader(new TextLoader.Options()
            {
                Columns = [
                    new("Data", DataKind.String, 0),
                    new("Result", DataKind.String, 1)
                    ],
                HasHeader = false,
                Separators = [';']
            });
            var training_data = loader.Load(Path.Combine(filePath, "result.csv"));
            var pipeline = mlContext.Transforms.Text.FeaturizeText(inputColumnName: "Data", outputColumnName: "Data")
                .Append(mlContext.Transforms.Concatenate("Features", new[] { "Data" }))
                .Append(mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "Result", inputColumnName: "Result"))
                .Append(mlContext.MulticlassClassification.Trainers.LightGbm(options: new Microsoft.ML.Trainers.LightGbm.LightGbmMulticlassTrainer.Options()
                {
                    NumberOfLeaves = 4,
                    NumberOfIterations = 4,
                    MinimumExampleCountPerLeaf = 20,
                    LearningRate = 1,
                    LabelColumnName = "Result",
                    FeatureColumnName = "Features",
                    ExampleWeightColumnName = null,                    
                    Booster = new GradientBooster.Options() { SubsampleFraction = 1, FeatureFraction = 1, L1Regularization = 2E-10, L2Regularization = 1 },
                    MaximumBinCountPerFeature = 254
                }))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));
            var trainingPippeline = pipeline
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Result", "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var trainigModel = trainingPippeline.Fit(training_data);            
            mlContext.Model.Save(trainigModel, training_data.Schema, Path.Combine(filePath, "model.zip"));
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Проверка совместимости платформы", Justification = "<Ожидание>")]
        static void GenerateData()
        {
            using (StreamWriter writer = new StreamWriter(Path.Combine(filePath, "result.csv"), false))
            {

                foreach (var file in Directory.EnumerateFiles(filePath, "*.png"))
                {
                    var token = Tokenization(file);
                    writer.Write(token);
                    writer.Write(";");

                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var index = fileName.LastIndexOf("_");
                    var finaleFile = fileName.Substring(0, index);
                    writer.Write(finaleFile);
                    writer.Write(Environment.NewLine);
                    File.Delete(file);
                }
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Проверка совместимости платформы", Justification = "<Ожидание>")]
        static string Tokenization(string fileName)
        {
            using (var image = Bitmap.FromFile(fileName)) {
                using (Bitmap img = new Bitmap(image))
                {
                    var token = Tokenization(img);
                    return token;
                }
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Проверка совместимости платформы", Justification = "<Ожидание>")]
        static string Tokenization(Bitmap img)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < img.Height; i++)
            {
                for (int j = 0; j < img.Width; j++)
                {
                    var color = img.GetPixel(j, i);
                    var avg = (color.R + color.G + color.B) / 3;
                    if (avg > 127)
                    {
                        result.Append(0);
                    }
                    else
                    {
                        result.Append(1);
                    }
                }
            }
            return result.ToString();
        }

        static public Bitmap ResizeImage(string inputPath, int newWidth, int newHeight)
        {
            // Загружаем оригинальное изображение
            using (Image originalImage = Image.FromFile(inputPath))
            {
                // Создаем пустое растровое изображение с новыми размерами
                Bitmap resizedBitmap = new Bitmap(newWidth, newHeight);

                // Устанавливаем разрешение, как у оригинальной картинки
                resizedBitmap.SetResolution(originalImage.HorizontalResolution, originalImage.VerticalResolution);

                // Создаем объект Graphics для рисования
                using (Graphics graphics = Graphics.FromImage(resizedBitmap))
                {
                    // Настройки для предотвращения размытия или искажений
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Очищаем фон и рисуем сжатое изображение
                    graphics.Clear(Color.Transparent);
                    graphics.DrawImage(originalImage, new Rectangle(0, 0, newWidth, newHeight));
                }

                // Сохраняем измененное изображение
                return resizedBitmap;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Проверка совместимости платформы", Justification = "<Ожидание>")]
        static void GenerateImages()
        {
            const int width = 100;
            const int height = 100;
            
                        
            const int centerWeight = (int)(width * 0.03);

            var centerBrush = new SolidBrush(Color.Black);
            
            var hourLengths = new double[] { 0.2, 0.3};
            var minuteLengths = new double[] { 0.3,  0.4, 0.5 };
            var hourWidths = new double[] { 0.01, 0.03 };
            var minuteWidths = new double[] { 0.01, 0.03, 0.05 };
            var circleWeights = new double[] { 0.01, 0.05 };

            var variants = (from hourLength in hourLengths
                from minuteLength in minuteLengths
                from hourWidth in hourWidths
                from minuteWidth in minuteWidths
                from circleWeight in circleWeights
                select new { hourLength, minuteLength, hourWidth, minuteWidth, circleWeight }).ToList();
            variants = variants.Where(a => a.hourLength < a.minuteLength && a.hourWidth >= a.minuteWidth).ToList();

            using (Bitmap bitmap = new Bitmap(width, height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    int centerX = width / 2;
                    int centerY = height / 2;

                    int variantIndex = 0;
                    foreach (var variant in variants)
                    {
                        var (hourLength, minuteLength, hourWidth, minuteWidth, circleWeight) = 
                            (width * variant.hourLength, width * variant.minuteLength, width * variant.hourWidth, width * variant.minuteWidth, width * variant.circleWeight);
                        Pen circlePen = new Pen(Color.Black, (float)circleWeight);
                        Pen hourPen = new Pen(Color.Black, (float)hourWidth);
                        Pen minutePen = new Pen(Color.Black, (float)minuteWidth);

                        for (var hour = 0; hour < 12; hour++)
                        {
                            for (var minute = 0; minute < 60; minute++)
                            {
                                graphics.Clear(Color.White);

                                graphics.DrawEllipse(circlePen, new RectangleF(0, 0, width, height));
                                graphics.FillEllipse(centerBrush, new RectangleF((width / 2) - centerWeight, (height / 2) - centerWeight, centerWeight * 2, centerWeight * 2));

                                double hourAngle = ((hour % 12 + minute / 60.0) * Math.PI / 6) - Math.PI / 2;

                                graphics.DrawLine(hourPen, centerX, centerY,
                                    (float)(centerX + hourLength * Math.Cos(hourAngle)),
                                    (float)(centerY + hourLength * Math.Sin(hourAngle)));

                                double minAngle = (minute * Math.PI / 30) - Math.PI / 2;

                                graphics.DrawLine(minutePen, centerX, centerY,
                                    (float)(centerX + minuteLength * Math.Cos(minAngle)),
                                    (float)(centerY + minuteLength * Math.Sin(minAngle)));

                                bitmap.Save(Path.Combine(filePath, $"{hour}_{minute}_{variantIndex}.png"));
                            }
                        }
                        variantIndex++;
                    }
                }
            }
        }
    }
}
