// ============================================================================
// Muhtar Bey: Mahalle Postası · MuhtarKartlari.cs
// Mekanik: Kendi eklediğimiz mekanik: teslimattan sonra kartı gösterir ve oyunu durdurur; A/sol =
//          hayır, D/sağ = evet; sonucu uygular.
// Neden:   Sürüş oyununa mahalle hikâyesi ve küçük kararlar eklemek; komşulara yardım etmek zaman
//          kaybettirir ama ödül verir.
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// Ek mekanik 2: Muhtar Bey kartı.
// Teslimattan sonra o müşterinin kartlarından biri açılır, oyun durur (Time.timeScale = 0).
// A / Sol ok = sola kaydır (hayır), D / Sağ ok = sağa kaydır (evet). Muhtar Bey'deki gibi.
// Bu script her zaman açık bir objede durur; gizlenip açılan "Kart Paneli" onun çocuğu.
public class MuhtarKartlari : MonoBehaviour
{
    [SerializeField] TeslimatKarti[] kartlar;
    [SerializeField] GameObject panel;
    [SerializeField] Image portre;
    [SerializeField] TMP_Text isimText;
    [SerializeField] TMP_Text metinText;
    [SerializeField] TMP_Text solText;
    [SerializeField] TMP_Text sagText;
    [SerializeField] TMP_Text sonucText;
    [SerializeField] TeslimatSayaci sayaci;
    [SerializeField] MotorHasari motor;
    [SerializeField] float sonucSuresi = 1.6f;   // cevaptan sonra sonuç cümlesi kaç saniye kalsın

    readonly List<TeslimatKarti> kullanilan = new List<TeslimatKarti>();
    TeslimatKarti acik;
    bool cevaplandi;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Goster(string musteriObjeAdi, Sprite yuz)
    {
        string anahtar = TeslimatSayaci.Anahtar(musteriObjeAdi);
        acik = KartSec(anahtar);
        if (acik == null || panel == null) { if (sayaci != null) sayaci.KartKapandi(); return; }

        kullanilan.Add(acik);
        cevaplandi = false;

        if (portre != null) { portre.sprite = yuz; portre.enabled = yuz != null; }
        if (isimText != null) isimText.text = TeslimatSayaci.GorunenAd(musteriObjeAdi);
        if (metinText != null) metinText.text = "\"" + Yazi(acik, "metin", acik.metin) + "\"";
        if (solText != null) solText.text = "[A]  " + Yazi(acik, "hayir", acik.hayirCevabi);
        if (sagText != null) sagText.text = Yazi(acik, "evet", acik.evetCevabi) + "  [D]";
        if (sonucText != null) sonucText.text = "";

        panel.SetActive(true);
        SesYoneticisi.Cal(Ses.Kart);   // Ek 7: ses
        Time.timeScale = 0f;   // oyun durur: süre işlemez, motor gitmez (Driver Time.deltaTime ile çarpıyor)
    }

    // Önce bu müşterinin kullanılmamış kartı, yoksa herkese açık (müşterisi boş) kart.
    TeslimatKarti KartSec(string anahtar)
    {
        var uygun = new List<TeslimatKarti>();
        foreach (var k in kartlar)
            if (k != null && !kullanilan.Contains(k) && k.musteri == anahtar) uygun.Add(k);
        if (uygun.Count == 0)
            foreach (var k in kartlar)
                if (k != null && !kullanilan.Contains(k) && string.IsNullOrEmpty(k.musteri)) uygun.Add(k);
        if (uygun.Count == 0) return null;
        return uygun[Random.Range(0, uygun.Count)];
    }

    void Update()
    {
        if (acik == null || cevaplandi || panel == null || !panel.activeSelf) return;
        var k = Keyboard.current;
        if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) Sec(false);
        else if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) Sec(true);
    }

    void Sec(bool evet)
    {
        cevaplandi = true;
        SesYoneticisi.Cal(Ses.Buton);   // Ek 7: ses
        KartEtkisi e = evet ? acik.evet : acik.hayir;

        if (sayaci != null)
        {
            if (e.para != 0) sayaci.ParaEkle(e.para);
            if (e.sureBonusu != 0f) sayaci.SureBonusuEkle(e.sureBonusu);
        }
        if (motor != null && e.hasar != 0) motor.HasarEkle(e.hasar);

        // Seçilmeyen cevabı soldur, sonucu yaz.
        if (solText != null) solText.alpha = evet ? 0.3f : 1f;
        if (sagText != null) sagText.alpha = evet ? 1f : 0.3f;
        string sonuc = Yazi(acik, evet ? "evet_sonuc" : "hayir_sonuc", e.sonuc);
        if (sonucText != null) sonucText.text = sonuc + "\n<size=80%>" + EtkiOzeti(e) + "</size>";

        StartCoroutine(Kapat());
    }

    // Oyun durmuşken normal bekleme (WaitForSeconds) hiç bitmez; gerçek saniyeyle bekliyoruz.
    IEnumerator Kapat()
    {
        yield return new WaitForSecondsRealtime(sonucSuresi);
        panel.SetActive(false);
        if (solText != null) solText.alpha = 1f;
        if (sagText != null) sagText.alpha = 1f;
        Time.timeScale = 1f;
        acik = null;
        if (sayaci != null) sayaci.KartKapandi();
    }

    // Ek 15: kart metni seçili dilde. Türkçede kartın kendi alanı kullanılır (Inspector'dan değiştirdiysen o görünür);
    // diğer dillerde ceviriler.txt'deki "kart_<dosya adı>_<parça>" satırı. Yeni kartın çevirisi yoksa Türkçesi çıkar.
    static string Yazi(TeslimatKarti k, string parca, string turkce)
    {
        if (Dil.Kod == "tr") return turkce;
        string anahtar = "kart_" + k.name + "_" + parca;
        return Dil.VarMi(anahtar) ? Dil.Al(anahtar) : turkce;
    }

    static string EtkiOzeti(KartEtkisi e)
    {
        var parcalar = new List<string>();
        if (e.para != 0) parcalar.Add((e.para > 0 ? "+" : "") + e.para + " TL");
        if (e.sureBonusu != 0f) parcalar.Add(Dil.Al("etki_sure", (e.sureBonusu > 0 ? "+" : "") + e.sureBonusu));
        if (e.hasar > 0) parcalar.Add(Dil.Al("etki_hasar", e.hasar));
        if (e.hasar < 0) parcalar.Add(Dil.Al("etki_tamir"));
        return string.Join("   ", parcalar);
    }
}
