using MLSampleApp_Console;

PredictiveModel.ModelInput predictiveModel = new()
{
    UDI = 2F,
    Product_ID = @"L47181",
    Air_temperature = 298.2F,
    Process_temperature = 308.7F,
    Rotational_speed = 1408F,
    Torque = 46.3F,
};

//Passing input values into Prdeictive Model
var scoresWithLabel = PredictiveModel.PredictAllLabels(predictiveModel);

Console.WriteLine($"{"Class",-40}{"Score",-20}");
Console.WriteLine($"{"-----",-40}{"-----",-20}");

foreach (var score in scoresWithLabel)
{
    Console.WriteLine($"{score.Key,-40}{score.Value,-20}");
}

var scores = PredictiveModel.Predict(predictiveModel);

Console.WriteLine("Single Prediction Result");
Console.WriteLine($"UDI: {scores.UDI}");
Console.WriteLine($"Product_ID: {scores.Product_ID}");
Console.WriteLine($"Air_temperature: {scores.Air_temperature}");
Console.WriteLine($"Process_temperature: {scores.Process_temperature}");
Console.WriteLine($"Rotational_speed: {scores.Rotational_speed}");
Console.WriteLine($"Torque: {scores.Torque}");
Console.WriteLine($"Tool_wear: {scores.Tool_wear}");
Console.WriteLine($"Machine_failure: {scores.Machine_failure}");



Console.WriteLine("=============== End of process, hit any key to finish ===============");
Console.ReadKey();




