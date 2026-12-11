using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;

namespace WebPresDB.Services
{


    public sealed class GeocodingService
    {
        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;

        public GeocodingService(HttpClient http, IMemoryCache cache)
        {
            _http = http;
            _cache = cache;
        }

        public async Task<(double Lat, double Lng)?> GeocodeAddressAsync(string fullAddress)
        {
            var cacheKey = $"geocode:{fullAddress.Trim().ToUpperInvariant()}";
            if (_cache.TryGetValue(cacheKey, out (double Lat, double Lng)? cached))
            {
                return cached;
            }

            try
            {
                var url = $"https://geocoding.geo.census.gov/geocoder/locations/onelineaddress" +
                          $"?address={Uri.EscapeDataString(fullAddress)}&benchmark=Public_AR_Current&format=json";

                var response = await _http.GetFromJsonAsync<CensusResponse>(url);
                var match = response?.Result?.AddressMatches?.FirstOrDefault();

                if (match is not null)
                {
                    (double Lat, double Lng)? coords = (match.Coordinates.Y, match.Coordinates.X);
                    _cache.Set(cacheKey, coords, TimeSpan.FromHours(24));
                    return coords;
                }
            }
            catch
            {
                // Keep UI resilient if the external geocoder is unreachable
            }

            return null;
        }

        private sealed class CensusResponse { [JsonPropertyName("result")] public CensusResult? Result { get; set; } }
        private sealed class CensusResult { [JsonPropertyName("addressMatches")] public List<AddressMatch>? AddressMatches { get; set; } }
        private sealed class AddressMatch { [JsonPropertyName("coordinates")] public CensusCoordinates Coordinates { get; set; } = new(); }
        private sealed class CensusCoordinates { [JsonPropertyName("x")] public double X { get; set; } [JsonPropertyName("y")] public double Y { get; set; } }
    }
}