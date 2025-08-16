using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using AtendenteVirtual.Entites;
using AtendenteVirtual.Interfaces;

namespace AtendenteVirtual.Repositories
{
    /// <summary>
    /// IMPLEMENTAÇÃO DO REPOSITÓRIO DE ATENDIMENTO EM XML
    /// </summary>
    public class AtendimentoRepositoryXml : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            //SEREALIZAR O OBJETO DE ATENDIMENTO PARA XML E SALVAR EM UM ARQUIVO
            var serializer = new XmlSerializer(typeof(Atendimento));

            using (var streamWriter = new StreamWriter($"c:\\temp\\atendimento_{atendimento.Id}.xml"))
            {
                serializer.Serialize(streamWriter, atendimento);
            }
        }
    }
}
