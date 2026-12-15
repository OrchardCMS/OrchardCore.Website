using System.Net;
using OrchardCore.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseNLogHost();

// The documentation search tools of the AI tenant download the search indexes of documentation sites.
// docs.orchardcore.net is behind Cloudflare, which answers 403 to a request without a User-Agent header when
// it comes from a hosting provider such as Azure, and CrestApps.Core 1.2.1 sends none. The tool then reads an
// empty index and every search returns no results. ConfigureServices gives the named client the tools use a
// User-Agent in every tenant, since each tenant has its own HttpClient factory. Drop it once
// CrestApps.OrchardCore ships with a CrestApps.Core that sets its own.
builder.Services
    .AddOrchardCms()
    .ConfigureServices(services => services
        .AddHttpClient("CrestApps.Documentation", client =>
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("OrchardCoreWebsite-DocumentationSearch/1.0 (+https://ai.orchardcore.net)");
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
            AllowAutoRedirect = true,
        }))
    .AddSetupFeatures("OrchardCore.AutoSetup");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseOrchardCore();

await app.RunAsync();
