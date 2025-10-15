using blockedcountry.model.DTO;
using blockedcountry.Repositries.Interface;
using IPGeolocation.Client;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace blockedcountry.Repositries.Implementation
{
    public class countryServices : ICountryServices
    {
        private readonly ConcurrentDictionary<string, BlockedCountry> blockedList
        = new(StringComparer.OrdinalIgnoreCase);
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly List<BlockedAttempt> blockedAttempts = new();
        private readonly ConcurrentDictionary<string, TemporalBlockedCountry> temporalBlocks = new(StringComparer.OrdinalIgnoreCase);

        public countryServices(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["IPGeolocation:ApiKey"];
        }

        public async Task<bool> Add(string code)
        {
            string countrycode = code.Trim().ToUpper();

            string url = $"https://api.ipgeolocation.io/timezone?apiKey={_apiKey}&location={countrycode}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to contact IPGeolocation API.");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<Response>(json);
            if (result == null || result.Geo == null || string.IsNullOrWhiteSpace(result.Geo.CountryName))
                throw new Exception("Invalid country code.");

            string countryName = result.Geo.CountryName;

            var added = blockedList.TryAdd(countrycode, new BlockedCountry
            {
                Code = countrycode,
                Name = countryName
            });

            if (!added)
                throw new Exception($"Country '{countrycode}' is already blocked.");

            return true;
        }


        public IEnumerable<BlockedCountry> GetBlockedCountries(string? search, int page, int pageSize, out int totalCount)
        {
            var query = blockedList.Values.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(c =>
                    c.Code.ToLower().Contains(search) ||
                    c.Name.ToLower().Contains(search));
            }

            totalCount = query.Count();

            return query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
        public bool Delete(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException("Country code is required.");

            string code = countryCode.Trim().ToUpper();

            bool removed = blockedList.TryRemove(code, out _);

            return removed; 
        }






        public async Task<IPResult> LookupIpAsync(string? ipAddress)
        {
            
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                throw new Exception("IP auto-detection from HttpContext will be handled in Controller.");
            }

            
            if (!System.Net.IPAddress.TryParse(ipAddress, out var parsedIp))
            {
                throw new Exception("Invalid IP format.");
            }

            if (System.Net.IPAddress.IsLoopback(parsedIp))
            {
                throw new Exception("Loopback IP addresses (localhost) cannot be geolocated. Please provide a public IP address or deploy to a server with a public IP.");
            }

            string url = $"https://api.ipgeolocation.io/ipgeo?apiKey={_apiKey}&ip={ipAddress}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Unable to contact IPGeolocation API. Status: {response.StatusCode}, Error: {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json);

            return new IPResult
            {
                Ip = result.ip,
                CountryCode = result.country_code2,
                CountryName = result.country_name,
                Isp = result.isp
            };
        }
        public async Task<IPCheckResult> CheckBlockedAsync(string callerIp, string userAgent)
        {
            
            var ipResult = await LookupIpAsync(callerIp);

            
            bool isBlocked = blockedList.ContainsKey(ipResult.CountryCode);

            
            if (isBlocked)
            {
                var attempt = new BlockedAttempt
                {
                    Ip = callerIp,
                    Timestamp = DateTime.UtcNow,
                    CountryCode = ipResult.CountryCode,
                    IsBlocked = true,
                    UserAgent = userAgent
                };

                lock (blockedAttempts)
                {
                    blockedAttempts.Add(attempt);
                }
            }

            
            return new IPCheckResult
            {
                Ip = callerIp,
                CountryCode = ipResult.CountryCode,
                CountryName = ipResult.CountryName,
                IsBlocked = isBlocked,
                UserAgent= userAgent
            };
        }

        public IEnumerable<BlockedAttempt> GetBlockedAttempts(int page, int pageSize, out int totalCount)
        {
            lock (blockedAttempts)
            {
                var query = blockedAttempts.AsQueryable();
                totalCount = query.Count();
                return query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            }
        }

        public async Task<TemporalBlockedCountry> TemporalBlockAsync(string countryCode, int durationMinutes)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException("Country code is required.");

            if (durationMinutes < 1 || durationMinutes > 1440)
                throw new ArgumentException("Duration must be between 1 and 1440 minutes.");

            string code = countryCode.Trim().ToUpper();

            if (blockedList.ContainsKey(code))
                throw new Exception($"Country '{code}' is already permanently blocked.");

            if (temporalBlocks.ContainsKey(code))
                throw new Exception($"Country '{code}' is already temporarily blocked.");

            
            string url = $"https://api.ipgeolocation.io/timezone?apiKey={_apiKey}&location={code}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to contact IPGeolocation API.");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<Response>(json);

            if (result == null || result.Geo == null || string.IsNullOrWhiteSpace(result.Geo.CountryName))
                throw new Exception("Invalid country code.");

            string countryName = result.Geo.CountryName;

            
            var blocked = new TemporalBlockedCountry
            {
                CountryCode = code,
                CountryName = countryName,
                ExpiresAt = DateTime.UtcNow.AddMinutes(durationMinutes)
            };
            if (temporalBlocks.TryAdd(code, blocked))
                return blocked;

            return null;
        }


        public void CleanupExpiredTemporalBlocks()
        {
            var now = DateTime.UtcNow;

            foreach (var kvp in temporalBlocks.ToArray())
            {
                if (kvp.Value.ExpiresAt <= now)
                {
                    temporalBlocks.TryRemove(kvp.Key, out _);
                }
            }
        }



    }
}

