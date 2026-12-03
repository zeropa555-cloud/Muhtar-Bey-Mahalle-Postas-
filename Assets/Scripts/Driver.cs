// ============================================================================
// Muhtar Bey: Mahalle Postası · Driver.cs
// Mekanik: Posta motorunu sürme: ileri/geri (W/S), dönüş (A/D); çay gücüyle (boost) hızlanma,
//          çarpınca yavaşlama ve motor hasarına göre hız kaybı.
// Neden:   Udemy Delivery Dash kursunun temel sürüş mekaniği; hızlar Inspector'dan ayarlanır,
//          hasarlı motor ve geliştirmeler hız çarpanı olarak eklendi.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;   // Ders 12: Keyboard sınıfı bu namespace'te
using TMPro;                     // Ders 29: TextMeshPro (TMP_Text) bu namespace'te

// Posta motorunu süren script (Udemy - Delivery Dash, ders 8'den itibaren).
public class Driver : MonoBehaviour
{
    // Ders 10-11: Inspector'dan ayarlanabilen hızlar.
    // DİKKAT: Inspector'daki değer koddakini ezer; asıl kullanılan Inspector'daki değerdir.
    // Ders 14: Time.deltaTime ile artık "saniyede" birim/derece. Hocanın değerleri: 10 ve 200.
    // (Hoca bunları sadece Inspector'da ayarladı; Reset'e basınca da gelsin diye koda da yazdık.)
    // Ders 28: moveSpeed -> currentSpeed (F2 / Rename Symbol ile; kodun her yerinde değişti).
    // currentSpeed = ŞU ANKİ hız; boost'a girince boostSpeed, bir şeye çarpınca regularSpeed olur.
    // Hoca normal hızı 10'dan 5'e indirdi ("deli gibi gidiyorduk"); boost 10.
    // Not: değişkenin adı değişince Inspector'daki eski değer (10) gelmez, varsayılan 5 başlar. Hocada da öyle.
    [SerializeField] float currentSpeed = 5f;   // saniyede kaç birim ilerler (şu anki hız)
    [SerializeField] float steerSpeed = 200f;   // saniyede kaç derece döner
    [SerializeField] float regularSpeed = 5f;   // Ders 28: normal hız (çarpınca buna döner)
    [SerializeField] float boostSpeed = 10f;    // Ders 28: çay içince hız

    // Ders 29: ekrandaki "ÇAY GÜCÜ!" yazısına REFERANS. Motor bu yazıyı kendiliğinden tanımaz;
    // Inspector'da bu alana yazıyı sürükleyerek "el sıkıştırırız" (kurulum aracı bağlıyor).
    [SerializeField] TMP_Text boostText;

    // Ek mekanik 3: motor hasarı. Aynı objedeki MotorHasari'yı Start'ta bir kere bulup saklıyoruz (cache).
    MotorHasari motorHasari;

    // Ders 29: Play'e basınca yazı gizli başlasın (henüz çay içmedik).
    void Start()
    {
        boostText.gameObject.SetActive(false);
        motorHasari = GetComponent<MotorHasari>();   // yoksa null kalır, oyun eskisi gibi çalışır

        // Ek mekanik 4: dükkândan alınan geliştirmeler (kayıttan okunur, seviye 0 = değişmez).
        regularSpeed *= Kayit.HizCarpani;
        currentSpeed *= Kayit.HizCarpani;
        boostSpeed *= Kayit.HizCarpani * Kayit.CayCarpani;
    }

    // Ders 28: BOOST. Çay bardağı bir trigger; etiketi "Boost" ise hızlan ve bardağı yok et (bir kere içilir).
    // (Delivery de aynı objede OnTriggerEnter2D kullanıyor; Unity ikisini de çağırır, sorun değil.)
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            currentSpeed = boostSpeed;
            SesYoneticisi.Cal(Ses.Cay);   // Ek 7: ses
            // Ders 29: SetActive(true/false) = objeyi aç/kapat. Destroy'dan farkı: obje hâlâ var, sadece görünmüyor.
            boostText.text = Dil.Al("cay_gucu");   // Ek 15: dile göre
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);   // gecikmesiz: hemen yok olur (bir şeyi yok etmek hep son adım)
        }
    }

    // Ders 28: BUMP. Bir şeye ÇARPINCA (collider, trigger değil) normal hıza dön.
    // Ders 29: hoca test ederken yazı yanlış zamanda kayboldu; çözüm: sadece "WorldCollision" etiketli
    // çarpışma kutularına çarpınca yavaşla. Collision2D'de etiket collision.collider üzerinden okunur.
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("WorldCollision"))
        {
            // Ek mekanik 3: darbe say. Çay gücüyle (hız normalden fazlayken) çarpmak 2 darbe.
            // currentSpeed'i sıfırlamadan ÖNCE soruyoruz, yoksa hep "çaysız" görünür.
            if (motorHasari != null) motorHasari.Carpti(currentSpeed > regularSpeed);
            currentSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Ders 13: her karede 0'dan başla; tuşa basılmıyorsa motor durur.
        float move = 0f;    //  1 = ileri, -1 = geri
        float steer = 0f;   //  1 = sola, -1 = sağa (Unity'de pozitif Z dönüşü sola)

        // Ders 12: klavye girdisi. else if = ikisinden sadece biri çalışır.
        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        // Ders 14: Time.deltaTime = son karenin süresi (saniye).
        // Bununla çarpınca hız FPS'ten bağımsız olur: her bilgisayarda aynı hız.
        // Ek mekanik 3: hasarlıysa hız çarpanı 0.6, sağlamsa 1.
        float hizCarpani = motorHasari != null ? motorHasari.HizCarpani : 1f;
        float moveAmount = move * currentSpeed * hizCarpani * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);
    }
}
