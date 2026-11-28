using UnityEngine;

// Ek mekanik 2: Muhtar Bey kartı.
// Teslimattan sonra müşteri bir şey ister; oyuncu A (sola = hayır) ya da D (sağa = evet) ile cevap verir.
// Muhtar Bey: Mahalle Kararları'ndaki gibi kartlar kodda değil, veri dosyasında (ScriptableObject).
// Yeni kart = Project > sağ tık > Create > Mahalle Postası > Teslimat Kartı. Kod yazmana gerek yok.
[CreateAssetMenu(fileName = "YeniKart", menuName = "Mahalle Postası/Teslimat Kartı")]
public class TeslimatKarti : ScriptableObject
{
    [Tooltip("Kimin kartı: müşteri objesinin parantez içindeki adı (Ayse Teyze, Bakkal Cemil...). Boş = herkes.")]
    public string musteri;

    [TextArea(2, 4)] public string metin;   // müşterinin söylediği (en fazla ~90 harf)

    public string evetCevabi;               // sağ (D)
    public KartEtkisi evet;

    public string hayirCevabi;              // sol (A)
    public KartEtkisi hayir;
}

// [System.Serializable] = bu küçük yapı Inspector'da açılır kapanır alan olarak görünsün.
[System.Serializable]
public struct KartEtkisi
{
    public int para;           // + kazanç, - harcama (TL)
    public float sureBonusu;   // sonraki teslimatın süresine eklenir (saniye; eksi = süre kaybı)
    public int hasar;          // + motor hasar alır, - tamir
    [TextArea(1, 3)] public string sonuc;   // cevaptan sonra çıkan cümle (karakterin ağzından)
}
