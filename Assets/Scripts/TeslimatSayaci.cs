// ============================================================================
// Muhtar Bey: Mahalle Postası · TeslimatSayaci.cs
// Mekanik: Kendi eklediğimiz mekanik: her koli bir müşteriye gider, süre mesafeye göre hesaplanır;
//          erken teslim = bahşiş, geç kalırsan sadece taban ücret. Hedef oku müşteriyi gösterir.
// Neden:   Kurstaki 'koliyi al, bırak' döngüsüne gerilim ve karar katmak için: hızlı mı gideyim,
//          güvenli mi?
// ============================================================================

using UnityEngine;
using TMPro;

// Ek mekanik 1: Zaman + bahşiş.
// Paketi alınca bir müşteri hedef olur (paket artık "herkese" değil, ona). Süre mesafeye göre hesaplanır.
// Erken teslim = dolgun bahşiş, süre biterse müşteri küser: sadece taban ücret.
// Ok (Hedef Oku) müşteriyi gösterir; yoksa büyük haritada süre haksız olurdu.
public class TeslimatSayaci : MonoBehaviour
{
    [Header("Para")]
    [SerializeField] int tabanUcret = 50;        // her teslimatta kesin
    [SerializeField] int enFazlaBahsis = 100;    // süre hiç azalmadan teslim edersen

    [Header("Süre")]
    [SerializeField] float referansHiz = 5f;     // Driver'ın normal hızı
    [SerializeField] float sureCarpani = 2f;     // yollar dolambaçlı: düz mesafenin kaç katı süre
    [SerializeField] float ekSure = 6f;          // paketi alıp dönme payı

    [Header("Ok")]
    [SerializeField] Transform hedefOku;
    [SerializeField] float okMesafesi = 1.6f;    // ok motordan ne kadar uzakta dursun
    [SerializeField] float okGizlemeMesafesi = 3f;   // müşteriye bu kadar yaklaşınca ok kaybolur

    [Header("UI")]
    [SerializeField] TMP_Text paraText;
    [SerializeField] TMP_Text hedefText;
    [SerializeField] TMP_Text sureText;
    [SerializeField] TMP_Text mesajText;
    [SerializeField] GameObject mesajPaneli;   // Ek 6d: mesajın arkasındaki panel (mesaj yokken gizli)
    [SerializeField] MuhtarKartlari kartlar;
    [SerializeField] GunDongusu gunDongusu;   // Ek 5: gün bitişi ve zorluk

    int para;
    int teslimSayisi;
    int toplamMusteri;
    GameObject hedef;
    float kalanSure;
    float toplamSure;
    float sonrakiBonus;
    bool kustuYazildi;
    SpriteRenderer okGorseli;
    static readonly Color musteriRengi = new Color(1f, 0.82f, 0.25f);   // sarı ok: müşteriye
    static readonly Color paketRengi = new Color(0.45f, 0.8f, 1f);      // mavi ok: en yakın koliye
    bool bitti;
    float mesajBitis;
    int sonTik;   // Ek 7: son 5 saniyede her saniye tık

    // Gün sonu ekranı bunları okur.
    public int Para => para;
    public int TeslimSayisi => teslimSayisi;
    public int ToplamMusteri => toplamMusteri;

    void Start()
    {
        toplamMusteri = GameObject.FindGameObjectsWithTag("Customer").Length;
        enFazlaBahsis = Mathf.RoundToInt(enFazlaBahsis * Kayit.BahsisCarpani);   // Ek 4: güler yüz geliştirmesi
        if (hedefOku != null) okGorseli = hedefOku.GetComponent<SpriteRenderer>();
        if (gunDongusu != null) sureCarpani *= gunDongusu.SureZorlugu;   // Ek 5: her gün teslimat süresi daralır
        if (mesajText != null) mesajText.text = "";
        if (mesajPaneli != null) mesajPaneli.SetActive(false);
        hedefDurumu = 0;
        HedefYaz();
        if (sureText != null) sureText.text = "";
        ParaYaz();
    }

    // Ek 15: hedef yazısı dile göre. 0 = ilk koli, 1 = teslim, 2 = sıradaki koli, 3 = hepsi bitti.
    int hedefDurumu;
    void OnEnable() { Dil.Degisti += HedefYaz; }
    void OnDisable() { Dil.Degisti -= HedefYaz; }

    void HedefYaz()
    {
        if (hedefText == null) return;
        switch (hedefDurumu)
        {
            case 1: hedefText.text = hedef != null ? Dil.Al("hedef_teslim", GorunenAd(hedef.name)) : ""; break;
            case 2: hedefText.text = Dil.Al("hedef_siradaki"); break;
            case 3: hedefText.text = Dil.Al("hepsi_bitti"); break;
            default: hedefText.text = Dil.Al("hedef_bas"); break;
        }
    }

    // Delivery paketi alınca çağırır.
    public void PaketAlindi()
    {
        var musteriler = GameObject.FindGameObjectsWithTag("Customer");
        if (musteriler.Length == 0) return;
        hedef = musteriler[Random.Range(0, musteriler.Length)];

        float mesafe = Vector2.Distance(transform.position, hedef.transform.position);
        toplamSure = mesafe / referansHiz * sureCarpani + ekSure + sonrakiBonus;
        toplamSure = Mathf.Max(toplamSure, 8f);
        sonrakiBonus = 0f;
        kalanSure = toplamSure;
        kustuYazildi = false;

        hedefDurumu = 1;
        HedefYaz();
    }

    // Delivery: bu müşteri bizim paketin sahibi mi?
    public bool HedefMi(GameObject musteri)
    {
        return hedef == null || musteri == hedef;
    }

    public void YanlisMusteri(GameObject musteri)
    {
        Mesaj(Dil.Al("yanlis_musteri", GorunenAd(musteri.name), GorunenAd(hedef.name)));
    }

    // Delivery teslim edince çağırır (müşteri yok edilmeden hemen önce).
    public void TeslimEdildi(GameObject musteri)
    {
        float oran = toplamSure > 0f ? Mathf.Clamp01(kalanSure / toplamSure) : 0f;
        int bahsis = Mathf.RoundToInt(enFazlaBahsis * oran);
        para += tabanUcret + bahsis;
        teslimSayisi++;
        ParaYaz();

        string ad = GorunenAd(musteri.name);
        if (bahsis > 0) Mesaj(Dil.Al("odeme_bahsis", tabanUcret + bahsis, bahsis));
        else Mesaj(Dil.Al("odeme_gec", tabanUcret, ad));

        hedef = null;
        if (sureText != null) sureText.text = "";
        hedefDurumu = 2;
        HedefYaz();

        // Müşteri bu karenin sonunda yok olacak; o yüzden "kalan - 1".
        bitti = GameObject.FindGameObjectsWithTag("Customer").Length - 1 <= 0;

        var sr = musteri.GetComponent<SpriteRenderer>();
        if (kartlar != null) kartlar.Goster(musteri.name, sr != null ? sr.sprite : null);
        else KartKapandi();
    }

    // Kart kapanınca (ya da kart yoksa hemen) çağrılır.
    // Ek 5: bütün paketler bittiyse günü erken bitir (kazanç cüzdana GunDongusu'nda geçer).
    public void KartKapandi()
    {
        if (!bitti) return;
        hedefDurumu = 3;
        HedefYaz();
        if (hedefOku != null) hedefOku.gameObject.SetActive(false);
        if (gunDongusu != null) gunDongusu.HepsiTeslimEdildi();
    }

    // Kartların etkileri:
    public void ParaEkle(int miktar) { para += miktar; ParaYaz(); }
    public void SureBonusuEkle(float saniye) { sonrakiBonus += saniye; }

    void Update()
    {
        if (gunDongusu != null && gunDongusu.Bitti)
        {
            if (hedefOku != null) hedefOku.gameObject.SetActive(false);
            return;
        }

        if (mesajText != null && mesajText.text != "" && Time.time > mesajBitis)
        {
            mesajText.text = "";
            if (mesajPaneli != null) mesajPaneli.SetActive(false);
        }

        if (hedef == null)
        {
            // Ek: çanta boşken ok en yakın koliyi gösterir (mavi).
            if (!bitti) OkuGoster(EnYakinKoli(), paketRengi);
            return;
        }

        kalanSure -= Time.deltaTime;
        if (sureText != null)
        {
            if (kalanSure > 0f)
            {
                sureText.text = Dil.Al("sure", Mathf.CeilToInt(kalanSure));
                int saniye = Mathf.CeilToInt(kalanSure);
                if (saniye <= 5 && saniye != sonTik) { sonTik = saniye; SesYoneticisi.Cal(Ses.Tik, 0.7f); }
                sureText.color = kalanSure < 5f ? new Color(1f, 0.4f, 0.35f) : Color.white;
            }
            else
            {
                sureText.text = Dil.Al("sure_doldu");
                sureText.color = new Color(1f, 0.4f, 0.35f);
            }
        }
        if (kalanSure <= 0f && !kustuYazildi)
        {
            kustuYazildi = true;
            SesYoneticisi.Cal(Ses.Uyari);   // Ek 7: ses
            Mesaj(Dil.Al("kustu", GorunenAd(hedef.name)));
        }

        OkuGoster(hedef.transform, musteriRengi);
    }

    // Ok: motorun etrafında, hedefe doğru. Ok görseli yukarı bakıyor, o yüzden -90.
    void OkuGoster(Transform neye, Color renk)
    {
        if (hedefOku == null) return;
        if (neye == null) { hedefOku.gameObject.SetActive(false); return; }

        Vector2 fark = neye.position - transform.position;
        bool yakin = fark.magnitude < okGizlemeMesafesi;
        hedefOku.gameObject.SetActive(!yakin);
        if (yakin) return;

        if (okGorseli != null) okGorseli.color = renk;
        Vector2 yon = fark.normalized;
        hedefOku.position = (Vector2)transform.position + yon * okMesafesi;
        float aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg;
        hedefOku.rotation = Quaternion.Euler(0f, 0f, aci - 90f);
    }

    // "Package" etiketli kolilerden motora en yakını (yoksa null).
    Transform EnYakinKoli()
    {
        Transform enYakin = null;
        float enKisa = float.MaxValue;
        foreach (var koli in GameObject.FindGameObjectsWithTag("Package"))
        {
            float d = (koli.transform.position - transform.position).sqrMagnitude;
            if (d < enKisa) { enKisa = d; enYakin = koli.transform; }
        }
        return enYakin;
    }

    void ParaYaz()
    {
        if (paraText != null) paraText.text = para + " TL";
    }

    void Mesaj(string yazi)
    {
        if (mesajText == null) return;
        mesajText.text = yazi;
        if (mesajPaneli != null) mesajPaneli.SetActive(true);
        mesajBitis = Time.time + 3f;
    }

    // "Musteri (Ayse Teyze)" -> "Ayşe Teyze". Obje adları Türkçe harfsiz, ekranda düzgün görünsün.
    // Ek 15: isim de dile göre (ceviriler.txt'de "ad_Ayse Teyze"); tabloda yoksa eski Türkçe hali.
    public static string GorunenAd(string objeAdi)
    {
        string ad = Anahtar(objeAdi);
        if (Dil.VarMi("ad_" + ad)) return Dil.Al("ad_" + ad);
        switch (ad)
        {
            case "Ayse Teyze": return "Ayşe Teyze";
            case "Kapici Rasim": return "Kapıcı Rasim";
            case "Eczaci Selma": return "Eczacı Selma";
            default: return ad;
        }
    }

    // Parantez içini alır: kartlardaki "musteri" alanı bununla eşleşir.
    public static string Anahtar(string objeAdi)
    {
        int a = objeAdi.IndexOf('(');
        int b = objeAdi.LastIndexOf(')');
        if (a >= 0 && b > a) return objeAdi.Substring(a + 1, b - a - 1).Trim();
        return objeAdi;
    }
}
