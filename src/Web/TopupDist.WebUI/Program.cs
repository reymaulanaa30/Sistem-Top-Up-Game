using TopupDist.Common.Extensions;
using TopupDist.Common.Http;
using TopupDist.WebUI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddTopupCommon();

var authUrl = builder.Configuration["ServiceUrls:AuthService"] ?? "http://localhost:5101";
var catalogUrl = builder.Configuration["ServiceUrls:CatalogService"] ?? "http://localhost:5102";
var orderUrl = builder.Configuration["ServiceUrls:OrderService"] ?? "http://localhost:5103";

builder.Services.AddHttpClient<AuthWebClient>(c => c.BaseAddress = new Uri(authUrl))
    .AddHttpMessageHandler<CorrelationIdDelegatingHandler>();

builder.Services.AddHttpClient<CatalogWebClient>(c => c.BaseAddress = new Uri(catalogUrl))
    .AddHttpMessageHandler<CorrelationIdDelegatingHandler>();

builder.Services.AddHttpClient<OrderWebClient>(c => c.BaseAddress = new Uri(orderUrl))
    .AddHttpMessageHandler<CorrelationIdDelegatingHandler>();

var app = builder.Build();

app.UseTopupCommonMiddlewares();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
