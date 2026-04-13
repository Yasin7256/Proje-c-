using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace EtkinlikBiletSatisSitesi.Services
{
    /// <summary>
    /// Görsel işlemlerini yöneten servis sınıfı.
    /// Unsplash API kullanarak görselleri indirir ve yönetir.
    /// </summary>
    public class ImageService
    {
        private readonly HttpClient _httpClient;
        private readonly string _unsplashAccessKey;
        private readonly IWebHostEnvironment _environment;

        public ImageService(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _httpClient = new HttpClient();
            _unsplashAccessKey = configuration["UnsplashAccessKey"] ?? throw new ArgumentNullException(nameof(configuration), "Unsplash API anahtarı bulunamadı");
            _environment = environment;
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Client-ID {_unsplashAccessKey}");
        }

        /// <summary>
        /// Belirtilen arama terimine göre Unsplash'dan görsel indirir
        /// </summary>
        public async Task<string?> DownloadEventImage(string eventName, string category)
        {
            try
            {
                var searchTerm = $"{eventName} {category}";
                var response = await _httpClient.GetAsync($"https://api.unsplash.com/search/photos?query={Uri.EscapeDataString(searchTerm)}&per_page=1");
                
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var searchResult = JsonSerializer.Deserialize<UnsplashSearchResult>(jsonString);

                if (searchResult?.Results?.FirstOrDefault()?.Urls?.Regular != null)
                {
                    return searchResult.Results.First().Urls.Regular;
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Unsplash API yanıtını deserialize etmek için kullanılan sınıflar
    /// </summary>
    public class UnsplashSearchResult
    {
        public List<UnsplashPhoto> Results { get; set; } = new();
    }

    public class UnsplashPhoto
    {
        public UnsplashUrls Urls { get; set; } = new();
    }

    public class UnsplashUrls
    {
        public string Regular { get; set; } = string.Empty;
    }
} 