// ============================================================================
// Muhtar Bey: Mahalle Postası · GunDongusu.cs
// Mekanik: Kendi eklediğimiz mekanik: her gün 09:00-18:00 mesai; süre biterse ya da tüm koliler
//          dağıtılırsa gün biter, kazanç cüzdana geçer. Her gün mesai ve teslim süreleri biraz
//          daralır.
// Neden:   Tek seferlik bir seviye yerine tekrar oynanır bir döngü ve yavaş artan zorluk için.
// ============================================================================

using UnityEngine;
using TMPro;

// Ek mekanik 5: Gün döngüsü.
// Her gün bir mesai: saat 09:00'dan 18:00'e akar (gerçekte ilk gün 3 dakika).
// Saat biterse ya da bütün paketler erken dağıtılırsa gün biter -> kazanç cüzdana -> geliştirme ekranı.
// Her yeni gün biraz daha zor: mesai kısalır, teslimat süreleri daralır.
public class GunDongusu : MonoBehaviour
{
    [Header("Mesai süresi (gerçek saniye)")]
    [SerializeField] float ilkGunSuresi = 180f;    // 1. gün 3 dakika
    [SerializeField] float gunBasiAzalma = 10f;    // her gün 10 sn kısalır
    [SerializeField] float enKisaSure = 100f;      // daha da kısalmaz

    [Header("Oyundaki saat")]
    [SerializeField] int baslangicSaati = 9;
    [SerializeField] int bitisSaati = 18;

    [Header("Bağlantılar")]
    [SerializeField] TMP_Text saatText;
    [SerializeField] TeslimatSayaci sayaci;
    [SerializeField] GelistirmeDukkani dukkan;

    public int Gun { get; private set; }
    public bool Bitti { get; private set; }

    // TeslimatSayaci bununla teslimat süresini çarpar: her gün %5 daralır, en fazla %30.
    public float SureZorlugu => Mathf.Max(0.7f, 1f - 0.05f * (Gun - 1));

    float mesaiSuresi;
    float kalan;

    // Awake, Start'lardan önce çalışır: TeslimatSayaci.Start'ta Gun hazır olsun.
    void Awake()
    {
        Time.timeScale = 1f;   // önceki günün ekranından donmuş kalmasın
        Gun = Kayit.Gun;
        mesaiSuresi = Mathf.Max(enKisaSure, ilkGunSuresi - gunBasiAzalma * (Gun - 1));
        kalan = mesaiSuresi;
    }

    void Update()
    {
        if (Bitti) return;
        kalan -= Time.deltaTime;   // kart açıkken Time.timeScale = 0, saat de durur
        SaatiYaz();
        if (kalan <= 0f) GunuBitir(false);
    }

    void SaatiYaz()
    {
        if (saatText == null) return;
        float oran = 1f - Mathf.Clamp01(kalan / mesaiSuresi);   // 0 = sabah, 1 = akşam
        int dakika = Mathf.FloorToInt(baslangicSaati * 60 + oran * (bitisSaati - baslangicSaati) * 60);
        dakika -= dakika % 10;   // 10'ar dakika atlasın, saniye saniye titremesin
        saatText.text = Dil.Al("saat", Gun, (dakika / 60).ToString("00") + ":" + (dakika % 60).ToString("00"));
        saatText.color = oran > 0.8f ? new Color(1f, 0.4f, 0.35f) : Color.white;   // son saatler kırmızı
    }

    // TeslimatSayaci: bütün müşteriler bitti (kart da kapandı).
    public void HepsiTeslimEdildi()
    {
        if (!Bitti) GunuBitir(true);
    }

    void GunuBitir(bool hepsiBitti)
    {
        Bitti = true;
        int erkenBonus = hepsiBitti ? Mathf.RoundToInt(Mathf.Max(0f, kalan)) : 0;   // kalan her saniye 1 TL
        if (sayaci != null && erkenBonus > 0) sayaci.ParaEkle(erkenBonus);

        int kazanc = sayaci != null ? sayaci.Para : 0;
        Kayit.Cuzdan += kazanc;

        string ozet = (sayaci != null ? Dil.Al("ozet_teslimat", sayaci.TeslimSayisi, sayaci.ToplamMusteri) : "")
                    + Dil.Al("ozet_kazanc", kazanc)
                    + (erkenBonus > 0 ? Dil.Al("ozet_erken", erkenBonus) : "")
                    + (hepsiBitti ? "" : "\n<size=80%>" + Dil.Al("ozet_mesai") + "</size>");

        if (saatText != null) saatText.text = Dil.Al("saat", Gun, bitisSaati + ":00");
        SesYoneticisi.Cal(Ses.GunBitti);   // Ek 7: ses
        Time.timeScale = 0f;   // dünya donar; dükkân gerçek zamanla çalışır
        if (dukkan != null) dukkan.Ac(Gun, ozet);
        Debug.Log("Gün " + Gun + " bitti. Kazanç: " + kazanc + " TL, cüzdan: " + Kayit.Cuzdan + " TL");
    }
}
