using Microsoft.EntityFrameworkCore;
using OrderService.API.Data;
using OrderService.API.Services;
using TopupDist.Common.Auth;
using TopupDist.Common.Extensions;
using TopupDist.Common.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTopupCommon();
builder.Services.AddTopupJwtAuth(builder.Configuration);

var catalogBaseUrl = builder.Configuration["ServiceUrls:CatalogService"] ?? "http://localhost:5102";
builder.Services.AddHttpClient<CatalogApiClient>(client =>
{
    client.BaseAddress = new Uri(catalogBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
}).AddHttpMessageHandler<CorrelationIdDelegatingHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
        await db.Database.EnsureCreatedAsync();
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Order database initialization skipped or failed. Verify SQL Server connection string.");
    }
}

app.UseTopupCommonMiddlewares();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
