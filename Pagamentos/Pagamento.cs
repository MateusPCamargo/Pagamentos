using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Pagamento
    {
        public double Valor;
        public DateTime Data;

        public Pagamento(double valor, DateTime data)
        {
            Valor = valor;
            Data = data;
        }

        virtual public void processar()
        {
            Console.WriteLine("iniciando Pagamento...");
        }
    }
}
