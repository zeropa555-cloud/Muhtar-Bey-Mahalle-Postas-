using UnityEngine;
using TMPro;

// Ek 15: Sabit bir yazıyı (düğme, başlık, Nasıl Oynanır...) seçili dile çevirir.
// Kurulum aracı Türkçe yazıya bakıp anahtarı kendisi bağlar; elle de anahtar yazabilirsin (Assets/Resources/ceviriler.txt).
[RequireComponent(typeof(TMP_Text))]
public class DilYazisi : MonoBehaviour
{
    [SerializeField] string anahtar;
    TMP_Text yazi;

    public string Anahtar
    {
        get => anahtar;
        set { anahtar = value; Yenile(); }
    }

    void OnEnable()
    {
        Dil.Degisti += Yenile;
        Yenile();
    }

    void OnDisable()
    {
        Dil.Degisti -= Yenile;
    }

    void Yenile()
    {
        if (yazi == null) yazi = GetComponent<TMP_Text>();
        if (yazi == null || string.IsNullOrEmpty(anahtar)) return;
        Dil.FontuKaydet(yazi.font);
        yazi.text = Dil.Al(anahtar);
    }
}
