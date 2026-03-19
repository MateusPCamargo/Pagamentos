using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Boleto : Pagamento
    {
        public string CodigoDeBarras;
        public DateTime DataVencimento;

        public Boleto(double valor, DateTime data, string codigodebarras, DateTime datavencimento) : base(valor, data)
        {
            CodigoDeBarras = codigodebarras;
            DataVencimento = datavencimento;
        }

        public override void processar()
        {
            base.processar();
            Console.WriteLine("Boleto gerado com sucesso.");
            Console.WriteLine($"Vencimento para dia {DataVencimento}");
        }
    }
}
