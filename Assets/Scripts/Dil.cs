// ============================================================================
// Muhtar Bey: Mahalle Postası · Dil.cs
// Mekanik: Dil sistemi (11 dil): metinler Resources/ceviriler.txt tablosunda; ilk açılışta
//          bilgisayarın diline bakılır, eksik hücrede Türkçesi gösterilir.
// Neden:   Oyunu itch.io'da farklı ülkelerden oyunculara açmak için; Çince/Japonca için yedek
//          fontlar da burada.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

// Ek 15: Dil sistemi (11 dil).
// Bütün metinler Assets/Resources/ceviriler.txt tablosunda: ilk sütun anahtar, sonra her dil bir sütun (sekmeyle ayrılmış).
// Türkçe asıl dil; bir dilde hücre boşsa Türkçesi gösterilir. \n = satır sonu, {0} {1} = sayı / isim yeri.
// Seçilen dil PlayerPrefs'e yazılır; ilk açılışta bilgisayarın diline bakılır.
public static class Dil
{
    public static readonly string[] Kodlar = { "tr", "en", "zh", "ru", "es", "pt", "de", "fr", "ja", "ko", "az" };
    public static readonly string[] Adlar = { "Türkçe", "English", "简体中文", "Русский", "Español", "Português (BR)", "Deutsch", "Français", "日本語", "한국어", "Azərbaycanca" };

    // Dil değişince açık yazılar kendini yeniler (DilYazisi, AnaMenu, TeslimatSayaci...).
    public static event Action Degisti;

    static Dictionary<string, string[]> tablo;
    static Dictionary<string, string> turkceden;   // kurulum aracı için: Türkçe metin -> anahtar
    static int sira = -1;
    static readonly HashSet<TMP_FontAsset> fontlar = new HashSet<TMP_FontAsset>();

    public static int Sira { get { Hazirla(); return sira; } }
    public static string Kod => Kodlar[Sira];
    public static string Ad => Adlar[Sira];

    public static string Al(string anahtar)
    {
        Hazirla();
        if (anahtar != null && tablo.TryGetValue(anahtar, out var d))
            return string.IsNullOrEmpty(d[sira]) ? d[0] : d[sira];
        return anahtar;
    }

    public static string Al(string anahtar, params object[] degerler)
    {
        try { return string.Format(Al(anahtar), degerler); }
        catch (FormatException) { return Al(anahtar); }
    }

    public static bool VarMi(string anahtar) { Hazirla(); return anahtar != null && tablo.ContainsKey(anahtar); }

    // Kurulum aracı: sahnedeki sabit Türkçe yazının anahtarını bulur (yoksa null).
    public static string TurkceAnahtar(string metin)
    {
        Hazirla();
        return metin != null && turkceden.TryGetValue(metin, out var a) ? a : null;
    }

    public static void Ayarla(int yeni)
    {
        Hazirla();
        sira = (yeni % Kodlar.Length + Kodlar.Length) % Kodlar.Length;
        PlayerPrefs.SetString("dil", Kodlar[sira]);
        PlayerPrefs.Save();
        foreach (var f in fontlar) FontSirasi(f);
        Degisti?.Invoke();
    }

    public static void Sonraki() { Ayarla(Sira + 1); }

    // Yedek fontların sırası: Çincede ZCOOL önce, diğerlerinde M PLUS (Japonca kanji Japon biçimiyle çıksın).
    public static void FontuKaydet(TMP_FontAsset f)
    {
        if (f != null && fontlar.Add(f)) FontSirasi(f);
    }

    static void FontSirasi(TMP_FontAsset f)
    {
        var liste = f.fallbackFontAssetTable;
        if (liste == null || liste.Count < 2) return;
        string onde = Kod == "zh" ? "ZCOOL" : "MPLUS";
        int i = liste.FindIndex(x => x != null && x.name.Contains(onde));
        if (i <= 0) return;
        var fa = liste[i];
        liste.RemoveAt(i);
        liste.Insert(0, fa);
        TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, f);
    }

    static void Hazirla()
    {
        if (tablo != null) return;
        tablo = new Dictionary<string, string[]>();
        turkceden = new Dictionary<string, string>();
        var ta = Resources.Load<TextAsset>("ceviriler");
        if (ta != null)
        {
            int[] sutun = null;
            foreach (var ham in ta.text.Split('\n'))
            {
                var satir = ham.TrimEnd('\r');
                if (satir.Length == 0) continue;
                var p = satir.Split('\t');
                if (sutun == null)   // ilk satır: dil kodları
                {
                    sutun = new int[Kodlar.Length];
                    for (int i = 0; i < Kodlar.Length; i++) sutun[i] = Array.IndexOf(p, Kodlar[i]);
                    continue;
                }
                var d = new string[Kodlar.Length];
                for (int i = 0; i < Kodlar.Length; i++)
                    d[i] = sutun[i] > 0 && sutun[i] < p.Length ? Coz(p[sutun[i]]) : "";
                tablo[p[0]] = d;
                if (!string.IsNullOrEmpty(d[0]) && !turkceden.ContainsKey(d[0])) turkceden[d[0]] = p[0];
            }
        }
        else Debug.LogWarning("[Dil] Resources/ceviriler.txt bulunamadı; metinler anahtar olarak görünecek.");

        sira = Array.IndexOf(Kodlar, PlayerPrefs.GetString("dil", ""));
        if (sira < 0) sira = Array.IndexOf(Kodlar, SistemDili());
        if (sira < 0) sira = 0;
    }

    static string SistemDili()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Turkish: return "tr";
            case SystemLanguage.ChineseSimplified:
            case SystemLanguage.ChineseTraditional:
            case SystemLanguage.Chinese: return "zh";
            case SystemLanguage.Russian: return "ru";
            case SystemLanguage.Spanish: return "es";
            case SystemLanguage.Portuguese: return "pt";
            case SystemLanguage.German: return "de";
            case SystemLanguage.French: return "fr";
            case SystemLanguage.Japanese: return "ja";
            case SystemLanguage.Korean: return "ko";
            default: return "en";
        }
    }

    // Tablodaki "\n" -> satır sonu, "\\" -> ters bölü.
    static string Coz(string s)
    {
        if (s.IndexOf('\\') < 0) return s;
        var sb = new StringBuilder(s.Length);
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '\\' && i + 1 < s.Length)
            {
                char c = s[++i];
                sb.Append(c == 'n' ? '\n' : c);
            }
            else sb.Append(s[i]);
        }
        return sb.ToString();
    }
}
