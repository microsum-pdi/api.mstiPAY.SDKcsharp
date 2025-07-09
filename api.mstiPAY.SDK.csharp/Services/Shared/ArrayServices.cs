using System;

namespace api.mstiPAY.SDKcsharp.Services.Shared
{
    public static class ArrayServices
    {
        public static T[] AdicionarElemento<T>(T[] array, T novoElemento)
        {
            if (array == null)
            {
                array = new T[] { novoElemento };
                return array;
            }

            // Cria um novo array com tamanho um a mais que o original
            T[] novoArray = new T[array.Length + 1];

            // Copia os elementos do array original para o novo array
            Array.Copy(array, novoArray, array.Length);

            // Adiciona o novo elemento à última posição do novo array
            novoArray[novoArray.Length - 1] = novoElemento;

            return novoArray;
        }
    }
}
