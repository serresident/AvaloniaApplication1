using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public sealed class ModelClient : IDisposable
{
    private readonly HttpClient _http=new(new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false })
        { Timeout=TimeSpan.FromSeconds(60),MaxResponseContentBufferSize=512*1024 };

    public static string Context(IEnumerable<WidgetConfig> selection,ProjectIssue[] issues)
    {
        var objects=selection.Take(100).Select((w,index) => new {
            index,kind=w.GetType().Name,w.Position.Col,w.Position.Row,w.Position.SizeX,w.Position.SizeY
        });
        return JsonSerializer.Serialize(new { errors=issues.Count(x => x.Error),warnings=issues.Count(x => !x.Error),objects });
    }

    public static Uri ValidateEndpoint(string address)
    {
        if (!Uri.TryCreate(address,UriKind.Absolute,out var uri) || !string.IsNullOrEmpty(uri.UserInfo) ||
            !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) ||
            (uri.Scheme!="https" && !(uri.Scheme=="http" && uri.IsLoopback)))
            throw new ArgumentException("Используйте HTTPS или локальный HTTP без параметров доступа.");
        return uri;
    }

    public async Task<string> SendAsync(string address,string model,string prompt,string key,CancellationToken ct)
    {
        using var request=new HttpRequestMessage(HttpMethod.Post,ValidateEndpoint(address));
        request.Content=JsonContent.Create(new { model,messages=new[] { new { role="user",content=prompt } } });
        if (!string.IsNullOrWhiteSpace(key)) request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",key);
        using var response=await _http.SendAsync(request,ct);
        response.EnsureSuccessStatusCode();
        using var body=JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(ct));
        return body.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
    }
    public void Dispose() => _http.Dispose();
}
