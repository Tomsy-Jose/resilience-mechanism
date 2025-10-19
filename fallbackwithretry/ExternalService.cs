using Microsoft.Extensions.Caching.Memory;
using Polly.Registry;

namespace fallbackwithretry
{
    public class ExternalService: IExternalService
    {
        private readonly IMemoryCache _cache;
        private readonly HttpClient _httpClient;

        public ExternalService(IMemoryCache cache)
        {
            _httpClient = new HttpClient();
            _cache =cache;
        }
        public async Task<string> GetMessageAsync()
        {
            var cacheKey = "external";
            // Get the configured pipeline
            var pipeline = ResiliencePipelineFactory.Create(_cache, cacheKey);

            // Call sample external API
            var response = await pipeline.ExecuteAsync(async ct =>
            {
                var res = await _httpClient.GetAsync("http://localhost:5071/api/TestRetry", ct);
                //if (!res.IsSuccessStatusCode)
                //{
                //    throw new HttpRequestException($"API call failed with status code {res.StatusCode}");
                //}
                return res;
            });

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                _cache.Set(cacheKey, response, TimeSpan.FromMinutes(10));
                return json;
            }

            return await response.Content.ReadAsStringAsync();
        }
    }

    public interface IExternalService
    {
        Task<string> GetMessageAsync();
    }
}
