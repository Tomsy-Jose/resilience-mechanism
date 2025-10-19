using Microsoft.AspNetCore.Http.HttpResults;
using Polly.Registry;

namespace retry
{
    public interface IService
    {
        Task<string> GetMessageAsync();
    }
    public class Service : IService
    {
        private readonly HttpClient _httpClient;
        private readonly ResiliencePipelineProvider<string> _resiliencePipelineProvider;

        public Service(ResiliencePipelineProvider<string> resiliencePipelineProvider)
        {
            _httpClient = new HttpClient();
            _resiliencePipelineProvider = resiliencePipelineProvider;
        }
      
        public async Task<string> GetMessageAsync()
        {
            // Get the configured pipeline
            var pipeline = _resiliencePipelineProvider.GetPipeline("default");

            // Call sample external API
            var response = await pipeline.ExecuteAsync(async ct =>
            {
                var res = await _httpClient.GetAsync("http://localhost:5071/api/TestRetry", ct);
                if (!res.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API call failed with status code {res.StatusCode}");
                }
                return res;
            });

            return await response.Content.ReadAsStringAsync();
        }
    }

   
}
