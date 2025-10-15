using blockedcountry.model.DTO;

namespace blockedcountry.Repositries.Interface
{
    public interface ICountryServices
    {
        Task<bool> Add(string code);
        IEnumerable<BlockedCountry> GetBlockedCountries(string? search, int page, int pageSize, out int totalCount);
        bool Delete(string countryCode);
        Task<IPResult> LookupIpAsync(string? ipAddress);

        Task<IPCheckResult> CheckBlockedAsync(string callerIp, string userAgent);
        IEnumerable<BlockedAttempt> GetBlockedAttempts(int page, int pageSize, out int totalCount);
        Task<TemporalBlockedCountry?> TemporalBlockAsync(string countryCode, int durationMinutes);

        void CleanupExpiredTemporalBlocks();


    }
}
