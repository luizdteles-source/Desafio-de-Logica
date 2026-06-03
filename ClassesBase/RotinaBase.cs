using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace _03_06_26.Rotinas
{
    public abstract class RotinaBase : IRotina
    {
        public string Nome { get; set; }
        public DateTime DataCriacao { get; set; }

        protected RotinaBase(string nome)
        {
            Nome = nome;
            DataCriacao = DateTime.Now;
        }

        public virtual void ExibirCabecalho()
        {
            Console.WriteLine("================================");
            Console.WriteLine($"Rotina: {Nome}");
            Console.WriteLine($"Criada em: {DataCriacao}");
            Console.WriteLine("================================");
        }

        public abstract void Executar();

        public string ObterDescricao()
        {
            return Nome;
        }
    }
}