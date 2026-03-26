using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKFaturaViewModel
    {
        /// <summary> 
        /// Atributo identificador da fatura 
        /// </summary> 
        public string IdFatura { get; set; }

        /// <summary>
        /// Descrição da fatura. Texto livre informativo para o pagador
        /// </summary>
        public string Descricao { get; set; }

        /// <summary> 
        /// Data de vencimento da fatura (formato "yyyy-MM-dd") 
        /// </summary> 
        public string Vencimento { get; set; }

        /// <summary> 
        /// Valor da fatura (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15750" => "R$ 157,50"</para> 
        /// <para>Ex.: "19900" => "R$ 199,00"</para> 
        /// </summary> 
        public int Valor { get; set; }

        /// <summary>
        /// Valor original acrescido de multa e juros (ValorOriginal + ValorMulta + ValorJuro)
        /// </summary>
        public int ValorAtualizado { get; set; }

        [ComVisible(false)]
        public void AplicaMultaJuros(PaySDKPagamentoOpcoesViewModel opcoes)
        {
            if (IsInvalidJurosMulta(opcoes)) return;

            // Cálculo dos dias vencidos
            DateTime dataAtual = DateTime.Now;
            DateTime dataVencimento = DateTime.ParseExact(Vencimento, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            int diasVencidos = (dataAtual - dataVencimento).Days;

            // Converte o valor para decimal considerando os dois últimos dígitos como centavos
            decimal valorOriginal = Valor / 100m;

            // Converte os valores de multa e juro para decimais (por exemplo, 200 para 2.00%)
            decimal taxaMulta = 0;
            decimal taxaJuro = 0;

            if (!string.IsNullOrEmpty(opcoes?.Multa?.Porcentagem))
                taxaMulta = int.Parse(opcoes.Multa.Porcentagem) / 100m;

            if (!string.IsNullOrEmpty(opcoes?.Juro?.Porcentagem))
                taxaJuro = int.Parse(opcoes.Juro.Porcentagem) / 100m / 30m;

            // Calcula o valor da multa e do juro
            decimal valorMulta = 0;
            if (taxaMulta > 0)
            {
                // Só inclui a multa, se a data atual for maior ou igual à data de aplicação da multa
                DateTime dataMulta = dataVencimento.AddDays(double.Parse(opcoes?.Multa?.Dias ?? "0"));
                
                if (DateTime.Now.Date >= dataMulta)
                {
                    valorMulta = valorOriginal * (taxaMulta / 100);
                }
            }

            decimal valorJuro = 0;

            if (taxaJuro > 0)
            {
                valorJuro = (valorOriginal * (taxaJuro / 100)) * diasVencidos;
            }

            // Atualiza o valor atualizado com o valor original, multa e juro
            ValorAtualizado = (int)((valorOriginal + valorMulta + valorJuro) * 100);
        }

        [ComVisible(false)]
        public bool IsInvalidJurosMulta(PaySDKPagamentoOpcoesViewModel opcoes)
        {
            if (opcoes == null) return true;

            var juro = opcoes.Juro?.Porcentagem;
            var multa = opcoes.Multa?.Porcentagem;

            int juroValor = string.IsNullOrEmpty(juro) ? 0 : int.Parse(juro);
            int multaValor = string.IsNullOrEmpty(multa) ? 0 : int.Parse(multa);

            return juroValor == 0 && multaValor == 0;
        }
    }
}