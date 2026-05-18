using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_payment.Data;
using api_payment.Models;
using Google.Cloud.Firestore;

namespace api_payment.Services;

public class FirebaseService
{
    private readonly FirebaseContext _context;

    public FirebaseService(FirebaseContext context)
    {
        _context = context;
    }
    //esse metodo salva um pagamento no firestore
    public async Task CreatePaymentAsync(PaymentModel payment)
    {
        //acessa colecao payments -> escolhe o documento com id do pagamento -> e salva o obj inteiro lá
        await _context.Payments.Document(payment.Id).SetAsync(payment);
    }
    //metodo de atualizacao de pagamento
    public async Task UpdatePaymentStatusAsync(string internalPaymentId, string status, string mpPaymentId)
    {
    var docRef = _context.Payments.Document(internalPaymentId);

    await docRef.UpdateAsync(new Dictionary<string, object>
    {
        { "Status", status },
        { "MercadoPagoPaymentId", mpPaymentId },
        { "UpdatedAt", Timestamp.GetCurrentTimestamp() }
    });
    }
}