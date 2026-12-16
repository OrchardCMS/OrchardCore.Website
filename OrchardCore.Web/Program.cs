using CrestApps.Core.AI.Tooling.Instances.Documentation;
using OrchardCore.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseNLogHost();

// The documentation search tools of the AI tenant download the search indexes of documentation sites, and
// docs.orchardcore.net is behind Cloudflare, which rejects a request without a User-Agent header when it
// comes from a hosting provider such as Azure. The header names whoever runs the crawler, so this site sets
// its own instead of the library's default. It is registered for every tenant, since each tenant has its own
// options and HttpClient factory.
builder.Services
    .AddOrchardCms()
    .ConfigureServices(services => services.Configure<DocumentationSearchOptions>(
        builder.Configuration.GetSection("OrchardCoreWebsite:DocumentationSearch")))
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
