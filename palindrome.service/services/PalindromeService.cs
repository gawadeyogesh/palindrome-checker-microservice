using palindrome.service.schema;
using System.Text;

namespace palindrome.service.services
{
    public class PalindromeService
    {
        public PalindromeResponse Check(string input)
        {
            // Assume controller already validated null/empty.
            // Still defensive:
            input ??= string.Empty;

            // 1) Palindrome check ignoring case/spaces/punctuation
            var cleaned = NormalizeForPalindromeCheck(input);
            bool isPalindrome = cleaned.Length > 0 && IsPalindrome(cleaned);

            // 2) Longest palindromic substring in the *original* text
            // If you want case-insensitive longest substring, tell me.
            string longest = FindLongestPalindrome(input);

            return new PalindromeResponse
            {
                Text = input,
                IsPalindrome = isPalindrome,
                LongestPalindrome = longest,
                Length = longest.Length
            };
        }

        private static string NormalizeForPalindromeCheck(string input)
        {
            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c))
                    sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        private static bool IsPalindrome(string s)
        {
            int i = 0, j = s.Length - 1;
            while (i < j)
            {
                if (s[i] != s[j]) return false;
                i++; j--;
            }
            return true;
        }

        private static string FindLongestPalindrome(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            if (s.Length == 1) return s;

            int start = 0, maxLen = 1;

            for (int i = 0; i < s.Length; i++)
            {
                ExpandAroundCenter(s, i, i, ref start, ref maxLen);       // odd
                ExpandAroundCenter(s, i, i + 1, ref start, ref maxLen);   // even
            }

            return s.Substring(start, maxLen);
        }

        private static void ExpandAroundCenter(string s, int l, int r, ref int start, ref int maxLen)
        {
            while (l >= 0 && r < s.Length && s[l] == s[r])
            {
                int len = r - l + 1;
                if (len > maxLen)
                {
                    start = l;
                    maxLen = len;
                }
                l--;
                r++;
            }
        }
    }
}
