using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutomacaoRotinas.Servicos;

namespace _03_06_26.Rotinas
{
    public class OrganizadorArquivos : RotinaBase
    {
        private GerenciadorLogs logs;

        public OrganizadorArquivos(GerenciadorLogs log)
            : base("Organizador de Arquivos")
        {
            logs = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.WriteLine("Separando imagens...");
            Console.WriteLine("Separando vídeos...");
            Console.WriteLine("Separando documentos...");

            logs.AdicionarLog("Arquivos organizados.");
        }
    }
}