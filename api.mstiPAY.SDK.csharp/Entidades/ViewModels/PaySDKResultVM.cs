using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    /// <summary>
    /// Classe base para os retornos 
    /// </summary>
    public class PaySDKResultVM<T> : IPaySDKResultVM<T>
    {
        #region Propriedades
        /// <summary>
        /// Código HTTP da resposta para a requisição
        /// </summary>
        [JsonProperty(Order = 0)]
        public EPaySDKHttpStatusCode HttpStatusCode { get; private set; }

        /// <summary> 
        /// Lista de mensagens de erros, alertas ou informações
        /// </summary>
        [JsonProperty(Order = 1)]
        public List<string> Messages { get; private set; }

        /// <summary> 
        /// Quantidade total de registros sendo retornados nesta requisição
        /// 
        /// <para>Utilizado para controles de paginação</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public int Count { get; private set; }

        /// <summary> 
        /// Quantidade total de registros existentes no repositório, que atendem aos critérios de pesquisa
        /// 
        /// <para>Utilizado para controles de paginação</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public int Total { get; private set; }

        /// <summary> 
        /// Lista de informações solicitadas
        /// 
        /// <para>Mesmo quando for solicitado apenas um recurso, será devolvido em uma lista</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public PaySDKMstiList<T> Data { get; private set; }

        #endregion

        public PaySDKResultVM()
        {
            HttpStatusCode = EPaySDKHttpStatusCode.OK;
            Data = new PaySDKMstiList<T>();
            Messages = new List<string>();
        }

        #region Métodos acessórios

        /// <summary>
        /// Retorna o primeiro item da lista "Data", convertido para o tipo passado no parâmetro "T"
        /// </summary>
        /// <returns></returns>
        public T GetFirstData()
        {
            T Dado = Data.FirstOrDefault();

            if (Dado != null)
                return Dado;
            else
                return default;
        }

        public bool IsSuccessStatusCode()
        {
            return HttpStatusCode == EPaySDKHttpStatusCode.OK;
        }

        #endregion

        #region BUILDERS
        public PaySDKResultVM<T> WithStatusCode(EPaySDKHttpStatusCode statusCode)
        {
            HttpStatusCode = statusCode;
            return this;
        }

        public PaySDKResultVM<T> WithMessage(string message)
        {
            Messages.Add(message);
            return this;
        }

        public PaySDKResultVM<T> WithMessages(List<string> messages)
        {
            Messages.AddRange(messages);
            return this;
        }

        /// <summary>
        /// Possibilita ajustar a variável de controle de paginação. Útil quando o retorno é apenas um objeto. 
        /// Pois, por padrão, a propriedade capacity é iniciada com o valor 4
        /// </summary>
        /// <returns></returns>
        public PaySDKResultVM<T> WithTotal(int capacity)
        {
            Total = capacity;
            return this;
        }

        public PaySDKResultVM<T> WithData(T Dado)
        {
            Data.Add(Dado);

            AtualizaTotais();

            return this;
        }

        public PaySDKResultVM<T> WithDatas(PaySDKMstiList<T> Dados)
        {
            Data.AddRange(Dados);

            //Repassando o parâmetro "Capacidade" do Array inserido na resposta do método
            Data.Capacidade = Dados.Capacidade;

            AtualizaTotais();

            return this;
        }

        private void AtualizaTotais()
        {
            Count = Data.Count;
            Total = Data.Capacidade;
        }
        #endregion
    }
}