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
        //aqui ele cria o obj e manda para ao mp, devolvendo o id e link do checkout
        var (preferenceId, checkoutUrl) = await _mpService.CreatePaymentAsync(dto);

        //depois ele monta o registro interno, obj que será salvo no firebase
        var payment = new PaymentModel
        {
            Id = Guid.NewGuid().ToString(),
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
        //o webook manda o id como string e o sdk do mp espera o id como long, pq os ids podem ser longos
        long paymentId = long.Parse(data.Data.Id);
        //ela consulta o pagamento real no mercado pago usando o payment id, recebido pelo webhook
        var payment = await _mpService.GetPaymentAsync(paymentId);

        //aqui ele pega o status do mp e atribui
        string status = payment.Status;
        //pega o id do mp para string para salvar no firebase
        string? preferenceId = payment.Order.Id.ToString();
        //chama o service do firebase e atualiza o documento 
        //recebe o id para localizar o pagamento, status e id real do pagamento no mp
        await _firebase.UpdatePaymentStatusAsync(preferenceId, status, paymentId.ToString());

        return Ok();
    }

}