using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public static class InputValidationHelper
    {
        public static bool NotContainHtmlOrScripts(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;

            // Basic HTML tag pattern (any tags)
            var htmlTagPattern = @"<.*?>";
            // Script tags specifically
            var scriptPattern = @"<script.*?>.*?</script>";
            // Some common SQL keywords that could be dangerous
            string[] sqlKeywords = { "SELECT", "INSERT", "DELETE", "UPDATE", "DROP", "ALTER", "--", ";" };

            // Check if input contains html or script tags
            bool hasHtmlTags = Regex.IsMatch(input, htmlTagPattern, RegexOptions.IgnoreCase);
            bool hasScriptTags = Regex.IsMatch(input, scriptPattern, RegexOptions.IgnoreCase);

            // Check for SQL keywords (case-insensitive)
            bool hasSqlKeywords = false;
            foreach (var keyword in sqlKeywords)
            {
                if (input.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hasSqlKeywords = true;
                    break;
                }
            }

            return !hasHtmlTags && !hasScriptTags && !hasSqlKeywords;
        }
    }
}
