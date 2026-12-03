using System;
using System.Collections.Generic;
using System.Text;

namespace projLista.Modelo
{
    internal class MinhaLista
    {
        public MinhaLista(int Tamanhoinicial) 
        {
            tamanho = Tamanhoinicial;
            vetor = new string[tamanho];
        }
        private static int tamanho = 3;
        private string[] vetor = new string[tamanho];
        private int posVaga = 0;
        public void Adicionar(string valor)
        {

            if (posVaga == tamanho)
                AumentarVetor();

            vetor[posVaga] = valor;

            posVaga++;
        }

        private void AumentarVetor()

        {
            tamanho = tamanho * 2;
            string[] temp = new string[tamanho];
            for (int i = 0; i < posVaga; i++)
            {
                temp[i] = vetor[i];
            }
            vetor = temp;
        }

        public void Remover(string valor)
        {

            int pos = Indice(valor);
            if (pos >= 0) ;
            {
                Remover(pos);
            }

            //int j = 0;
            //string[] temp = new string[tamanho];
            //for (int i = 0; i < posVaga; i++)
            //{
            //    if (vetor[i].Equals(valor))
            //        continue;
            //    temp[j] = vetor[i];
            //    j++;
            //}
            //vetor = temp;
            //posVaga--;

        }





        public int Indice(string valor)
        {
            for (int i = 0; i < posVaga; i++) 
            {
                if (vetor[i].Equals(valor))
                    return 1;
            }

            return -1;
        }



        public string[] Listar()
        {
            string[] temp = new string[posVaga];
            for (int x = 0; x < posVaga; x++)
            {
                temp[x] = vetor[x];

            }
            return temp;
        }
    }
}
 