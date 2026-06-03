using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutomacaoRotinas.Servicos;

namespace _03_06_26.Rotinas
{
    public class BackupRotina : RotinaBase
    {
        private string origem;
        private string destino;

        private GerenciadorLogs logs;

        public BackupRotina(GerenciadorLogs log)
            : base("Backup Automático")
        {
            logs = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.Write("Pasta origem: ");
            origem = Console.ReadLine();

            Console.Write("Pasta destino: ");
            destino = Console.ReadLine();

            Console.WriteLine("Backup realizado com sucesso!");

            logs.AdicionarLog($"Backup de {origem} para {destino}");
        }
    }
}