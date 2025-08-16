using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenAI_API;
using OpenAI_API.Chat;
using OpenAI_API.Models;

namespace AtendenteVirtual.Services
{
    /// <summary>
    /// CLASSE DE SERVIÇO PARA INTEGRAÇÃO COM CHATGPT
    /// </summary>
    public class AtendimentoSevice
    {
        public string EviarPergunta(string nome, string pergunta)
        {
            var prompt = $"""
                Você é um atendente de suporte de TI especializado em tirar dúvidas 
                sobre hardware, software, configurações etc. Só responda perguntas 
                que sejam sobre suporte técnico de TI, qualquer pergunta fora deste 
                contexto você não está qualificado para responder. 
                Faça um atendimento cordial e trate sempre o usuário pelo seu nome.
                O nome do usuário que está fazendo a pergunta é {nome}
                A perguta é {pergunta}
                """;
            //CRIANDO A REQUISIÇÃO PARA O CHATGPT
            var chatRequest = new ChatRequest
            {
                Model = "gpt-4", //modelo do ChatGPT
                MaxTokens = 250, //número máximo de Tokens da resposta
            };

            //Configurando a chave de acesso (Api KEY)
            var openAI = new OpenAIAPI("");

            //Configurando a mensagem que será enviada para o ChatGPT
            chatRequest.Messages = new List<ChatMessage>()
            {
                new ChatMessage(ChatMessageRole.User, prompt)
            };

            //Enviando a pergunta e obter a resposta
            var chat = openAI.Chat.CreateChatCompletionAsync(chatRequest).Result;
            return chat.Choices.First().Message.TextContent;
            
        }
    }
}
