using System.Text.Json.Serialization;

namespace palindrome.service.schema
{
    public class PalindromeRequest
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
