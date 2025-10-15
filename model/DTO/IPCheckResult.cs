namespace blockedcountry.model.DTO
{
    public class IPCheckResult
    {
        public string Ip { get; set; } = null!;
        public string CountryCode { get; set; } = null!;
        public string CountryName { get; set; } = null!;
        public bool IsBlocked { get; set; }
        public string UserAgent { get; set; }
    }
}
