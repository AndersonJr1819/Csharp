using System;
using System.Collections.Generic;
using System.Text;

namespace projoo.Modelo
{
    internal class FuncsClt
    {
        public string nome;
        public string cpf;
        public double salario;

        public FuncsClt() { }

        public FuncsClt(string nome, string cpf, double salario)
        {
            this.nome = nome;
            this.cpf = cpf;
            this.salario = salario;
        }

        public void Apresentar()
        {
            Console.WriteLine($" Salve quebrada meu nome é {nome} \n meu cpf é {cpf}  \n e eu recebo {salario} \n que por sinal meu patrão podia aumentar nosso cascalho");
        }
    }
}
