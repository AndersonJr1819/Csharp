using System;
using System.Collections.Generic;
using System.Text;

namespace ProjoCaixaEletronico.Modelo
{
    internal class ContaCorrente
    {
        private double saldo;    
        
        public double extrato()
        {
            return saldo;
        }

        public void deposito (double valor)
        {
            this.saldo = valor;
        }
        public void sacar(double valor)
        {
            if(saldo >= valor)
                saldo = saldo - valor;
        }
    }
}
