// ============================================================================
// Muhtar Bey: Mahalle Postası · Delivery.cs
// Mekanik: Koli alma ve teslim etme: koliyi alınca motorda taşınır, doğru müşteriye gelince teslim
//          edilir.
// Neden:   Kursun teslimat mekaniği; bizim sürümde teslimat, zaman/bahşiş sayacını ve Muhtar Bey
//          kartını tetikliyor.
// ============================================================================

using UnityEngine;

// Ders 23: Collision.cs -> Delivery.cs. Artık sadece çarpışma değil, teslimatı yönetiyor.
// Dosya adı değişince sınıf adı da değişmeli (dosya adı = sınıf adı), yoksa Unity script'i bulamaz.
// Hoca duvara çarpınca "Ouch" yazan OnCollisionEnter2D'yi sildi: her duvarda mesaj çok kalabalıktı.
public class Delivery : MonoBehaviour
{
    // Ders 26: paket alındıktan kaç saniye sonra yok olsun. Koda gömülü "sihirli sayı" yerine
    // en üstte değişken: Inspector'dan ayarlanır. Hoca 1 ile başladı, Inspector'da 0.3 yaptı.
    [SerializeField] float delay = 0.3f;

    // Ders 24: bool = sadece iki değer alabilen değişken: true (doğru) ya da false (yanlış).
    // Adını "evet/hayır" sorusu gibi koy: hasPackage -> "paketi var mı?"
    // Başlangıç değeri vermezsek bool varsayılan olarak FALSE başlar.
    bool hasPackage;

    // Ek mekanik 1: zaman + bahşiş. Aynı objedeki TeslimatSayaci (yoksa eski kurallar: her müşteri kabul eder).
    TeslimatSayaci teslimat;

    void Start()
    {
        teslimat = GetComponent<TeslimatSayaci>();
    }

    // Trigger'ın içinden geçince çalışır. Neye çarptığımızı ETİKETİNDEN (tag) anlıyoruz.
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Ders 26: ! = "değil". !hasPackage = "paketim YOKSA" (hasPackage == false'un kısası).
        // Çanta doluyken ikinci paketi alamazsın: önce teslim et.
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Paket alındı! Muhtar Bey'in mektubu çantada.");
            hasPackage = true;   // Ders 24: artık çantamızda paket var
            SesYoneticisi.Cal(Ses.Paket);   // Ek 7: ses

            // Ders 27: GetComponent<Tür>() = bu objenin üzerindeki o türdeki component'i getir.
            // <> açılı parantez (hangi tür), () normal parantez (metot). Play() = parçacıkları başlat.
            // Oyuncuya geri bildirim: "çantada paket var" ışıltısı.
            GetComponent<ParticleSystem>().Play();

            // Ders 26: Destroy(neyi, kaç saniye sonra). collision = çarptığımız şey,
            // .gameObject = onun objesi. Sadece Play sırasında silinir; Stop'a basınca sahne geri gelir.
            Destroy(collision.gameObject, delay);

            if (teslimat != null) teslimat.PaketAlindi();   // Ek: hedef müşteri ve süre belirlenir
        }

        // Ders 24: && = "VE". İkisi de doğruysa girer: müşteriye mi çarptık VE paketimiz var mı?
        if (collision.CompareTag("Customer") && hasPackage)
        {
            // Ek mekanik 1: paket artık belli bir müşterinin. Yanlış kapıya gidersen teslim olmaz.
            if (teslimat != null && !teslimat.HedefMi(collision.gameObject))
            {
                teslimat.YanlisMusteri(collision.gameObject);
                SesYoneticisi.Cal(Ses.Yanlis);   // Ek 7: ses
                return;
            }

            // Ders 29: 5 müşteri var; kime teslim ettiğimizi objenin adından yazdırıyoruz.
            Debug.Log("Paket teslim edildi! " + collision.gameObject.name + " çok memnun.");
            SesYoneticisi.Cal(Ses.Teslim);   // Ek 7: ses
            hasPackage = false;  // teslim ettik, çanta boş: aynı paketi 100 kere teslim edemezsin
            GetComponent<ParticleSystem>().Stop();   // Ders 27: ışıltı söner (hocanın challenge'ı)
            if (teslimat != null) teslimat.TeslimEdildi(collision.gameObject);   // Ek: para, bahşiş, kart
            Destroy(collision.gameObject);           // Ders 29: teslim edilen müşteri haritadan kalkar
            // Not (hoca da söyledi): her seferinde GetComponent çağırmak yerine bileşeni bir değişkende
            // saklamak (cache) daha iyidir. Şimdilik dersin en basit hali.
        }
    }
}
