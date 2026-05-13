using DevAssist.Config;
using DevAssist.Models;
using DevAssist.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

var proxySection = builder.Configuration.GetSection("Proxy");
var useProxy = proxySection.GetValue<bool>("UseProxy");
var proxyUrl = proxySection.GetValue<string>("Url");

builder.Services.Configure<AlbertOptions>(builder.Configuration.GetSection(AlbertOptions.Section));

builder.Services.AddHttpClient<IAlbertService, AlbertService>((sp, client) =>
{
    var opts = sp.GetRequiredService<IOptions<AlbertOptions>>().Value;
    client.BaseAddress = new Uri(opts.UrlBase.TrimEnd('/') + '/');
    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", opts.ApiKey);
}).ConfigurePrimaryHttpMessageHandler(() =>
        useProxy && !string.IsNullOrWhiteSpace(proxyUrl)
            ? new HttpClientHandler { Proxy = new WebProxy(proxyUrl), UseProxy = true }
            : new HttpClientHandler()); ;

builder.Services.AddCors(options => options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseDefaultFiles();

app.UseStaticFiles();

app.UseCors();

app.UsePathBase("/devassist");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapPost("/chat", async ([FromBody] ChatRequest request, [FromServices] IAlbertService albert, CancellationToken ct) =>
{
    try
    {
        var content = await albert.ChatAsync(request, ct);
        return Results.Ok(new ChatResponse { Content = content });
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

app.Run();