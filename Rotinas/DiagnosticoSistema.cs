using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutomacaoRotinas.Servicos;

namespace _03_06_26.Rotinas
{
    public class DiagnosticoSistema : RotinaBase
    {
        private GerenciadorLogs logs;

        public DiagnosticoSistema(GerenciadorLogs log)
            : base("Diagnóstico do Sistema")
        {
            logs = log;
        }

        public override void Executar()
        {
            ExibirCabecalho();

            Console.WriteLine($"Máquina: {Environment.MachineName}");
            Console.WriteLine($"Usuário: {Environment.UserName}");
            Console.WriteLine($"Sistema: {Environment.OSVersion}");
            Console.WriteLine($"Data/Hora: {DateTime.Now}");

            logs.AdicionarLog("Diagnóstico executado.");
        }
    }
}