using System.Text.Json.Serialization;

namespace api_payment.DTOs;

public class MercadoPagoWebhookDto
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("action")]
    public string? Action { get; set; }

    [JsonPropertyName("data")]
    public MercadoPagoWebhookDataDto? Data { get; set; }
}

public class MercadoPagoWebhookDataDto
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
}