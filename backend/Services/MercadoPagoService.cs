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
    public async Task<(string preferenceId, string checkoutUrl)> CreatePaymentAsync(CreatePaymentDto dto)
    {
        //aqui é o request, o obj que será enviado para o mp
        //preferencerequest define os atributos
        var request = new PreferenceRequest
        {
            //o mercado pago espera uma lista
            Items = new List<PreferenceItemRequest>
            {
                //aqui define o item do pagamento
                new PreferenceItemRequest
                {
                    Title = dto.Description,
                    Quantity = 1,
                    CurrencyId = "BRL",
                    UnitPrice = Convert.ToDecimal(dto.Amount)
                }
            }
        };

        //aqui cria o cliente que conversa com o mp
        var client = new PreferenceClient();
        //e aqui acontence a chamada real para a api do mercado pago, a request
        Preference response = await client.CreateAsync(request);
        //retorna o que precisa para a aplicacao, criando o id e o url de checkout, link do front end para o user pagar
        return(response.Id, response.InitPoint);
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