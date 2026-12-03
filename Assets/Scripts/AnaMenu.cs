// ============================================================================
// Muhtar Bey: Mahalle Postası · AnaMenu.cs
// Mekanik: Ana menü: Oyna / Devam Et (gün ve cüzdan bilgisiyle), Nasıl Oynanır, Ayarlar (müzik,
//          efekt, tam ekran), Yeni Oyun onayı, Çıkış (WebGL'de gizli).
// Neden:   Kayıtlı oyuna dönmek ya da sıfırdan başlamak için; dil değişince yazılar yenilenir.
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Ek 8: ana menü. Düğmeler bu scriptin metotlarına bağlı (kurulum aracı bağlar, Inspector > On Click'te görünür).
public class AnaMenu : MonoBehaviour
{
    [SerializeField] string oyunSahnesi = "SampleScene";
    [SerializeField] TMP_Text oynaText;        // "OYNA" ya da "DEVAM ET"
    [SerializeField] TMP_Text bilgiText;       // "Gün 3 · Cüzdan 830 TL"
    [SerializeField] GameObject nasilPaneli;
    [SerializeField] GameObject ayarlarPaneli;
    [SerializeField] GameObject onayPaneli;
    [SerializeField] Slider muzikSlider;
    [SerializeField] Slider efektSlider;
    [SerializeField] TMP_Text tamEkranText;
    [SerializeField] AudioSource muzikKaynak;
    [SerializeField] AudioClip tikSesi;
    [SerializeField] float muzikDuzeyi = 0.5f;
    [SerializeField] GameObject cikisDugmesi;   // Ek 16: tarayıcıda (WebGL) "çıkış" olmaz, gizlenir

    AudioSource efekt;

    void Start()
    {
        Time.timeScale = 1f;
#if UNITY_WEBGL && !UNITY_EDITOR
        if (cikisDugmesi != null) cikisDugmesi.SetActive(false);   // tarayıcı sekmesi kapatılamaz
#endif
        efekt = gameObject.AddComponent<AudioSource>();
        efekt.playOnAwake = false;
        Kapat();
        Yenile();
        if (muzikSlider != null) { muzikSlider.SetValueWithoutNotify(Kayit.MuzikAyari); muzikSlider.onValueChanged.AddListener(MuzikDegisti); }
        if (efektSlider != null) { efektSlider.SetValueWithoutNotify(Kayit.EfektAyari); efektSlider.onValueChanged.AddListener(EfektDegisti); }
        if (muzikKaynak != null) { muzikKaynak.volume = muzikDuzeyi * Kayit.MuzikAyari; if (!muzikKaynak.isPlaying) muzikKaynak.Play(); }
    }

    // Ek 15: dil değişince bu yazılar da yenilensin.
    void OnEnable() { Dil.Degisti += Yenile; }
    void OnDisable() { Dil.Degisti -= Yenile; }

    void Yenile()
    {
        bool kayit = Kayit.KayitVar;
        if (oynaText != null) oynaText.text = Dil.Al(kayit ? "devam_et" : "oyna");
        if (bilgiText != null) bilgiText.text = kayit ? Dil.Al("bilgi_kayit", Kayit.Gun, Kayit.Cuzdan) : Dil.Al("bilgi_bos");
        if (tamEkranText != null) tamEkranText.text = Dil.Al(Screen.fullScreen ? "tam_ekran_acik" : "tam_ekran_kapali");
    }

    void Tik() { if (tikSesi != null && efekt != null) efekt.PlayOneShot(tikSesi, Kayit.EfektAyari); }

    public void Oyna() { Tik(); SceneManager.LoadScene(oyunSahnesi); }

    public void YeniOyun()
    {
        Tik();
        if (!Kayit.KayitVar) { Oyna(); return; }   // kayıt yoksa sormaya gerek yok
        if (onayPaneli != null) onayPaneli.SetActive(true);
    }

    public void YeniOyunOnay() { Kayit.Sifirla(); Oyna(); }

    public void Nasil() { Tik(); if (nasilPaneli != null) nasilPaneli.SetActive(true); }
    public void Ayarlar() { Tik(); if (ayarlarPaneli != null) ayarlarPaneli.SetActive(true); }

    public void Kapat()
    {
        if (nasilPaneli != null) nasilPaneli.SetActive(false);
        if (ayarlarPaneli != null) ayarlarPaneli.SetActive(false);
        if (onayPaneli != null) onayPaneli.SetActive(false);
    }

    public void KapatSesli() { Tik(); Kapat(); }

    public void TamEkran() { Tik(); Screen.fullScreen = !Screen.fullScreen; Invoke(nameof(Yenile), 0.1f); }

    void MuzikDegisti(float v) { Kayit.MuzikAyari = v; if (muzikKaynak != null) muzikKaynak.volume = muzikDuzeyi * v; }
    void EfektDegisti(float v) { Kayit.EfektAyari = v; Tik(); }

    public void Cikis()
    {
        Tik();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // editörde Play'i durdurur
#else
        Application.Quit();
#endif
    }
}
