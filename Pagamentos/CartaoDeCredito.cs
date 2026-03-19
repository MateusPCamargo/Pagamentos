using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class CartaoDeCredito : Pagamento
    {
        public string NumeroCartao;
        public int Parcelas;

        public CartaoDeCredito(double valor, DateTime data, string numerocartao, int parcelas) : base(valor,data)
        {
            NumeroCartao = numerocartao;
            Parcelas = parcelas;
        }   

        public override void processar()
        {
            base.processar();
            Console.WriteLine($"Pagamento de R$ {Valor} realizado no cartão {NumeroCartao} em {Parcelas}X");
        }
    }
}
