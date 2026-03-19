using System.Text.Json;

namespace CitizenRegistryApi.Services
{
    public class ExternalObjectService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ExternalObjectService> _logger;
        private readonly IConfiguration _configuration;

        public ExternalObjectService(
            HttpClient httpClient,
            ILogger<ExternalObjectService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<string> GetRandomObjectNameAsync()
        {
            var url = _configuration["ExternalApi:Url"];

            _logger.LogInformation("External API request executed");

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            var names = new List<string>();

            foreach (var item in document.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("name", out var nameProperty))
                {
                    var name = nameProperty.GetString();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        names.Add(name);
                    }
                }
            }

            if (names.Count == 0)
                return "Unknown Asset";

            var random = new Random();
            return names[random.Next(names.Count)];
        }
    }
}