using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_payment.DTOs;
using MercadoPago.Client.Payment;
using MercadoPago.Client.Preference;
using MercadoPago.Resource.Payment;
using MercadoPago.Resource.Preference;

namespace api_payment.Services;

public class MercadoPagoService
{
    //metodo que recebe um dto, e devolve uma tupla com preferenceID e checkoutUrl
    public async Task<(string preferenceId, string checkoutUrl)> CreatePaymentAsync(
        CreatePaymentDto dto,
        string internalPaymentId)
    {
        var request = new PreferenceRequest
        {
            ExternalReference = internalPaymentId,

            NotificationUrl = "https://supreme-erupt-sheep.ngrok-free.dev/api/payment/webhook",

            Items = new List<PreferenceItemRequest>
        {
            new PreferenceItemRequest
            {
                Title = dto.Description,
                Quantity = 1,
                CurrencyId = "BRL",
                UnitPrice = Convert.ToDecimal(dto.Amount)
            }
        }
        };

        var client = new PreferenceClient();

        Preference response = await client.CreateAsync(request);

        return (response.Id, response.InitPoint);
    }

    public async Task<Payment> GetPaymentAsync(long paymentId)
    {
        //é o client do sdk para consultar paramentos reais
        var client = new PaymentClient();
        //busca no mp um pagamento que já existe
        Payment payment = await client.GetAsync(paymentId);
        //devolve um obj completo de pagamento
        return payment;
    }
}