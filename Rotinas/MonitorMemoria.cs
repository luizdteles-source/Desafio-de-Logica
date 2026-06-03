using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutomacaoRotinas.Servicos;

namespace _03_06_26.Rotinas
{
    public class MonitorMemoria : RotinaBase
    {
        private double usoMemoria;

        private GerenciadorLogs logs;

        public MonitorMemoria(GerenciadorLogs log)
            : base("Monitor de Memória")
        {
            logs = log;
        }

        private void GerarUso()
        {
            Random r = new Random();
            usoMemoria = r.Next(20, 100);
        }

        public override void Executar()
        {
            ExibirCabecalho();

            GerarUso();

            Console.WriteLine($"Uso de memória: {usoMemoria}%");

            if (usoMemoria > 80)
            {
                Console.WriteLine("ALERTA: Memória alta!");
            }

            logs.AdicionarLog("Monitoramento executado.");
        }
    }
}