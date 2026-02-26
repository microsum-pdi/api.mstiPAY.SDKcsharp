using Newtonsoft.Json;
using System.Collections.Generic;

namespace api.mstiPAY.SDK.csharp.Entidades.Models
{
    public class PaySDKMstiList<T>: List<T>
    {
        /// <summary> 
        /// Quantidade total de registros que a lista poderá obter
        /// 
        /// <para>Utilizado para controles de paginação</para> 
        /// </summary> 
        [JsonIgnore]
        public int Capacidade { get; set; }

        public PaySDKMstiList() { }

        public PaySDKMstiList(IEnumerable<T> elements, int capacidade = 0)
        {
            AddRange(elements);
            Capacidade = capacidade;
        }

        public void WithElements(IEnumerable<T> elements, int capacidade = 0)
        {
            AddRange(elements);
            Capacidade = capacidade;
        }
    }
}
