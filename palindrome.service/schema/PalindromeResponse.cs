using System.Text.Json.Serialization;

namespace palindrome.service.schema
{
    public class PalindromeResponse
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("isPalindrome")]
        public bool IsPalindrome { get; set; }

        [JsonPropertyName("longestPalindrome")]
        public string LongestPalindrome { get; set; } = string.Empty;

        [JsonPropertyName("length")]
        public int Length { get; set; }
    }
}
