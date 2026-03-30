namespace Exams.Services
{
    public class PredictionService
    {
        public MLModel1.ModelOutput Predict(string text)
        {
            var input = new MLModel1.ModelInput
            {
                Text = text
            };

            var result = MLModel1.Predict(input);
            return result;
        }
    }
}
