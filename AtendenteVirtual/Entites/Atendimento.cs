using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Entites
{
    /// <summary>
    /// MODELO DE IDENTIDADE PARA ATENDIMENTO
    /// </summary>
    public class Atendimento
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public DateTime DataAtendimento { get; set; } = DateTime.Now;
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;
    }
}
