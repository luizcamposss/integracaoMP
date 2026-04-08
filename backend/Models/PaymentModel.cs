using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Firestore;

namespace api_payment.Models;

//diz que essa classe (modelo) pode ser salva como documento no Firestore
[FirestoreData]
public class PaymentModel
{
    //anotacao do nome da propriedade dentro do documento
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty; 
    [FirestoreProperty]
    public double Amount { get; set; }
    [FirestoreProperty]
    public string Description { get; set; } = string.Empty;
    [FirestoreProperty]
    public string Status { get; set; } = "pending"; //aqui qnd nasce, já é pendente, ok?
    [FirestoreProperty]
    public string MercadoPagoPaymentId { get; set; } = string.Empty;
    [FirestoreProperty]
    public string MercadoPagoPreferenceId { get; set; } = string.Empty;
    [FirestoreProperty]
    public string CheckoutUrl { get; set; } = string.Empty;
    [FirestoreProperty]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [FirestoreProperty]
    public DateTime? ApprovedAt { get; set; }
}