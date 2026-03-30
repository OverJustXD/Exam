using Exams.Services;
using Microsoft.Extensions.ML;
using Microsoft.OpenApi.Models;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add PredictionEnginePool with MLModel
builder.Services.AddPredictionEnginePool<MLModel1.ModelInput, MLModel1.ModelOutput>()
       .FromFile("MLModel1.mlnet");

// Optional service
builder.Services.AddSingleton<PredictionService>();

// Application Insights
builder.Services.AddApplicationInsightsTelemetry();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Description = "Docs for my API", Version = "v1" });
});

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1"));
}

app.UseHttpsRedirection();

// Prediction endpoint
app.MapPost("/predict",
    (MLModel1.ModelInput input, PredictionEnginePool<MLModel1.ModelInput, MLModel1.ModelOutput> pool) =>
    {
        var result = pool.Predict(input);
        return Results.Ok(result);
    });

app.Run();