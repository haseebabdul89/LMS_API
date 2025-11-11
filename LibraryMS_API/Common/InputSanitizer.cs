using System.Text.RegularExpressions;
using System.Web;
namespace LibraryMS_API.Common
{
    public static class InputSanitizer
    {
        // Sanitize a general string (removes HTML + trims)
        public static string SanitizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // Remove HTML tags
            string noHtml = Regex.Replace(input, "<.*?>", string.Empty);
            return HttpUtility.HtmlEncode(noHtml.Trim());
        }

        // Sanitize email
        public static string SanitizeEmail(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            input = input.Trim();
            return Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? input : string.Empty;
        }

        // Sanitize URL
        public static string SanitizeUrl(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            input = input.Trim();
            return Uri.TryCreate(input, UriKind.Absolute, out Uri uriResult) ? uriResult.ToString() : string.Empty;
        }

        // Sanitize integer
        public static int SanitizeInt(string input)
        {
            return int.TryParse(input, out int value) ? value : 0;
        }

        // Sanitize float
        public static float SanitizeFloat(string input)
        {
            return float.TryParse(input, out float value) ? value : 0f;
        }

        // Sanitize boolean
        public static bool SanitizeBool(string input)
        {
            return bool.TryParse(input, out bool result) && result;
        }

        // Remove script tags and potentially dangerous content
        public static string RemoveScripts(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            return Regex.Replace(input, @"<script[\s\S]*?>[\s\S]*?</script>", "", RegexOptions.IgnoreCase);
        }
    }
}
