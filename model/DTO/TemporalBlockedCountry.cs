namespace blockedcountry.model.DTO
{
    public class TemporalBlockedCountry
    {
        public string CountryCode { get; set; } = null!;  
        public string? CountryName { get; set; }          
        public int DurationMinutes { get; set; }          
        public DateTime ExpiresAt { get; set; }           
    }
}
