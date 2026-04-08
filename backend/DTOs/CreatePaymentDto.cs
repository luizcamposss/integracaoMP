using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api_payment.DTOs;
//classe representa o que o cliente manda para a api do mp
//ele tem que mandar apenas o valor e desc, nao faz sentido ele mandar o modelo inteiro de pagamento, dizendo que o status está aprovado
public class CreatePaymentDto
{
    public double Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}