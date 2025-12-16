using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.ML;
using Microsoft.ML.Vision;

public class ModelTrainer
{
    public static string ModelPath = "model.zip";

    public static void Train(string imageFolder)
    {
        var mlContext = new MLContext();

        var images = Directory.GetDirectories(imageFolder)
            .SelectMany(dir => Directory.GetFiles(dir)
            .Select(file => new ImageData
            {
                ImagePath = file,
                Label = Path.GetFileName(dir)
            }));

        var data = mlContext.Data.LoadFromEnumerable(images);

        var pipeline = mlContext.Transforms.LoadRawImageBytes(
                outputColumnName: "Image",
                imageFolder: "",
                inputColumnName: nameof(ImageData.ImagePath))
            .Append(mlContext.Transforms.Conversion.MapValueToKey("Label"))
            .Append(mlContext.MulticlassClassification.Trainers
                .ImageClassification(new ImageClassificationTrainer.Options
                {
                    FeatureColumnName = "Image",
                    LabelColumnName = "Label",
                    Arch = ImageClassificationTrainer.Architecture.ResnetV2101,
                    Epoch = 20
                }))
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        var model = pipeline.Fit(data);
        mlContext.Model.Save(model, data.Schema, ModelPath);
    }
}

