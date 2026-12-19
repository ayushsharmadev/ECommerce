using ECommerce.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ECommerce.Infrastructure.Payments;

public sealed class RazorpayGateway : IRazorpayGateway
{
    private readonly HttpClient _http;
    private readonly RazorpayOptions _options;

    public RazorpayGateway(HttpClient http, IOptions<RazorpayOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.KeyId}:{_options.KeySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        return request;
    }

    public async Task<string> CreateOrderAsync(long amountMinor, string currency, string receipt, CancellationToken ct = default)
    {
        if (amountMinor <= 0 || string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("InvalidPaymentAmount");

        using var request = CreateRequest(HttpMethod.Post, "v1/orders");
        request.Content = JsonContent.Create(new
        {
            amount = amountMinor,
            currency,
            receipt
        });

        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var id = doc.RootElement.GetProperty("id").GetString();

        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException("InvalidGatewayResponse");

        return id;
    }

    public async Task<GatewayPaymentInfo> GetPaymentAsync(string paymentId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(paymentId))
            throw new ArgumentException("InvalidPaymentId");

        using var request = CreateRequest(HttpMethod.Get, $"v1/payments/{Uri.EscapeDataString(paymentId)}");
        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var root = doc.RootElement;

        return new GatewayPaymentInfo
        {
            Id = root.GetProperty("id").GetString() ?? "",
            OrderId = root.GetProperty("order_id").GetString() ?? "",
            Status = root.GetProperty("status").GetString() ?? "",
            Currency = root.GetProperty("currency").GetString() ?? "",
            Amount = root.GetProperty("amount").GetInt64()
        };
    }
}