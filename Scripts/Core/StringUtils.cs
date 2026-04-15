using System.Collections.Generic;
using UnityEngine;

public static class StringUtils
{
    public static string CleanTrim(string input)
    {
        if (input == null)
            return string.Empty;

        // Определяем все символы, которые считаются "мусорными" по краям
        char[] trimChars = new[]
        {
            ' ', '\t', '\n', '\r', '\v', '\f', '\u00A0', // обычные пробелы и неразрывный пробел
            '\u2000', '\u2001', '\u2002', '\u2003', '\u2004', '\u2005',
            '\u2006', '\u2007', '\u2008', '\u2009', '\u200A', // различные юникодные пробелы
            '\u2028', '\u2029', '\u202F', '\u205F', '\u3000', // редкие пробелы и переносы
            '\uFEFF' // BOM (Zero-width no-break space)
        };

        return input.Trim(trimChars);
    }

    public static string ToSimpleJson(Dictionary<string, object> dict)
    {
        var parts = new List<string>();
        foreach (var (k, v) in dict)
        {
            if (v is string s)
                parts.Add($"\"{k}\":\"{s}\"");
            else if (v is bool b)
                parts.Add($"\"{k}\":{b.ToString().ToLower()}");
            else
                parts.Add($"\"{k}\":{v}");
        }
        return "{" + string.Join(",", parts) + "}";
    }
}
