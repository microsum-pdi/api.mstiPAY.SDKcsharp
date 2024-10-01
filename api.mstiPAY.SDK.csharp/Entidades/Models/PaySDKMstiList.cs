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
        public int Capacidade { get; set; }

        public void WithElements(IEnumerable<T> elements)
        {
            AddRange(elements);
        }
    }
}
