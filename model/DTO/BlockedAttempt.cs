namespace blockedcountry.model.DTO
{
    public class BlockedAttempt
    {
        public string Ip { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string CountryCode { get; set; } = null!;
        public bool IsBlocked { get; set; }
        public string UserAgent { get; set; } = null!;
    }
}
