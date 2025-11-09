/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        21-MAR-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Text.RegularExpressions;
using System.Web;

namespace DAL_ADS.Extension
{
    public static class StringExtensions
    {
        public static string ToHTMLEncoded(this string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    string result = cleanHTML(ref txt);
                    if (result != "SUCCESS")
                        throw new Exception("ToHTMLEncoded" + result);

                    // ToHTMLEncoded-Close Tag Method
                    if (Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase))
                            throw new Exception("ToHTMLEncoded-Close Tag");
                    }

                    if (Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Invalid Input", ex);
                }
            }
            return txt;
        }
        public static string ToTextEncoded(this string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    string result = cleanHTML(ref txt);
                    if (result != "SUCCESS")
                        throw new Exception("ToHTMLEncoded" + result);

                    // ToHTMLEncoded-Close Tag Method
                    if (Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase))
                            throw new Exception("ToHTMLEncoded-Close Tag");
                    }

                    if (Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));
                    }
                    // Restrict Single Quotes and Double Quotes
                    //if (txt.Contains("\"") || txt.Contains("'"))
                    //{
                    //    txt = txt.Replace("\"", "");
                    //    txt = txt.Replace("'", "");
                    //}

                }
                catch (Exception ex)
                {
                    throw new Exception("Invalid Input", ex);
                }
            }
            return txt;
        }

        private static string cleanHTML(ref string txt)
        {
            try
            {
                while (txt.Contains("%25") | txt.Contains("%3"))
                    txt = HttpUtility.UrlDecode(txt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }

            // Match-Script - Method
            if (Regex.Matches(txt, @"<script\b[^>]*>[\s\S]*?<\/script\b[^>]*>", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return "-Match-Script";

            // Match-Atrribute - Method
            if (Regex.Matches(txt, @"(<[\s\S]*?) on.*?\=[\s\S]*(['""]*)[\s\S]*?\2([\s\S]*?>)", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return "-Match-Atrribute";

            // Prompt - Method
            if (Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase))
                    return "-Prompt";
            }

            // SRC - Method
            if (Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase))
                    return "-SRC";
            }

            // XBC - Method
            if (Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase))
                    return "-XBC";
            }

            // Document - Method
            if (Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase))
                    txt = txt.Replace(a.ToString(), a.ToString().Replace("document.", "document. "));
            }

            // Excel Method
            if (Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray() != null)
            {
                foreach (var a in Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray())
                    return "-Excel";
            }
            return "SUCCESS";
        }
    }
}
