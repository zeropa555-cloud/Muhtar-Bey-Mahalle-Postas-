// ============================================================================
// Muhtar Bey: Mahalle Postası · OyunMenusu.cs
// Mekanik: Oyun içi duraklatma (ESC): devam et ya da ana menüye dön. Kart ya da gün sonu açıkken
//          açılmaz.
// Neden:   Oyuncunun istediği an durabilmesi için; yarıda bırakılan günün kazancı cüzdana geçmez.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ek 8: oyun içi duraklatma (ESC). Kart ya da gün sonu açıkken (oyun zaten durmuşken) açılmaz.
public class OyunMenusu : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] string menuSahnesi = "AnaMenu";
    [SerializeField] Slider muzikSlider;   // Ek 8c: oyunun içinden ses ayarı
    [SerializeField] Slider efektSlider;

    bool acik;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
        if (muzikSlider != null)
        {
            muzikSlider.SetValueWithoutNotify(Kayit.MuzikAyari);
            muzikSlider.onValueChanged.AddListener(v => { Kayit.MuzikAyari = v; SesYoneticisi.AyarlariUygula(); });
        }
        if (efektSlider != null)
        {
            efektSlider.SetValueWithoutNotify(Kayit.EfektAyari);
            efektSlider.onValueChanged.AddListener(v => { Kayit.EfektAyari = v; SesYoneticisi.AyarlariUygula(); SesYoneticisi.Cal(Ses.Tik, 0.6f); });
        }
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null || !k.escapeKey.wasPressedThisFrame) return;
        if (acik) Devam();
        else if (Time.timeScale > 0f) Ac();
    }

    void Ac()
    {
        acik = true;
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
        SesYoneticisi.Cal(Ses.Kart);
    }

    public void Devam()
    {
        acik = false;
        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;
        SesYoneticisi.Cal(Ses.Buton);
    }

    // Yarıda bırakılan günün kazancı cüzdana geçmez (gün bitince geçer).
    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSahnesi);
    }
}
