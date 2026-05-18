using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

public class YoloInterfaceService
{
    private readonly InferenceSession _session;
    private const int ImageSize = 800; // Твій розмір для YOLO

    // Список класів точно за твоїм data.yaml
    private readonly string[] _labels = new[]
    {
        "Ka27", "Ka52", "Lancet", "Mi24", "Mi26", "Mi28", "Mi8",
        "Mig29", "Mig31", "Molnia", "Orlan", "Shahed 136",
        "Su24", "Su25", "Su34", "Su57", "TB2", "Tu160", "Tu22M", "Tu95", "Zala"
    };

    public YoloInterfaceService(string modelPath)
    {
        _session = new InferenceSession(modelPath);
    }

    public string Predict(Stream imageStream)
{
    using var image = Image.Load<Rgb24>(imageStream);
    image.Mutate(x => x.Resize(new ResizeOptions { Size = new Size(ImageSize, ImageSize), Mode = ResizeMode.Pad }));

    var tensor = new DenseTensor<float>(new[] { 1, 3, ImageSize, ImageSize });
    image.ProcessPixelRows(accessor =>
    {
        for (int y = 0; y < accessor.Height; y++)
        {
            var row = accessor.GetRowSpan(y);
            for (int x = 0; x < accessor.Width; x++)
            {
                tensor[0, 0, y, x] = row[x].R / 255.0f;
                tensor[0, 1, y, x] = row[x].G / 255.0f;
                tensor[0, 2, y, x] = row[x].B / 255.0f;
            }
        }
    });

    var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("images", tensor) };
    using var results = _session.Run(inputs);
    var output = results.First().AsTensor<float>();

    // ПАРАМЕТРИ МОДЕЛІ
    int numClasses = 21;    // Кількість класів літаків
    int numStruct = 25;     // 4 координати + 21 клас
    int numAnchors = 13125; // Кількість прогнозів

    float bestScore = 0;
    int bestClassId = -1;

    // Проходимо по всіх 13125 прогнозах
    for (int i = 0; i < numAnchors; i++)
    {
        // У YOLOv8 класи починаються після 4-ї координати (індекси 4-24)
        for (int c = 0; c < numClasses; c++)
        {
            // Формула доступу до даних у тривимірному тензорі [1, 25, 13125]
            float score = output[0, 4 + c, i]; 

            if (score > bestScore)
            {
                bestScore = score;
                bestClassId = c;
            }
        }
    }

    // Якщо впевненість вища за 40%, повертаємо назву
    if (bestClassId != -1 && bestScore > 0.4f)
    {
        Console.WriteLine($"Розпізнано: {_labels[bestClassId]} (Впевненість: {bestScore:P2})");
        return _labels[bestClassId];
    }

    return "Unknown";
}
}