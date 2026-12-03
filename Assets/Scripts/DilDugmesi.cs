// ============================================================================
// Muhtar Bey: Mahalle Postası · DilDugmesi.cs
// Mekanik: 'DİL: Türkçe' düğmesi: her tıklamada sıradaki dile geçer.
// Neden:   Ayarlar ve ESC menüsünde aynı düğmeyle dili değiştirebilmek için.
// ============================================================================

using UnityEngine;
using TMPro;

// Ek 15: "DİL: Türkçe" düğmesi. Her tıklamada sıradaki dile geçer (Ayarlar paneli ve ESC menüsü).
public class DilDugmesi : MonoBehaviour
{
    [SerializeField] TMP_Text yazi;
    [SerializeField] AudioClip tikSesi;   // ana menüde SesYoneticisi yok; orada bu tık sesi çalar
    AudioSource kaynak;

    void OnEnable()
    {
        Dil.Degisti += Yenile;
        Yenile();
    }

    void OnDisable()
    {
        Dil.Degisti -= Yenile;
    }

    public void Sonraki()
    {
        Dil.Sonraki();
        SesYoneticisi.Cal(Ses.Buton);
        if (tikSesi != null)
        {
            if (kaynak == null) { kaynak = gameObject.AddComponent<AudioSource>(); kaynak.playOnAwake = false; }
            kaynak.PlayOneShot(tikSesi, Kayit.EfektAyari);
        }
    }

    void Yenile()
    {
        if (yazi == null) yazi = GetComponentInChildren<TMP_Text>(true);
        if (yazi == null) return;
        Dil.FontuKaydet(yazi.font);
        yazi.text = Dil.Al("dil") + ":  " + Dil.Ad;
    }
}
