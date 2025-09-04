using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploExplorando
{
    internal class Curso
    {
        public String Nome {  get; set; }

        public List<Pessoa> Alunos { get; set; }

        public Curso() {

            this.Alunos = new List<Pessoa>();
        }

        public void adicionarAlunos(Pessoa aluno)
        {
            Alunos.Add(aluno);
        }

        public int contaAluno() 
        { 
            int quantidade = Alunos.Count;

            return quantidade;
        }

        public bool removerAluno(Pessoa aluno) {
            
           return Alunos.Remove(aluno);

        }

        public void listarAlunos()
        {
            foreach (Pessoa aluno in Alunos)
            {
                Console.WriteLine(aluno.Nome);
            }
        }
    }
}
