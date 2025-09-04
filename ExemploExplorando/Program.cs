namespace ExemploExplorando
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pessoa p1 = new Pessoa();

            p1.Nome = "Lucca";

            p1.SobreNome = "Santos Cerasomma";

            p1.Idade = 24;

            p1.Apresentar();


            Pessoa p2 = new Pessoa();

            p2.Nome = "Eduardo";

            p2.SobreNome = "Neves";

            p2.Idade = 24;

            Curso inglesCurso = new Curso();

            inglesCurso.Nome = "ingles";

            //aqui ela comeca incrementar dinamicamente, ele faz o maloc sozinho, sempre antes de chamar as funcoes de adicionar lista temos que instaciar ela antes, para ela ser criada
            //inglesCurso.Alunos = new List<Pessoa>(); deixei a lista ser iniciada no construtor da classe 

            inglesCurso.adicionarAlunos(p1);
            inglesCurso.adicionarAlunos(p2);

            inglesCurso.listarAlunos();

        }
    }
}
