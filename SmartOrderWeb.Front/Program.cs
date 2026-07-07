using Microsoft.Extensions.Options;
using SmartOrderWeb.Business.Reports;
using SmartOrderWeb.Data.Configuration;
using SmartOrderWeb.Data.Services;
using SmartOrderWeb.Front.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<SmartOrderApiClient>((serviceProvider, client) =>
    {
        var options = serviceProvider.GetRequiredService<IOptions<ApiOptions>>().Value;
        client.BaseAddress = new Uri(EnsureTrailingSlash(options.BaseUrl));
        client.Timeout = TimeSpan.FromSeconds(15);
    })
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        UseProxy = false
    });

builder.Services.AddSingleton(_ =>
{
    var timeZoneId = builder.Configuration["BusinessTime:TimeZoneId"] ?? "Central Standard Time (Mexico)";
    return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
});
builder.Services.AddScoped<OrderReportService>();
builder.Services.AddScoped<OrderReceiptPdfService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/orders/{orderId:int}/pdf", async (int orderId, OrderReceiptPdfService pdfService) =>
{
    var document = await pdfService.BuildAsync(orderId);
    return document == null
        ? Results.NotFound()
        : Results.File(document.Content, "application/pdf", document.FileName);
});

app.Run();

static string EnsureTrailingSlash(string value)
{
    return value.EndsWith('/') ? value : $"{value}/";
}
