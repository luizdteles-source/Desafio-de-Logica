using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutomacaoRotinas.Servicos;

namespace _03_06_26.Rotinas
{
    public class LimpezaTemp : RotinaBase
    {
        private int quantidadeArquivos;

        private GerenciadorLogs logs;

        public LimpezaTemp(GerenciadorLogs log) : base("Limpeza de Temporários")
        {
            logs = log;
        }

        private void SimularLimpeza()
        {
            Random r = new Random();
            quantidadeArquivos = r.Next(10, 100);
        }

        public override void Executar()
        {
            ExibirCabecalho();

            SimularLimpeza();

            Console.WriteLine($"Arquivos removidos: {quantidadeArquivos}");

            logs.AdicionarLog("Limpeza executada.");
        }
    }
}