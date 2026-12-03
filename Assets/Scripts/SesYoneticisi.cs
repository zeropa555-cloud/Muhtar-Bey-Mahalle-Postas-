// ============================================================================
// Muhtar Bey: Mahalle Postası · SesYoneticisi.cs
// Mekanik: Tüm sesler tek yerden: koli, teslim, çarpma, çay, kart, satın alma; motor sesi hıza göre
//          incelir. M = sesi aç/kapat.
// Neden:   Diğer scriptler tek satırla ses çalsın (SesYoneticisi.Cal(Ses.Teslim)); sesler kodla
//          üretildi, lisans derdi yok.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;

// Ek mekanik 7: sesler. Sahnedeki "Ses" objesinde durur; diğer scriptler SesYoneticisi.Cal(Ses.Paket) diye çağırır.
// Bütün sesler kodla üretildi (Assets/Audio, tamamen bizim). M tuşu = sesi aç/kapat.
public enum Ses { Paket, Teslim, Carpma, Cay, Hasar, Kart, Tik, Buton, GunBitti, Satin, Yanlis, Uyari }

public class SesYoneticisi : MonoBehaviour
{
    [Tooltip("Ses listesindeki sırayla: Paket, Teslim, Carpma, Cay, Hasar, Kart, Tik, Buton, GunBitti, Satin, Yanlis, Uyari")]
    [SerializeField] AudioClip[] klipler = new AudioClip[12];
    [SerializeField] AudioClip muzik;
    [SerializeField] AudioClip motorSesi;
    [SerializeField] Transform motor;   // PostaMotoru: hızına göre motor sesi incelir

    [Range(0f, 1f)] [SerializeField] float muzikDuzeyi = 0.5f;
    [Range(0f, 1f)] [SerializeField] float efektDuzeyi = 0.8f;
    [Range(0f, 1f)] [SerializeField] float motorDuzeyi = 0.15f;

    static SesYoneticisi o;   // tek örnek: static metottan ulaşmak için
    static bool sessiz;

    AudioSource muzikKaynak;
    AudioSource efektKaynak;
    AudioSource motorKaynak;
    Vector3 sonKonum;
    float hiz;

    void Awake()
    {
        o = this;
        muzikKaynak = KaynakYap(true, muzikDuzeyi * Kayit.MuzikAyari);   // Ek 8: menüdeki ses ayarları
        efektKaynak = KaynakYap(false, efektDuzeyi * Kayit.EfektAyari);
        motorKaynak = KaynakYap(true, motorDuzeyi * Kayit.EfektAyari);
        if (muzik != null) { muzikKaynak.clip = muzik; muzikKaynak.Play(); }
        if (motorSesi != null) { motorKaynak.clip = motorSesi; motorKaynak.Play(); }
        if (motor != null) sonKonum = motor.position;
        AudioListener.volume = sessiz ? 0f : 1f;
    }

    AudioSource KaynakYap(bool dongu, float duzey)
    {
        var k = gameObject.AddComponent<AudioSource>();
        k.loop = dongu;
        k.volume = duzey;
        k.playOnAwake = false;
        k.spatialBlend = 0f;   // 2D ses: kameraya uzaklık önemli değil
        return k;
    }

    // Ek 8c: ESC menüsünde ses ayarı değişince hemen uygula.
    public static void AyarlariUygula()
    {
        if (o == null) return;
        o.muzikKaynak.volume = o.muzikDuzeyi * Kayit.MuzikAyari;
        o.efektKaynak.volume = o.efektDuzeyi * Kayit.EfektAyari;
    }

    // Her yerden: SesYoneticisi.Cal(Ses.Teslim);
    public static void Cal(Ses ses, float duzey = 1f)
    {
        if (o == null || o.efektKaynak == null) return;
        int i = (int)ses;
        if (i < o.klipler.Length && o.klipler[i] != null) o.efektKaynak.PlayOneShot(o.klipler[i], duzey);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            sessiz = !sessiz;
            AudioListener.volume = sessiz ? 0f : 1f;
        }

        // Motor sesi: hızlandıkça incelir ve yükselir. Hızı konum farkından buluyoruz (Driver'a dokunmadan).
        if (motor != null && motorKaynak.clip != null)
        {
            float dt = Time.deltaTime;
            float anlik = dt > 0f ? (motor.position - sonKonum).magnitude / dt : 0f;
            sonKonum = motor.position;
            hiz = Mathf.Lerp(hiz, anlik, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
            motorKaynak.pitch = 0.75f + hiz * 0.08f;                     // 5 birim/sn -> 1.15, çay (10) -> 1.55
            float yuk = Time.timeScale > 0f ? 0.6f + Mathf.Min(hiz / 10f, 0.4f) : 0.3f;   // oyun durunca rölanti
            motorKaynak.volume = motorDuzeyi * Kayit.EfektAyari * yuk;
        }
    }
}
