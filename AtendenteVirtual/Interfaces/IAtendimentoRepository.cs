using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtendenteVirtual.Entites;

namespace AtendenteVirtual.Interfaces
{
    public interface IAtendimentoRepository
    {
        // MÉTODO ABSTRATO PARA SALVAR ATENDIMENTO
        void SalvarAtendimento(Atendimento atendimento);
    }
}
