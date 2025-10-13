using System.Net.NetworkInformation;
using static System.Net.Mime.MediaTypeNames;

namespace AiProviderContracts.Interfaces
{
    public interface IAiProvider
    {
        /// <summary>
        ///  send a prompt to the AI provider and return the content of the answer.<br/>
        ///  Important Note!! ---- you need to add api key to environment variables ----<br/>
        /// </summary>
        /// <param name="prompt">the prompt.</param>
        /// <param name="images">images attached as 2D byte array with their mime type.<br/>
        /// supported types are:<br/>        
        /// "image/png", "image/jpeg", "image/gif", "image/webp" (write only the suffix after image/)
        /// </param>
        /// <returns> prompt answer </returns>
        Task<string?> Prompt(string context, string prompt, (byte[], string)[]? images);
    }
}
