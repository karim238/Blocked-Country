using blockedcountry.Repositries.Implementation;
using blockedcountry.Repositries.Interface;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});
//builder.Services.AddScoped<ICountryServices,countryServices>();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<ICountryServices, countryServices>();
builder.Services.AddHostedService<TemporalBlockCleanupService>();
builder.Services.AddRateLimiter(option =>
{
    option.RejectionStatusCode =StatusCodes.Status429TooManyRequests;
    option.AddPolicy("rate",HttpContext=>RateLimitPartition.GetFixedWindowLimiter(partitionKey:HttpContext.Connection.RemoteIpAddress?.ToString(),
        factory:partion=>new FixedWindowRateLimiterOptions
        {
            PermitLimit=4,
            Window=TimeSpan.FromSeconds(10)
        }));
    /*option.AddFixedWindowLimiter("rate", o =>
    {
        o.PermitLimit = 5;
        o.Window=TimeSpan.FromSeconds(10);
    });*/
});

builder.Services.AddMemoryCache();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers().RequireRateLimiting("rate");

app.Run();
