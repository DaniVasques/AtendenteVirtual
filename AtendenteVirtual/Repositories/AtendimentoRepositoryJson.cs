using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtendenteVirtual.Entites;
using AtendenteVirtual.Interfaces;
using Newtonsoft.Json;

namespace AtendenteVirtual.Repositories
{
    /// <summary>
    /// IMPLEMENTAÇÃO DO REPOSITÓRIO DE ATENDIMENTO EM JSON
    /// </summary>
    public class AtendimentoRepositoryJson : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            var json = JsonConvert.SerializeObject(atendimento, Formatting.Indented);

            //Criando o arquivo na máquina local do usuário
            using (var streamWriter = new StreamWriter($"c:\\temp\\atendimento_{atendimento.Id}.json"))
            {
                //Escrever os dados no arquivo
                streamWriter.WriteLine(json);
            }
        }
    }
}
