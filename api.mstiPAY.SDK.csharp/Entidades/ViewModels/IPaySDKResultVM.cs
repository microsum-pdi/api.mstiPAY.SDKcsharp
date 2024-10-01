using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public interface IPaySDKResultVM<T>
    {
        /// <summary>
        /// Código HTTP da resposta para a requisição
        /// </summary>
        [JsonProperty(Order = 0)]
        EPaySDKHttpStatusCode HttpStatusCode { get; }

        /// <summary> 
        /// Lista de mensagens de erros, alertas ou informações
        /// </summary>
        [JsonProperty(Order = 1)]
        List<string> Messages { get; }

        /// <summary> 
        /// Quantidade total de registros sendo retornados nesta requisição
        /// 
        /// <para>Utilizado para controles de paginação</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        int Count { get; }

        /// <summary> 
        /// Quantidade total de registros existentes no repositório, que atendem aos critérios de pesquisa
        /// 
        /// <para>Utilizado para controles de paginação</para> 
        /// </summary> 
        [JsonProperty(PropertyName = "@odata.count", Order = 3)]
        int Total { get; }

        /// <summary> 
        /// Lista de informações solicitadas
        /// 
        /// <para>Mesmo quando for solicitado apenas um recurso, será devolvido em uma lista</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        PaySDKMstiList<T> Data { get; }

        PaySDKResultVM<T> WithStatusCode(EPaySDKHttpStatusCode statusCode);

        PaySDKResultVM<T> WithMessage(string message);

        PaySDKResultVM<T> WithMessages(List<string> messages);

        PaySDKResultVM<T> WithTotal(int capacity);

        PaySDKResultVM<T> WithData(T Dado);

        PaySDKResultVM<T> WithDatas(PaySDKMstiList<T> Dados);

        bool IsSuccessStatusCode();

        T GetFirstData();
    }
}