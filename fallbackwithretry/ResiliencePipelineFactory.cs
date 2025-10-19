using Microsoft.Extensions.Caching.Memory;
using Polly;
using Polly.Fallback;
using Polly.Retry;
using System.Net.Http;

public static class ResiliencePipelineFactory
{
    public static ResiliencePipeline<HttpResponseMessage> Create(IMemoryCache cache, string cacheKey)
    {
        var builder = new ResiliencePipelineBuilder<HttpResponseMessage>();

        // 1️⃣ Retry strategy
        builder.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
        {
            ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                .Handle<HttpRequestException>()
                .HandleResult(r => !r.IsSuccessStatusCode),
            Delay = TimeSpan.FromSeconds(2),
            MaxRetryAttempts = 2,
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true
        });

        // 2️⃣ Fallback strategy
        builder.AddFallback(new FallbackStrategyOptions<HttpResponseMessage>
        {
            ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                .Handle<HttpRequestException>()
                .HandleResult(r => !r.IsSuccessStatusCode),

            FallbackAction = async args =>
            {
                if (cache.TryGetValue(cacheKey, out HttpResponseMessage cachedResponse))
                {
                    Console.WriteLine("✅ Using cached fallback response");
                    return Outcome.FromResult(cachedResponse);
                }

                Console.WriteLine("⚠️ No cached data available for fallback");
                var fallbackResponse = new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent("{\"error\":\"No cached data available\"}")
                };

                return Outcome.FromResult(fallbackResponse);
            }
        });

        // 3️⃣ Build pipeline (both strategies inside)
        return builder.Build();
    }
}
