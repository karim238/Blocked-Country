using blockedcountry.model.DTO;
using blockedcountry.Repositries.Implementation;
using blockedcountry.Repositries.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blockedcountry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryServices countryServices;
        public CountryController(ICountryServices countryServices)
        {
            this.countryServices = countryServices;
        }



        /// <summary>
        /// Blocks a country permanently.
        /// </summary>
        
        [HttpPost("block")]
        public async  Task<IActionResult> Block([FromBody] string code)
        {
            try
            {
                bool result = await countryServices.Add(code);
                if (!result)
                {
                    return StatusCode(500, "failed");
                }
                return Ok(code.ToUpper());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        /// <summary>
        /// Get All Countries That Have been blocked.
        /// </summary>
        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries(string? search, int page = 1, int pageSize = 10)
        {
            var data = countryServices.GetBlockedCountries(search, page, pageSize, out int totalCount);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                Data = data
            });
        }
        /// <summary>
        /// delete a country from Blocked List .
        /// </summary>
        [HttpDelete("block/{countryCode}")]
        public  IActionResult Delete(string countryCode)
        {
            bool deleted =  countryServices.Delete(countryCode);

            if (!deleted)
                return NotFound($"Country '{countryCode}' is not blocked.");

            return Ok($"Country '{countryCode}' removed successfully.");
        }


        /// <summary>
        /// Look up for ip address and get some information .
        /// </summary>

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    
                    if (Request.Headers.ContainsKey("X-Forwarded-For"))
                    {
                        ipAddress = Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
                    }
                    else
                    {
                        ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                    }

                    if (string.IsNullOrWhiteSpace(ipAddress))
                        return BadRequest("Unable to detect caller IP.");

                    
                    if (System.Net.IPAddress.TryParse(ipAddress, out var parsedIp) &&
                        System.Net.IPAddress.IsLoopback(parsedIp))
                    {
                        try
                        {
                            
                            var httpClientHandler = new HttpClientHandler
                            {
                                UseProxy = false,
                                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                            };

                            using var httpClient = new HttpClient(httpClientHandler)
                            {
                                Timeout = TimeSpan.FromSeconds(10)
                            };

                            ipAddress = await httpClient.GetStringAsync("https://api.ipify.org");
                            ipAddress = ipAddress.Trim();
                        }
                        catch (Exception ex)
                        {
                            return BadRequest($"Unable to get public IP: {ex.Message}");
                        }
                    }
                }

                var result = await countryServices.LookupIpAsync(ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// check that Ip Adress is from country block or not .
        /// </summary>

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            try
            {
                
                string? callerIp = HttpContext.Connection.RemoteIpAddress?.ToString();
                string userAgent = Request.Headers["User-Agent"].ToString();

                if (string.IsNullOrWhiteSpace(callerIp))
                    return BadRequest("Cannot detect caller IP.");

                
                if (callerIp == "::1" || callerIp == "127.0.0.1")
                {
                    using var httpClient = new HttpClient();
                    callerIp = (await httpClient.GetStringAsync("https://api.ipify.org")).Trim();
                }

                
                var result = await countryServices.CheckBlockedAsync(callerIp, userAgent);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        /// <summary>
        /// get list of ip that try to use api and from blocked country .
        /// </summary>
        [HttpGet("/api/logs/blocked-attempts")]
        public IActionResult GetBlockedAttempts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var attempts = countryServices.GetBlockedAttempts(page, pageSize, out int totalCount);
            return Ok(new
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Data = attempts
            });
        }
        /// <summary>
        /// Blocks a country but with duration then remove it from list .
        /// </summary>
        [HttpPost("temporal-block")]
        public async Task<IActionResult> TemporalBlock([FromBody] TemporlyReques request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Invalid request.");

                
                if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                    return BadRequest("Duration must be between 1 and 1440 minutes.");

                

                var blockedCountry = await countryServices.TemporalBlockAsync(request.CountryCode, request.DurationMinutes);

                if (blockedCountry == null)
                    return Conflict($"Country {request.CountryCode.ToUpper()} is already temporarily blocked.");

                return Ok(new
                {
                    message = $"Country {blockedCountry.CountryName} temporarily blocked.",
                    country = blockedCountry
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already temporarily blocked", StringComparison.OrdinalIgnoreCase))
                    return Conflict(ex.Message);

                return BadRequest(ex.Message);
            }
        }


    }
}
