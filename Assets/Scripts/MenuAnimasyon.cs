// ============================================================================
// Muhtar Bey: Mahalle Postası · MenuAnimasyon.cs
// Mekanik: Ana menünün hareketli arka planı: parallax katmanlar, süzülen bulutlar, yoldan geçen
//          motor, uçan kuş, nefes alan başlık.
// Neden:   Animator kullanmadan, kodla canlı ve hafif bir menü; oyunun mahalle havasını ilk ekranda
//          vermek için.
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Ek 8: ana menünün hareketli arka planı. Hepsi kodla (Animator yok):
// katmanlar farklı hızda kayar (parallax), bulutlar süzülür, güneş hafif salınır,
// motor ara ara yoldan geçer, kuş kanat çırparak uçar, başlık nefes alır, düğmeler sırayla belirir.
public class MenuAnimasyon : MonoBehaviour
{
    [System.Serializable]
    public class Katman { public RawImage gorsel; public float hiz = 0.02f; }   // hız: saniyede doku genişliği oranı

    [SerializeField] Katman[] katmanlar;
    [SerializeField] RectTransform[] bulutlar;
    [SerializeField] float bulutHizi = 25f;
    [SerializeField] RectTransform gunes;
    [SerializeField] RectTransform motor;
    [SerializeField] float motorHizi = 420f;
    [SerializeField] float motorAraligi = 7f;
    [SerializeField] Image kus;
    [SerializeField] Sprite[] kusKareleri;
    [SerializeField] RectTransform baslik;
    [SerializeField] RectTransform[] dugmeler;

    float genislik = 1920f;
    Vector2 gunesBas, baslikBas;

    void Start()
    {
        var c = GetComponentInParent<Canvas>();
        if (c != null) genislik = ((RectTransform)c.transform).rect.width;
        if (gunes != null) gunesBas = gunes.anchoredPosition;
        if (baslik != null) { baslikBas = baslik.anchoredPosition; StartCoroutine(BaslikGiris()); }
        StartCoroutine(DugmeGiris());
        if (motor != null && motor.GetComponent<Image>() != null && motor.GetComponent<Image>().sprite != null) StartCoroutine(MotorTuru());
        else if (motor != null) motor.gameObject.SetActive(false);
        if (kus != null && kusKareleri != null && kusKareleri.Length > 0) StartCoroutine(KusTuru());
        else if (kus != null) kus.gameObject.SetActive(false);
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime, t = Time.unscaledTime;
        foreach (var k in katmanlar)
        {
            if (k.gorsel == null) continue;
            var r = k.gorsel.uvRect; r.x = Mathf.Repeat(r.x + k.hiz * dt, 1f); k.gorsel.uvRect = r;
        }
        foreach (var b in bulutlar)
        {
            if (b == null) continue;
            var p = b.anchoredPosition; p.x -= bulutHizi * dt * (0.6f + b.localScale.x * 0.4f);
            if (p.x < -genislik / 2f - b.rect.width) p.x = genislik / 2f + b.rect.width;
            b.anchoredPosition = p;
        }
        if (gunes != null) gunes.anchoredPosition = gunesBas + new Vector2(0f, Mathf.Sin(t * 0.4f) * 8f);
        if (baslik != null && baslikHazir) baslik.localScale = Vector3.one * (1f + Mathf.Sin(t * 1.6f) * 0.015f);
    }

    bool baslikHazir;

    IEnumerator BaslikGiris()
    {
        float s = 0f;
        while (s < 1f)
        {
            s += Time.unscaledDeltaTime / 0.8f;
            float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(s), 3f);
            float zipla = Mathf.Sin(Mathf.Clamp01(s) * Mathf.PI) * 0.08f;   // küçük sekme
            baslik.anchoredPosition = baslikBas + new Vector2(0f, (1f - e) * 400f);
            baslik.localScale = Vector3.one * (1f + zipla);
            yield return null;
        }
        baslik.anchoredPosition = baslikBas;
        baslikHazir = true;
    }

    IEnumerator DugmeGiris()
    {
        foreach (var d in dugmeler) if (d != null) d.localScale = Vector3.zero;
        yield return new WaitForSecondsRealtime(0.5f);
        foreach (var d in dugmeler)
        {
            if (d == null) continue;
            StartCoroutine(Buyut(d));
            yield return new WaitForSecondsRealtime(0.08f);
        }
    }

    IEnumerator Buyut(RectTransform d)
    {
        float s = 0f;
        while (s < 1f)
        {
            s += Time.unscaledDeltaTime / 0.35f;
            float x = Mathf.Clamp01(s);
            float e = 1f + 2.7f * Mathf.Pow(x - 1f, 3f) + 1.7f * Mathf.Pow(x - 1f, 2f);   // "back" yumuşatma (biraz taşar)
            d.localScale = Vector3.one * e;
            yield return null;
        }
        d.localScale = Vector3.one;
    }

    IEnumerator MotorTuru()
    {
        float y0 = motor.anchoredPosition.y;
        while (true)
        {
            float x = -genislik / 2f - motor.rect.width;
            while (x < genislik / 2f + motor.rect.width)
            {
                x += motorHizi * Time.unscaledDeltaTime;
                motor.anchoredPosition = new Vector2(x, y0 + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 14f)) * 4f);   // yol sarsıntısı
                yield return null;
            }
            yield return new WaitForSecondsRealtime(motorAraligi);
        }
    }

    IEnumerator KusTuru()
    {
        var rt = kus.rectTransform;
        float y0 = rt.anchoredPosition.y;
        while (true)
        {
            float x = genislik / 2f + 100f, kare = 0f;
            while (x > -genislik / 2f - 100f)
            {
                x -= 160f * Time.unscaledDeltaTime;
                kare += Time.unscaledDeltaTime * 6f;
                kus.sprite = kusKareleri[(int)kare % kusKareleri.Length];
                rt.anchoredPosition = new Vector2(x, y0 + Mathf.Sin(Time.unscaledTime * 1.5f) * 20f);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(5f);
        }
    }
}
