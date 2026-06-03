using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutomacaoRotinas.Servicos
{
    public class GerenciadorLogs
    {
        private List<string> logs = new List<string>();

        public void AdicionarLog(string mensagem)
        {
            logs.Add($"{DateTime.Now} - {mensagem}");
        }

        public void MostrarLogs()
        {
            Console.WriteLine("\n===== LOGS =====");

            foreach (string log in logs)
            {
                Console.WriteLine(log);
            }
        }
    }
}