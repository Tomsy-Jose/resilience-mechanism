using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Resilience;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.Retry;
using System.Net.Http;
using retry;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Define a retry + timeout resilience pipeline

builder.Services.AddResiliencePipelineRegistry<string>();
builder.Services.AddResiliencePipeline("default", pipeline =>
{
    pipeline.AddRetry(new Polly.Retry.RetryStrategyOptions
    {
        ShouldHandle = new PredicateBuilder().Handle<Exception>(),
        Delay = TimeSpan.FromSeconds(2),
        MaxRetryAttempts = 4,
        BackoffType = DelayBackoffType.Constant,
        UseJitter = true,
        OnRetry = args =>
        {
            Console.WriteLine($"Retry attempt {args.AttemptNumber} after {args.Duration} due to {args.Outcome.Exception?.Message}");
            return ValueTask.CompletedTask;
        }
    })
    .AddTimeout(TimeSpan.FromSeconds(30));
});



// Example custom service
builder.Services.AddScoped<IService, Service>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
