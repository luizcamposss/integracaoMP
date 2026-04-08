using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api_payment.DTOs;

public class MercadoPagoWebhookDto
{
    public WebhookData Data {get; set;} = new();
}

public class WebhookData
{
    public string Id { get; set; } = string.Empty;
}