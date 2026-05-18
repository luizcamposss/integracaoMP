using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_payment.DTOs;
using api_payment.Models;
using api_payment.Services;
using Microsoft.AspNetCore.Mvc;

namespace api_payment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly MercadoPagoService _mpService;
    private readonly FirebaseService _firebase;
    public PaymentController(MercadoPagoService mpService, FirebaseService firebase)
    {
        _mpService = mpService;
        _firebase = firebase;
    }

    //esse metodo recebe a request do frontend(no caso um json)
    [HttpPost("create")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto dto)
    {

        var internalPaymentId = Guid.NewGuid().ToString();

        //aqui ele cria o obj e manda para ao mp, devolvendo o id e link do checkout
        var (preferenceId, checkoutUrl) = await _mpService.CreatePaymentAsync(dto, internalPaymentId);

        //depois ele monta o registro interno, obj que será salvo no firebase
        var payment = new PaymentModel
        {
            Id = internalPaymentId,
            Amount = dto.Amount,
            Description = dto.Description,
            MercadoPagoPreferenceId = preferenceId,
            CheckoutUrl = checkoutUrl,
            Status = "pending"
        };

        //grava o pagamento na colecao do firebase
        await _firebase.CreatePaymentAsync(payment);

        //o front recebe o id de pagamento e o checkout
        return Ok(new
        {
            paymentId = payment.Id,
            checkoutUrl
        });
    }

    //endpoint quando o mercado pago mandar notificacao
    [HttpPost("webhook")]
    public async Task<IActionResult> WebHook([FromBody] MercadoPagoWebhookDto data)
    {
        if (data?.Data?.Id == null)
        {
            return BadRequest("Webhook sem data.id");
        }

        if (!long.TryParse(data.Data.Id, out var mercadoPagoPaymentId))
        {
            return BadRequest("PaymentId inválido");
        }

        var mercadoPagoPayment = await _mpService.GetPaymentAsync(mercadoPagoPaymentId);

        var status = mercadoPagoPayment.Status;
        var internalPaymentId = mercadoPagoPayment.ExternalReference;

        if (string.IsNullOrWhiteSpace(internalPaymentId))
        {
            return Ok(new
            {
                message = "Pagamento sem external_reference",
                mercadoPagoPaymentId,
                status
            });
        }

        await _firebase.UpdatePaymentStatusAsync(
            internalPaymentId,
            status,
            mercadoPagoPaymentId.ToString()
        );

        return Ok(new
        {
            message = "Webhook processado",
            mercadoPagoPaymentId,
            internalPaymentId,
            status
        });
    }
}