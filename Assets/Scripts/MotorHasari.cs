// ============================================================================
// Muhtar Bey: Mahalle Postası · MotorHasari.cs
// Mekanik: Kendi eklediğimiz mekanik: her çarpma bir darbe (çay gücüyle çarpınca 2); sınırda motor
//          hasarlı görünür, duman çıkarır ve yavaşlar. Bazı kartlar tamir eder.
// Neden:   Dikkatsiz sürüşün bir bedeli olsun diye; kurs sürümünde çarpmanın hiçbir sonucu yoktu.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ek mekanik 3: Hasarlı motor.
// Her duvar/ağaç çarpması bir darbe. Çay gücüyle (boost) çarparsan 2 darbe.
// Darbe sınırına gelince motor hasarlı görünür, duman çıkarır ve yavaşlar.
// Tamir: Bakkal Cemil'in çırağı ya da Eczacı Selma'nın kartı (TeslimatKarti > hasar eksi değer).
public class MotorHasari : MonoBehaviour
{
    [SerializeField] int hasarSiniri = 4;              // kaç darbede hasarlı olur
    [SerializeField] float hasarliHizCarpani = 0.6f;   // hasarlıyken hız %60'a düşer
    [SerializeField] float darbeAraligi = 1f;          // duvara sürtünürken her kareyi darbe sayma

    [SerializeField] SpriteRenderer motorGorseli;      // çocuk "posta_motoru"
    [SerializeField] Sprite saglamSprite;
    [SerializeField] Sprite hasarliSprite;
    [SerializeField] ParticleSystem duman;             // çocuk "Duman"
    [SerializeField] TMP_Text motorText;               // ekranda "Motor: ..." yazısı
    [SerializeField] Image canDolgu;                   // Ek 6: can çubuğunun dolgusu (Image Type = Filled)
    [SerializeField] Sprite dolguYesil;                // Ek 6c: ChatGPT dolguları (varsa renk yerine bunlar)
    [SerializeField] Sprite dolguSari;
    [SerializeField] Sprite dolguKirmizi;

    int hasar;
    float sonDarbe = -10f;

    // Driver hızını bununla çarpıyor. => "sadece okunan özellik" (property) demek.
    public float HizCarpani => Hasarli ? hasarliHizCarpani : 1f;
    public bool Hasarli => hasar >= hasarSiniri;

    void Start()
    {
        hasarSiniri += Kayit.KaskoBonusu;   // Ek mekanik 4: sağlam kasko geliştirmesi
        Guncelle();
    }

    // Driver çarpınca bunu çağırıyor. cayliydi = çay gücüyle mi çarptık?
    public void Carpti(bool cayliydi)
    {
        if (Time.time - sonDarbe < darbeAraligi) return;
        sonDarbe = Time.time;
        SesYoneticisi.Cal(Ses.Carpma, cayliydi ? 1f : 0.6f);   // Ek 7: ses (1 sn'de bir, sürtünürken yağmur gibi çalmasın)
        HasarEkle(cayliydi ? 2 : 1);
    }

    // Kartlar da bunu kullanıyor: eksi değer = tamir.
    public void HasarEkle(int miktar)
    {
        bool onceHasarli = Hasarli;
        hasar = Mathf.Clamp(hasar + miktar, 0, hasarSiniri);
        if (!onceHasarli && Hasarli) { Debug.Log("Motor hasarlı! Yavaşladın."); SesYoneticisi.Cal(Ses.Hasar); }
        if (onceHasarli && !Hasarli) Debug.Log("Motor tamir edildi.");
        Guncelle();
    }

    // Ek 15: dil değişince motor yazısı da yenilensin.
    void OnEnable() { Dil.Degisti += Guncelle; }
    void OnDisable() { Dil.Degisti -= Guncelle; }

    void Guncelle()
    {
        if (motorGorseli != null && saglamSprite != null && hasarliSprite != null)
            motorGorseli.sprite = Hasarli ? hasarliSprite : saglamSprite;

        if (duman != null)
        {
            if (Hasarli && !duman.isPlaying) duman.Play();
            if (!Hasarli && duman.isPlaying) duman.Stop();
        }

        // Ek 6: can çubuğu. Dolu = sağlam, boşaldıkça yeşil -> sarı -> kırmızı.
        if (canDolgu != null)
        {
            float can = 1f - (float)hasar / hasarSiniri;
            canDolgu.fillAmount = Mathf.Max(can, 0.06f);   // hasarlıyken ince kırmızı şerit kalsın
            Sprite gorsel = can > 0.5f ? dolguYesil : (can > 0f ? dolguSari : dolguKirmizi);
            if (gorsel != null)
            {
                canDolgu.sprite = gorsel;        // hazır renkli görsel: boyama yok
                canDolgu.color = Color.white;
            }
            else
            {
                canDolgu.color = can > 0.5f ? new Color(0.45f, 0.8f, 0.4f) : (can > 0f ? new Color(1f, 0.78f, 0.25f) : new Color(0.9f, 0.3f, 0.25f));
            }
        }

        if (motorText != null)
        {
            if (hasar == 0) { motorText.text = Dil.Al("motor_saglam"); motorText.color = new Color(0.55f, 0.95f, 0.55f); }
            else if (!Hasarli) { motorText.text = Dil.Al("motor_cizik", hasar, hasarSiniri); motorText.color = new Color(1f, 0.82f, 0.25f); }
            else { motorText.text = Dil.Al("motor_hasarli"); motorText.color = new Color(1f, 0.4f, 0.35f); }
        }
    }
}
