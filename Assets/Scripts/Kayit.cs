// ============================================================================
// Muhtar Bey: Mahalle Postası · Kayit.cs
// Mekanik: Kalıcı kayıt: gün, cüzdan, geliştirme seviyeleri ve ayarlar PlayerPrefs'te tutulur.
// Neden:   Oyun kapansa da ilerleme kalsın; geliştirmelerin etkisi tek yerden okunsun diye.
// ============================================================================

using UnityEngine;

// Ek mekanik 4: kalıcı kayıt (cüzdan + geliştirmeler).
// PlayerPrefs = Unity'nin küçük kayıt defteri; oyun kapansa da sahne yeniden yüklense de değerler kalır.
// static class = obje değil, her yerden Kayit.Cuzdan diye ulaşılan ortak araç (sahneye eklenmez).
public static class Kayit
{
    public const string Hiz = "gelistirme_hiz";
    public const string Kasko = "gelistirme_kasko";
    public const string Cay = "gelistirme_cay";
    public const string Bahsis = "gelistirme_bahsis";
    public const int EnFazlaSeviye = 3;

    public static int Cuzdan
    {
        get { return PlayerPrefs.GetInt("cuzdan", 0); }
        set { PlayerPrefs.SetInt("cuzdan", Mathf.Max(0, value)); PlayerPrefs.Save(); }
    }

    // Kaçıncı gün (1'den başlar). Gün bitince dükkândan "Yeni gün" ile artar.
    public static int Gun
    {
        get { return Mathf.Max(1, PlayerPrefs.GetInt("gun", 1)); }
        set { PlayerPrefs.SetInt("gun", Mathf.Max(1, value)); PlayerPrefs.Save(); }
    }

    // Ek 8: menü ayarları (0-1) ve kayıt durumu.
    public static float MuzikAyari { get => PlayerPrefs.GetFloat("ayar_muzik", 1f); set { PlayerPrefs.SetFloat("ayar_muzik", value); PlayerPrefs.Save(); } }
    public static float EfektAyari { get => PlayerPrefs.GetFloat("ayar_efekt", 1f); set { PlayerPrefs.SetFloat("ayar_efekt", value); PlayerPrefs.Save(); } }
    public static bool KayitVar => PlayerPrefs.HasKey("gun") || PlayerPrefs.HasKey("cuzdan");

    // Yeni oyun: gün, cüzdan, geliştirmeler sıfır (ses ayarları kalır).
    public static void Sifirla()
    {
        foreach (var k in new[] { "gun", "cuzdan", Hiz, Kasko, Cay, Bahsis }) PlayerPrefs.DeleteKey(k);
        PlayerPrefs.Save();
    }

    public static int Seviye(string anahtar) => PlayerPrefs.GetInt(anahtar, 0);

    public static void SeviyeArtir(string anahtar)
    {
        PlayerPrefs.SetInt(anahtar, Mathf.Min(Seviye(anahtar) + 1, EnFazlaSeviye));
        PlayerPrefs.Save();
    }

    // Geliştirmelerin etkisi tek yerde: dükkân yazısı da oyun da buradan okur.
    public static float HizCarpani => 1f + 0.10f * Seviye(Hiz);        // motor ayarı: seviye başı +%10 hız
    public static int KaskoBonusu => Seviye(Kasko);                      // sağlam kasko: seviye başı +1 darbe dayanır
    public static float CayCarpani => 1f + 0.15f * Seviye(Cay);         // çay termosu: seviye başı +%15 çay hızı
    public static float BahsisCarpani => 1f + 0.25f * Seviye(Bahsis);   // güler yüz: seviye başı +%25 bahşiş
}
