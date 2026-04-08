using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_payment.Data;
using api_payment.Models;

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
    public async Task UpdatePaymentStatusAsync(string preferenceId, string status, string mpPaymentId)
    {
        var query = _context.Payments
            .WhereEqualTo("MercadoPagoPreferenceId", preferenceId);

        var snapshot = await query.GetSnapshotAsync();

        var doc = snapshot.Documents.FirstOrDefault();

        if (doc == null) return;

        await doc.Reference.UpdateAsync(new Dictionary<string, object>
        {
            ["Status"] = status,
            ["MercadoPagoPaymentId"] = mpPaymentId,
            ["ApprovedAt"] = DateTime.UtcNow
        });
    }
}