using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Polly;
using Polly.Retry;

namespace TestFramework.PetStore.Commons.HttpClient
{
    public class BaseHttpClient
    {
        private readonly System.Net.Http.HttpClient _httpClient;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;
        private readonly ILogger<BaseHttpClient>? _logger;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public BaseHttpClient(System.Net.Http.HttpClient httpClient, ILogger<BaseHttpClient>? logger = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
            _retryPolicy = Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()
                .OrResult(x => (int)x.StatusCode >= 500)
                .WaitAndRetryAsync(3, retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (response, timespan, retryCount, context) =>
                    {
                        _logger?.LogWarning("Retry {RetryCount} after {Delay}s due to {Reason}",
                            retryCount,
                            timespan.TotalSeconds,
                            response.Exception?.Message ?? response.Result.StatusCode.ToString());
                    });
        }

        private async Task<HttpResponseMessage> SendRawAsync(Func<Task<HttpResponseMessage>> action)
        {
            var response = await _retryPolicy.ExecuteAsync(action).ConfigureAwait(false);

            var method = response.RequestMessage?.Method?.ToString() ?? "UNKNOWN";
            var requestUri = response.RequestMessage?.RequestUri?.ToString() ?? "UNKNOWN";
            var statusCode = (int)response.StatusCode;

            var responseContent = response.Content is not null
                ? await response.Content.ReadAsStringAsync().ConfigureAwait(false)
                : string.Empty;

            TestContext.Progress.WriteLine(
                $"HTTP {method} {requestUri} -> {statusCode}. Response: {(string.IsNullOrWhiteSpace(responseContent) ? "EMPTY" : responseContent)}");

            return response;
        }

        public async Task<HttpResponseMessage> GetRawAsync(string url) =>
            await SendRawAsync(() => _httpClient.GetAsync(url)).ConfigureAwait(false);

        public async Task<HttpResponseMessage> PostRawAsync(string url, object body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(body, _jsonOptions), Encoding.UTF8, "application/json")
            };
            return await SendRawAsync(() => _httpClient.SendAsync(request)).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DeleteRawAsync(string url, string? apiKey = null)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, url);
            if (!string.IsNullOrEmpty(apiKey))
                request.Headers.Add("api_key", apiKey);
            return await SendRawAsync(() => _httpClient.SendAsync(request)).ConfigureAwait(false);
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var response = await GetRawAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonSerializer.Deserialize<T>(content, _jsonOptions)!;
        }

        public async Task<T> PostAsync<T>(string url, object body)
        {
            var response = await PostRawAsync(url, body).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonSerializer.Deserialize<T>(content, _jsonOptions)!;
        }
    }
}