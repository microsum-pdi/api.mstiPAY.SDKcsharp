using Microsoft.AspNetCore.Http;

namespace api.mstiPAY.SDK.csharp.Services.Shared
{
    public static class PaySDKFileServices
    {
        /// <summary>
        /// Retorna um array de bytes de um objeto IFormFile
        /// </summary>
        /// <returns></returns>
        public static byte[] getByteArray(IFormFile file)
        {
            using (var memoryStream = new MemoryStream())
            {
                file.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }

        /// <summary>
        /// Retorna a string base64 de um objeto IFormFile
        /// </summary>
        /// <returns></returns>
        public static string getBase64(IFormFile file)
        {
            return Convert.ToBase64String(getByteArray(file));
        }
    }
}