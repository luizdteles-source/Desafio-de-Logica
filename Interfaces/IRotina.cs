using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _03_06_26.Rotinas
{
    public interface IRotina
    {
        void Executar();
        string ObterDescricao();
    }
}