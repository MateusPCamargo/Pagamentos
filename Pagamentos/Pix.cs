using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Pix: Pagamento
    {
        public string ChavePix;
        public string CodigoCopiaECola;

        public Pix(double valor, DateTime data, string chavepix, string codigocopiaecola) : base (valor, data)
        {             
            ChavePix = chavepix;
            CodigoCopiaECola = codigocopiaecola;
        }

        public override void processar()
        {
            base.processar();
            Console.WriteLine($"Chave Pix {ChavePix} validada.");
            Console.WriteLine("Aguardando recebimento instantaneo");
        }
    }
}
