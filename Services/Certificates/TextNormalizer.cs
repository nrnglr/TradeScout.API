using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TradeScout.API.Services.Certificates;

/// <summary>
/// clean_certificates.py içindeki fold() ile AYNI kuralı uygular: küçük harf + Türkçe karakterleri sadeleştirme.
/// Arama metni (SearchText) ile kullanıcı sorgusu aynı biçimde katlandığı için "yaşam" = "yasam" = "YAŞAM" eşleşir.
/// Bu iki uygulamadan birini değiştirirsen diğerini de değiştir.
/// </summary>
public static class TextNormalizer
{
    public static string Fold(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var t = s.Replace("İ", "i").Replace("I", "ı").ToLowerInvariant();
        var sb = new StringBuilder(t.Length);
        foreach (var ch in t.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(ch switch { 'ç' => 'c', 'ğ' => 'g', 'ı' => 'i', 'ö' => 'o', 'ş' => 's', 'ü' => 'u', _ => ch });
        }
        return Regex.Replace(sb.ToString().Trim(), @"\s+", " ");
    }

    public static string EscapeLike(string s) =>
        s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}