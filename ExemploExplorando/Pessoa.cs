using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploExplorando
{
    internal class Pessoa
    {
        public string Nome {  get; set; }

        public string SobreNome { get; set; }

        public int Idade { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Ola meu nome eh {Nome} {SobreNome} e minha idade eh {Idade}");
        }
    }

}
