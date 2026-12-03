// ============================================================================
// Muhtar Bey: Mahalle Postası · GelistirmeDukkani.cs
// Mekanik: Kendi eklediğimiz mekanik: gün sonu geliştirme ekranı; 4 kart (Motor Ayarı, Sağlam
//          Kasko, Çay Termosu, Güler Yüz) tıkla ya da 1-4 ile alınır.
// Neden:   Kazanılan paranın bir anlamı olsun ve oyuncu her gün biraz güçlensin diye (oyun döngüsü:
//          dağıt → kazan → geliştir).
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Ek mekanik 4-5: gün sonu geliştirme ekranı.
// GunDongusu gün bitince Ac() çağırır. 4 kart: tıkla ya da 1-4 ile al; Boşluk/Enter ya da düğme = yeni gün.
// Bu script "Gun Sonu Ekrani" panelinin üzerinde durur; panel oyunda kapalı başlar.
public class GelistirmeDukkani : MonoBehaviour
{
    [System.Serializable]
    public class Gelistirme
    {
        public string anahtar;     // Kayit'taki ad (gelistirme_hiz ...)
        public string ad;
        public string etki;        // seviye başına ne kazandırır
        public int[] fiyatlar;     // 1., 2., 3. seviyenin fiyatı
    }

    // Bir kartın ekrandaki parçaları (kurulum aracı bağlar; elle de sürükleyebilirsin).
    [System.Serializable]
    public class KartUI
    {
        public TMP_Text adText;
        public TMP_Text etkiText;
        public TMP_Text seviyeText;
        public TMP_Text fiyatText;
        public Button alButon;
    }

    [SerializeField] Gelistirme[] gelistirmeler =
    {
        new Gelistirme { anahtar = Kayit.Hiz,    ad = "Motor Ayarı",  etki = "Hız +%10",           fiyatlar = new[] { 150, 300, 500 } },
        new Gelistirme { anahtar = Kayit.Kasko,  ad = "Sağlam Kasko", etki = "+1 darbe dayanır",   fiyatlar = new[] { 120, 250, 400 } },
        new Gelistirme { anahtar = Kayit.Cay,    ad = "Çay Termosu",  etki = "Çay hızı +%15",      fiyatlar = new[] { 100, 200, 350 } },
        new Gelistirme { anahtar = Kayit.Bahsis, ad = "Güler Yüz",    etki = "Bahşiş +%25",        fiyatlar = new[] { 150, 300, 500 } },
    };

    [SerializeField] KartUI[] kartlar = new KartUI[4];
    [SerializeField] TMP_Text baslikText;
    [SerializeField] TMP_Text ozetText;
    [SerializeField] TMP_Text cuzdanText;
    [SerializeField] TMP_Text mesajText;
    [SerializeField] Button yeniGunButon;

    static readonly Color yetiyor = new Color(0.25f, 0.55f, 0.28f);
    static readonly Color yetmiyor = new Color(0.75f, 0.22f, 0.18f);

    bool baglandi;
    int gun;

    public void Ac(int gunNo, string ozet)
    {
        gun = gunNo;
        gameObject.SetActive(true);
        ButonlariBagla();
        if (baslikText != null) baslikText.text = Dil.Al("gun_bitti", gun);
        if (ozetText != null) ozetText.text = ozet;
        if (mesajText != null) mesajText.text = Dil.Al("dukkan_ipucu");
        Yaz();
    }

    // Düğmelere tıklanınca ne olacağını kodla bağlıyoruz (Inspector'daki OnClick listesine gerek yok).
    void ButonlariBagla()
    {
        if (baglandi) return;
        baglandi = true;
        for (int i = 0; i < kartlar.Length; i++)
        {
            int no = i;   // döngü değişkenini kopyala; yoksa bütün düğmeler son i'yi kullanır
            if (kartlar[i] != null && kartlar[i].alButon != null) kartlar[i].alButon.onClick.AddListener(() => SatinAl(no));
        }
        if (yeniGunButon != null) yeniGunButon.onClick.AddListener(YeniGun);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) SatinAl(0);
        else if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) SatinAl(1);
        else if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) SatinAl(2);
        else if (k.digit4Key.wasPressedThisFrame || k.numpad4Key.wasPressedThisFrame) SatinAl(3);
        else if (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) YeniGun();
    }

    void SatinAl(int i)
    {
        if (i >= gelistirmeler.Length) return;
        var g = gelistirmeler[i];
        int sv = Kayit.Seviye(g.anahtar);
        if (SonSeviye(g, sv)) { Mesaj(Dil.Al("son_seviyede", Ad(g))); return; }
        int fiyat = g.fiyatlar[sv];
        if (Kayit.Cuzdan < fiyat) { Mesaj(Dil.Al("para_yetmiyor", Ad(g), fiyat)); SesYoneticisi.Cal(Ses.Yanlis); return; }

        Kayit.Cuzdan -= fiyat;
        Kayit.SeviyeArtir(g.anahtar);
        SesYoneticisi.Cal(Ses.Satin);   // Ek 7: ses
        Mesaj(Dil.Al("alindi", Ad(g)));
        Debug.Log("Geliştirme: " + g.ad + " seviye " + (sv + 1));
        Yaz();
    }

    void YeniGun()
    {
        SesYoneticisi.Cal(Ses.Buton);   // Ek 7: ses (sahne yüklenince kesilebilir)
        Kayit.Gun = gun + 1;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static bool SonSeviye(Gelistirme g, int sv) => sv >= Kayit.EnFazlaSeviye || sv >= g.fiyatlar.Length;

    // Ek 15: geliştirme adı ve etkisi seçili dilde ("gelistirme_hiz" -> "g_hiz_ad" / "g_hiz_etki"); tabloda yoksa Inspector'daki.
    static string Ad(Gelistirme g) => Ceviri(g, "_ad", g.ad);
    static string Etki(Gelistirme g) => Ceviri(g, "_etki", g.etki);
    static string Ceviri(Gelistirme g, string son, string yedek)
    {
        string k = "g_" + (g.anahtar ?? "").Replace("gelistirme_", "") + son;
        return Dil.VarMi(k) ? Dil.Al(k) : yedek;
    }

    void Mesaj(string yazi)
    {
        if (mesajText != null) mesajText.text = yazi;
    }

    void Yaz()
    {
        if (cuzdanText != null) cuzdanText.text = Dil.Al("cuzdan", Kayit.Cuzdan);
        for (int i = 0; i < kartlar.Length && i < gelistirmeler.Length; i++)
        {
            var ui = kartlar[i];
            if (ui == null) continue;
            var g = gelistirmeler[i];
            int sv = Kayit.Seviye(g.anahtar);
            bool son = SonSeviye(g, sv);
            bool alinir = !son && Kayit.Cuzdan >= g.fiyatlar[sv];

            if (ui.adText != null) ui.adText.text = Ad(g);
            if (ui.etkiText != null) ui.etkiText.text = Etki(g);
            if (ui.seviyeText != null) ui.seviyeText.text = Dil.Al("seviye", sv, Kayit.EnFazlaSeviye);
            if (ui.alButon != null)
            {
                var alYazi = ui.alButon.GetComponentInChildren<TMP_Text>(true);
                if (alYazi != null) alYazi.text = Dil.Al("al") + "  [" + (i + 1) + "]";
            }
            if (ui.fiyatText != null)
            {
                ui.fiyatText.text = son ? Dil.Al("son_seviye") : g.fiyatlar[sv] + " TL";
                ui.fiyatText.color = son ? Color.gray : (alinir ? yetiyor : yetmiyor);
            }
            if (ui.alButon != null) ui.alButon.interactable = alinir;
        }
    }
}
