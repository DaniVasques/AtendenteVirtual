using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtendenteVirtual.Entites;
using AtendenteVirtual.Interfaces;
using AtendenteVirtual.Repositories;
using AtendenteVirtual.Services;

namespace AtendenteVirtual.Controllers
{
    /// <summary>
    /// CONTROLLER PARA ENTRADA DE DADOS DE ATENDIMENTO
    /// </summary>
    public class AtendimentoController
    {
        /// <summary>
        /// MÉTODO PARA REALIZAR ATENDIMENTO
        /// </summary>
        public void RealizarAtendimento()
        {
            Console.WriteLine("\nNOVO ATENDIMENTO (SUPORTE DE TI):\n");

            var atendimento = new Atendimento();

            Console.Write("\nINFORME O SEU NOME................: ");
            atendimento.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME A SUA PERGUNTA..............: ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            //CHAMANDO O SERVIÇO PARA ENVIAR A PERGUNTA E OBTER A RESPOSTA
            var atendimentoService = new AtendimentoSevice();
            atendimento.Resposta = atendimentoService.EviarPergunta(atendimento.Nome, atendimento.Pergunta);

            Console.WriteLine("\nRESPOSTA: " + atendimento.Resposta);

            //SALVANDO O ATENDIMENTO
            Console.Write("\nCOMO DESEJA EXPORTAR ESTES DADOS? (1)XML OU (2)JSON......: ");
            var opcao = Console.ReadLine();

            IAtendimentoRepository? atendimentoRepository = null;
            switch(opcao)
            {
                case "1":
                    atendimentoRepository = new AtendimentoRepositoryXml();
                    break;
                case "2":
                    atendimentoRepository = new AtendimentoRepositoryJson();
                    break;
                default:
                    Console.WriteLine("OPÇÃO INVÁLIDA. DADOS NÃO FORAM SALVOS.");
                    return;
            }

            //SALVANDO O ATENDIMENTO
            atendimentoRepository?.SalvarAtendimento(atendimento);
            Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO\n");
        }
    }
}
