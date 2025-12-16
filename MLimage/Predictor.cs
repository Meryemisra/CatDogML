using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.ML;

public class Predictor
{
    static MLContext mlContext = new MLContext();
    static ITransformer model = mlContext.Model.Load("model.zip", out _);

    public static string Predict(string imagePath)
    {
        var engine =
            mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);

        var result = engine.Predict(new ImageData
        {
            ImagePath = imagePath
        });

        return result.PredictedLabel;
    }
}
