// ============================================================================
// Muhtar Bey: Mahalle Postası · MahallePostasiKurulum.cs
// Mekanik: Editör aracı (menü: Mahalle Postası → Sahneyi Kur): sahneyi, objeleri, component'leri,
//          tag/layer'ları, mahalle haritasını, UI panellerini ve dil bağlantılarını otomatik kurar.
// Neden:   Her dersin editör adımlarını tekrarlanabilir yapmak için: tek tuşla kurulur, tekrar
//          basınca eksikleri ekler, elle yapılan ayarları ezmez.
// ============================================================================

using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Object = UnityEngine.Object;

// Muhtar Bey: Mahalle Postası - kurulum aracı.
// Menü: Mahalle Postası > Sahneyi Kur
// Tekrar tekrar basılabilir: eksik olanı ekler, var olanı ve elle yaptığın ayarları bozmaz.
// Her yeni derste buraya yeni adım eklenir.
public static class MahallePostasiKurulum
{
    const string SahneYolu = "Assets/Scenes/SampleScene.unity";
    const string AracAdi = "PostaMotoru";
    const string TopAdi = "Circle";
    const string TetikAdi = "Square";
    const string CevreAdi = "Cevre";

    [MenuItem("Mahalle Postası/Sahneyi Kur")]
    public static void SahneyiKur()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        OyunAyarlari();
        var sahne = EditorSceneManager.OpenScene(SahneYolu, OpenSceneMode.Single);

        // Önce eski hataları onar (ders 18).
        HatalariOnar();
        // Ders 21'den sonra (Cevre varsa) eski deneme objeleri bir daha kurulmaz.
        bool seviyeVar = GameObject.Find(CevreAdi) != null || GameObject.Find(CevreAdi + "_eski") != null;

        // --- Ders 8: Posta motoru + Driver ---
        var arac = PostaMotorunuKur();

        // --- Ders 15: Collider & Rigidbody ---
        AracFizigi(arac);
        if (!seviyeVar) Deneme_TopunuKur();

        // --- Ders 16: çarpışma scripti (ders 23'ten beri Delivery) + kamera arka planı ---
        CarpismaScripti(arac);
        Kamera();

        // --- Ders 17: Trigger (içinden geçilen alan) ---
        if (!seviyeVar) TetikAlaniKur();
        AraciUsteAl(arac);

        // --- Ders 18: Cinemachine takip kamerası ---
        TakipKamerasi(arac);
        if (!seviyeVar) ReferansToplari();

        // --- Ders 19: Görseller (PPU ayarları) + boyut testi ---
        GorselAyarlari();
        if (!seviyeVar) BoyutTesti();

        // --- Ders 20: Ebeveyn-çocuk, motorun görseli, çim arka plan ---
        if (!seviyeVar) ReferanslariGrupla();
        MotorGorseli(arac);
        CimArkaPlan();

        // --- Ders 21: Seviye (mahalle) ---
        KaroAyarlari();
        MotorBoyutu(arac);
        SeviyeKur();

        // --- Ders 22: Çarpışma kutuları ---
        OrtamCarpismasi();
        CinarUste();

        // --- Ders 23: Etiketler (tag), paket ve müşteri ---
        EskiCollisionDosyasiniSil();
        EtiketEkle("Package");
        EtiketEkle("Customer");
        PaketVeMusteri();

        // --- Ders 25: Prefab ---
        PaketPrefabi();

        // --- Ders 27: Paket ışıltısı (Particle System) ---
        PaketIsiltisi(arac);

        // --- Ders 28: Çay boost'ları (Boosts & Bumps) ---
        EtiketEkle("Boost");
        CayBoostlari();

        // --- Ders 29: Toparlama (5 paket + 5 müşteri) ve UI yazısı ---
        EtiketEkle("WorldCollision");
        DunyaCarpismaEtiketi();
        MusterilerVePaketler();
        CayYazisi(arac);

        // --- Ek mekanikler (kendi oyunumuz: Delivery Dash bitti, portfolyo için) ---
        // 1: zaman + bahşiş + hedef oku, 2: Muhtar Bey kartı, 3: hasarlı motor. Ayrıca R ile yeniden başlatma için sahne Build listesine.
        SahneyiBuildeEkle();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuSahneYolu) != null) MenuBuildAyari();   // Ek 8: menü ilk sahne
        KopyaYazilariTemizle(arac);     // Ek 6e: önceki hatanın kopyaları
        var mahalleFontu = MahalleFontu();
        var hudFont = mahalleFontu != null ? mahalleFontu : FontBul();
        if (hudFont != null)
        {
            EkMotorHasari(arac, hudFont);
            EkTeslimatSayaci(arac, hudFont);
            EkMuhtarKartlari(arac, hudFont);
            EkGunDongusu(arac, hudFont);    // Ek 4-5: gün döngüsü + gün sonu geliştirme ekranı
            EkHudGorselleri(arac, hudFont); // Ek 6: HUD panelleri, düğme görselleri, motor can çubuğu
            EkMesajVeKart(arac);            // Ek 6d: para/mesaj paneli, Muhtar Bey kart zemini, Motor yazısı gizli
            MuhtarKartDuzeni();             // Ek 6e: kart zemini oranı ve başlık bandı
            EkDuraklatMenusu(hudFont);      // Ek 8: ESC menüsü
            TumDugmeleriSigdir(HudCanvas()); // Ek 8b: düğme yazıları taşmasın
            FontuUygula(mahalleFontu);      // Ek 6e: Baloo 2 fontu
            EkDilOyun(hudFont);             // Ek 15: 11 dil (ESC'de dil düğmesi, sabit yazılara DilYazisi)
        }
        {
            EkSesler(arac);                 // Ek 7: müzik, motor sesi, efektler
        }

        EditorSceneManager.MarkSceneDirty(sahne);
        EditorSceneManager.SaveScene(sahne);
        Selection.activeGameObject = arac;
        Debug.Log("[Mahalle Postası] Kurulum tamam. Play'e basıp deneyebilirsin.");
    }

    static void OyunAyarlari()
    {
        PlayerSettings.productName = "Muhtar Bey: Mahalle Postası";
        PlayerSettings.companyName = "Muhammed Aliyev";
    }

    // ---------------- Ders 8 ----------------
    static GameObject PostaMotorunuKur()
    {
        var arac = GameObject.Find(AracAdi);
        if (arac == null)
        {
            arac = SpriteOlustur("GameObject/2D Object/Sprites/Capsule", "Capsule", AracAdi);
            arac.transform.position = Vector3.zero;
            Debug.Log("[Mahalle Postası] PostaMotoru oluşturuldu.");
        }

        if (arac.GetComponent<Driver>() == null)
        {
            Undo.AddComponent<Driver>(arac);
            Debug.Log("[Mahalle Postası] Driver scripti eklendi.");
        }
        return arac;
    }

    // ---------------- Ders 15 ----------------
    // Motor: Rigidbody2D (yerçekimi 0) + BoxCollider2D (buldozer gibi düz ön yüz).
    static void AracFizigi(GameObject arac)
    {
        if (arac.GetComponent<Rigidbody2D>() == null)
        {
            var rb = Undo.AddComponent<Rigidbody2D>(arac);
            rb.gravityScale = 0f;   // yukarıdan bakış: aşağı düşmesin
            Debug.Log("[Mahalle Postası] PostaMotoru'na Rigidbody2D eklendi (Gravity Scale 0).");
        }

        if (arac.GetComponent<BoxCollider2D>() == null)
        {
            Undo.AddComponent<BoxCollider2D>(arac);   // boyutu sprite'a göre otomatik oturur
            // Hoca kapsül collider'ı denedikten sonra kaldırıp kutu kullandı.
            var kapsul = arac.GetComponent<CapsuleCollider2D>();
            if (kapsul != null) Undo.DestroyObjectImmediate(kapsul);
            Debug.Log("[Mahalle Postası] PostaMotoru'na BoxCollider2D eklendi.");
        }
    }

    // Derste çarpışmayı denemek için kullanılan sarı daire (ileride mahalle objeleriyle değişecek).
    static void Deneme_TopunuKur()
    {
        var top = GameObject.Find(TopAdi);
        if (top == null)
        {
            top = SpriteOlustur("GameObject/2D Object/Sprites/Circle", "Circle", TopAdi);
            top.transform.position = new Vector3(-4f, 0f, 0f);   // motorun soluna
            top.transform.localScale = new Vector3(2f, 2f, 1f);  // büyükçe
            var sr = top.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.yellow;
            Debug.Log("[Mahalle Postası] Sarı Circle oluşturuldu.");
        }

        if (top.GetComponent<CircleCollider2D>() == null)
            Undo.AddComponent<CircleCollider2D>(top);

        if (top.GetComponent<Rigidbody2D>() == null)
        {
            var rb = Undo.AddComponent<Rigidbody2D>(top);
            rb.gravityScale = 0f;   // itilebilsin ama düşmesin
        }
    }

    // ---------------- Ders 16 ----------------
    static void CarpismaScripti(GameObject arac)
    {
        // Ders 23: Collision.cs -> Delivery.cs (GUID korundu, motordaki component kendiliğinden Delivery oldu).
        if (arac.GetComponent<Delivery>() == null)
        {
            Undo.AddComponent<Delivery>(arac);
            Debug.Log("[Mahalle Postası] PostaMotoru'na Delivery scripti eklendi.");
        }
    }

    // Hoca kamera arka planını değiştirdi (mavi yerine mor). Biz kendi rengimizi seçiyoruz:
    // koyu asfalt grisi. Sadece hâlâ varsayılan mavi ise değiştirir; senin seçtiğin rengi ezmez.
    static void Kamera()
    {
        Camera kam = Camera.main;
        if (kam == null) kam = Object.FindFirstObjectByType<Camera>();
        if (kam == null) return;

        // Ders 12'de kameranın adı yanlışlıkla "Capsule" olmuştu: düzelt.
        if (kam.gameObject.name != "Main Camera")
        {
            Undo.RecordObject(kam.gameObject, "Kamera adı");
            kam.gameObject.name = "Main Camera";
            kam.gameObject.tag = "MainCamera";
            Debug.Log("[Mahalle Postası] Kameranın adı 'Main Camera' olarak düzeltildi.");
        }

        Color varsayilanMavi = new Color(0.192f, 0.302f, 0.475f, 1f);
        Color c = kam.backgroundColor;
        bool halaVarsayilan = Mathf.Abs(c.r - varsayilanMavi.r) < 0.03f
                           && Mathf.Abs(c.g - varsayilanMavi.g) < 0.03f
                           && Mathf.Abs(c.b - varsayilanMavi.b) < 0.03f;
        if (halaVarsayilan)
        {
            Undo.RecordObject(kam, "Kamera rengi");
            kam.backgroundColor = new Color(0.17f, 0.18f, 0.21f, 1f);   // koyu asfalt
            Debug.Log("[Mahalle Postası] Kamera arka planı koyu asfalt grisi yapıldı.");
        }
    }

    // ---------------- Ders 17 ----------------
    // İçinden geçilen dikdörtgen alan: Box Collider 2D + Is Trigger. Rigidbody yok (yerinden oynamasın).
    // Hoca turkuaz yaptı; biz turuncu seçtik. İstersen Sprite Renderer'ı kapatıp görünmez yapabilirsin.
    static void TetikAlaniKur()
    {
        var alan = GameObject.Find(TetikAdi);
        if (alan == null)
        {
            alan = SpriteOlustur("GameObject/2D Object/Sprites/Square", "Square", TetikAdi);
            alan.transform.position = new Vector3(-1f, 2f, 0f);      // motorun sol üstü
            alan.transform.localScale = new Vector3(0.5f, 2f, 1f);   // ince uzun şerit
            var sr = alan.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(0.95f, 0.55f, 0.15f, 1f);   // turuncu
            Debug.Log("[Mahalle Postası] Square (trigger alanı) oluşturuldu.");
        }

        if (alan.GetComponent<BoxCollider2D>() == null)
        {
            var bc = Undo.AddComponent<BoxCollider2D>(alan);
            bc.isTrigger = true;   // çarpma yok, içinden geçilir
            Debug.Log("[Mahalle Postası] Square'e trigger Box Collider 2D eklendi.");
        }
    }

    // Motor trigger alanının altında değil üstünde görünsün: Order in Layer 10 (hocanın değeri).
    // Sadece hâlâ 0 ise değiştirir.
    static void AraciUsteAl(GameObject arac)
    {
        var sr = arac.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sortingOrder == 0)
        {
            Undo.RecordObject(sr, "Order in Layer");
            sr.sortingOrder = 10;
            Debug.Log("[Mahalle Postası] PostaMotoru Order in Layer = 10.");
        }
    }

    // ---------------- Ders 18 ----------------
    // Cinemachine paketini kurar, sonra motoru takip eden kamerayı ayarlar.
    // Paket kurulu değilken de bu dosya derlensin diye Cinemachine türlerine adıyla (reflection) erişiyoruz.
    static void TakipKamerasi(GameObject arac)
    {
        Type cmKameraTipi = TipBul("Unity.Cinemachine.CinemachineCamera");
        if (cmKameraTipi == null)
        {
            UnityEditor.PackageManager.Client.Add("com.unity.cinemachine");
            Debug.LogWarning("[Mahalle Postası] Cinemachine paketi kuruluyor. Kurulum ve derleme bitince " +
                             "'Mahalle Postası > Sahneyi Kur'a BİR KEZ DAHA bas (takip kamerası o zaman kurulur).");
            return;
        }

        // Ana kameraya Cinemachine Brain: hangi Cinemachine kamerasına bakılacağını yönetir.
        Camera kam = Camera.main;
        if (kam == null) kam = Object.FindFirstObjectByType<Camera>();
        Type beyinTipi = TipBul("Unity.Cinemachine.CinemachineBrain");
        if (kam != null && beyinTipi != null && kam.GetComponent(beyinTipi) == null)
        {
            Undo.AddComponent(kam.gameObject, beyinTipi);
            Debug.Log("[Mahalle Postası] Main Camera'ya Cinemachine Brain eklendi.");
        }

        // Cinemachine kamera (zaten varsa yeniden oluşturmaz, ayarlarına dokunmaz).
        var mevcut = Object.FindFirstObjectByType(cmKameraTipi) as Component;
        if (mevcut != null) return;

        var go = new GameObject("CinemachineCamera");
        Undo.RegisterCreatedObjectUndo(go, "Cinemachine kamera");
        var cm = Undo.AddComponent(go, cmKameraTipi);

        // Lens > Orthographic Size = 6 (hocanın değeri; görüş alanı)
        var lensAlani = cmKameraTipi.GetField("Lens");
        if (lensAlani != null)
        {
            object lens = lensAlani.GetValue(cm);
            var boyut = lens.GetType().GetField("OrthographicSize");
            if (boyut != null) { boyut.SetValue(lens, 6f); lensAlani.SetValue(cm, lens); }
        }

        // Tracking Target = PostaMotoru
        var takip = cmKameraTipi.GetProperty("Follow");
        if (takip != null) takip.SetValue(cm, arac.transform);

        // Position Control = Position Composer (yumuşak takip, damping)
        Type besteci = TipBul("Unity.Cinemachine.CinemachinePositionComposer");
        if (besteci != null) Undo.AddComponent(go, besteci);

        // Hierarchy'de Main Camera'nın hemen altına koy (sadece düzen için).
        if (kam != null) go.transform.SetSiblingIndex(kam.transform.GetSiblingIndex() + 1);

        Debug.Log("[Mahalle Postası] CinemachineCamera kuruldu: PostaMotoru'nu takip ediyor (Ortho Size 6).");
    }

    // Hoca, hareketi hissetmek için sahneye birkaç daire kopyaladı (Ctrl+D). Biz de 5 tane koyuyoruz.
    static void ReferansToplari()
    {
        Vector3[] yerler =
        {
            new Vector3(6f, 4f, 0f), new Vector3(-7f, -5f, 0f), new Vector3(10f, -2f, 0f),
            new Vector3(-3f, 8f, 0f), new Vector3(4f, -9f, 0f)
        };
        for (int i = 0; i < yerler.Length; i++)
        {
            string ad = TopAdi + " (" + (i + 1) + ")";
            var varOlan = GameObject.Find(ad);
            if (varOlan != null && varOlan.GetComponent<SpriteRenderer>() != null) continue;
            var kopya = SpriteOlustur("GameObject/2D Object/Sprites/Circle", "Circle", ad);
            kopya.transform.position = yerler[i];
            var sr = kopya.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(0.55f, 0.57f, 0.6f, 1f);   // gri: kaldırım taşı gibi
            Undo.AddComponent<CircleCollider2D>(kopya);
            var rb = Undo.AddComponent<Rigidbody2D>(kopya);
            rb.gravityScale = 0f;
        }
    }

    static Type TipBul(string tamAd)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(tamAd);
            if (t != null) return t;
        }
        return null;
    }

    // ---------------- Ders 19 ----------------
    // Bizim görsellerimiz 512'lik tuvali dolduracak şekilde kırpıldı, yani hepsi aynı boyutta.
    // Gerçek boyutları Pixels Per Unit (PPU) ile veriyoruz. Ölçü = yol: yol karosu 5.12 birim,
    // asfalt 4.48 birim (şerit başına 2.24). Hedef boyut (en uzun kenar, birim) -> PPU = 471 / hedef.
    // Sadece PPU hâlâ 100 (varsayılan) ise değiştirir; Inspector'da senin verdiğin değeri ezmez.
    static readonly string[] Gorseller =
    {
        // yol, PPU        // hedef boyut
        "Arac/posta_motoru.png:250",          // 1.85 birim (ders 21: şeride göre büyütüldü)
        "Arac/posta_motoru_hasarli.png:250",
        "Ev/ev_cumbali.png:118",              // 4 birim
        "Ev/ev_apartman.png:95",              // 5 birim (en yüksek bina)
        "Ev/ev_koy.png:147",                  // 3.2 birim (küçük tek katlı)
        "Dogal/agac_cinar.png:135",           // 3.5 birim
        "Dogal/agac_selvi.png:188",           // 2.5 birim
        "Dogal/cali.png:390",                 // 1.2 birim
        "Toplanabilir/paket.png:785",         // 0.6 birim
        "Toplanabilir/cay_boost.png:785",     // 0.6 birim
        "Engel/engel_cop.png:470",            // 1 birim
        "Engel/engel_araba.png:215",          // 2.2 birim
        "Engel/engel_simit.png:335",          // 1.4 birim
        "Engel/engel_kedi.png:675",           // 0.7 birim
        "Karakter/musteri_ayse.png:340",      // 1.4 birim (ders 23: müşteri iğnesi)
        "Karakter/musteri_cemil.png:340",     // ders 29: 4 yeni müşteri
        "Karakter/musteri_rasim.png:340",
        "Karakter/musteri_selma.png:340",
        "Karakter/musteri_hasan.png:340",
        // Yol ve zemin karoları 100'de kalır (5.12 birim) - hocanın yaklaşımı: yol = ölçü.
    };

    static void GorselAyarlari()
    {
        foreach (var satir in Gorseller)
        {
            var parca = satir.Split(':');
            string yol = "Assets/Art/" + parca[0];
            float ppu = float.Parse(parca[1], System.Globalization.CultureInfo.InvariantCulture);
            var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (imp == null) { Debug.LogWarning("[Mahalle Postası] Görsel bulunamadı: " + yol); continue; }

            bool degisti = false;
            if (imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                degisti = true;
            }
            if (Mathf.Approximately(imp.spritePixelsPerUnit, 100f))
            {
                imp.spritePixelsPerUnit = ppu;
                degisti = true;
            }
            if (degisti)
            {
                imp.SaveAndReimport();
                Debug.Log("[Mahalle Postası] " + parca[0] + " -> PPU " + imp.spritePixelsPerUnit);
            }
        }
    }

    // Hoca boyutları görmek için sahneye birkaç parça sürükledi. Biz de oyun alanından uzakta
    // (x = 40) bir "BoyutTesti" grubu kuruyoruz. Bakıp beğenmediğin boyutun PPU'sunu değiştir.
    // İşin bitince grubu silebilirsin; tekrar basarsan yeniden kurulur.
    static void BoyutTesti()
    {
        if (GameObject.Find("BoyutTesti") != null) return;
        var grup = new GameObject("BoyutTesti");
        Undo.RegisterCreatedObjectUndo(grup, "Boyut testi");
        grup.transform.position = new Vector3(40f, 0f, 0f);

        void Koy(string dosya, float x, float y, int sira, float aci = 0f)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/" + dosya);
            if (sp == null) return;
            var go = new GameObject(System.IO.Path.GetFileNameWithoutExtension(dosya));
            go.transform.SetParent(grup.transform, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, aci);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = sira;
        }

        // Zemin + yol (5.12 birimlik karolar)
        for (int i = -1; i <= 1; i++) Koy("Zemin/zemin_cim.png", -5.12f, i * 5.12f, -10);
        for (int i = -1; i <= 1; i++) Koy("Zemin/zemin_parke.png", 5.12f, i * 5.12f, -10);
        Koy("Yol/yol_duz.png", 0f, 5.12f, -5);
        Koy("Yol/yol_kavsak.png", 0f, 0f, -5);
        Koy("Yol/yol_duz.png", 0f, -5.12f, -5);
        // Objeler
        Koy("Arac/posta_motoru.png", -1.1f, 0f, 10);
        Koy("Arac/posta_motoru_hasarli.png", 1.1f, 0f, 10);
        Koy("Engel/engel_araba.png", 1.1f, -5.12f, 5);
        Koy("Engel/engel_cop.png", -1.8f, 5.6f, 5);
        Koy("Engel/engel_kedi.png", 1.4f, 6.2f, 5);
        Koy("Toplanabilir/paket.png", -1.1f, 2.0f, 5);
        Koy("Toplanabilir/cay_boost.png", 1.1f, 2.0f, 5);
        Koy("Ev/ev_cumbali.png", -5.12f, 5.12f, 5);
        Koy("Ev/ev_apartman.png", -5.12f, 0f, 5);
        Koy("Ev/ev_koy.png", -5.12f, -5.12f, 5);
        Koy("Dogal/agac_cinar.png", 5.12f, 5.12f, 6);
        Koy("Dogal/agac_selvi.png", 4.0f, 0f, 6);
        Koy("Dogal/cali.png", 6.2f, 0f, 6);
        Koy("Engel/engel_simit.png", 5.12f, -5.12f, 5);
        Debug.Log("[Mahalle Postası] BoyutTesti grubu x=40'ta kuruldu (Scene'de bakmak için çift tıkla).");
    }

    // ---------------- Ders 20 ----------------
    // Ebeveyn-çocuk: boş bir obje (0,0,0) açıp gri daireleri altına topluyoruz (hocanın "Grouping"i).
    // Dünyadaki yerleri değişmez; grubu taşırsan hepsi birlikte taşınır.
    static void ReferanslariGrupla()
    {
        var grup = GameObject.Find("Referanslar");
        if (grup == null)
        {
            grup = new GameObject("Referanslar");
            Undo.RegisterCreatedObjectUndo(grup, "Referanslar");
            grup.transform.position = Vector3.zero;
        }
        for (int i = 1; i <= 5; i++)
        {
            var top = GameObject.Find(TopAdi + " (" + i + ")");
            if (top == null || top.transform.parent != null) continue;   // zaten bir grupta
            Undo.SetTransformParent(top.transform, grup.transform, "Grupla");
        }
    }

    // Motor = ebeveyn (Driver, Rigidbody2D, BoxCollider2D burada kalır).
    // Görsel = çocuk "posta_motoru". Böylece görseli döndürmek/büyütmek sürüşü bozmaz.
    // Bizim motor zaten yukarı bakıyor; hocanın minibüsü gibi 180 derece döndürmeye gerek yok.
    static void MotorGorseli(GameObject arac)
    {
        Transform cocuk = null;
        foreach (Transform t in arac.transform)
            if (t.GetComponent<SpriteRenderer>() != null) { cocuk = t; break; }
        if (cocuk != null) return;   // zaten var: elle yaptığın ayarlara dokunma

        var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Arac/posta_motoru.png");
        if (sp == null) { Debug.LogWarning("[Mahalle Postası] posta_motoru.png bulunamadı."); return; }

        var go = new GameObject("posta_motoru");
        Undo.RegisterCreatedObjectUndo(go, "Motor görseli");
        go.transform.SetParent(arac.transform, false);   // konum ebeveyne göre: (0,0,0) = tam motorun yeri
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = 10;

        // Ebeveynin kapsül görselini kapat (hoca önce kapattı, sonra component'i sildi).
        var eskiSr = arac.GetComponent<SpriteRenderer>();
        if (eskiSr != null) { Undo.RecordObject(eskiSr, "Kapsülü gizle"); eskiSr.enabled = false; }

        // Collider ebeveynde kalır ama boyutu yeni görsele göre küçültülür.
        var kutu = arac.GetComponent<BoxCollider2D>();
        if (kutu != null)
        {
            Undo.RecordObject(kutu, "Collider boyutu");
            kutu.offset = Vector2.zero;
            kutu.size = sp.bounds.size * 0.9f;   // aynalar dışarıda kalsın, gövdeye otursun
        }
        Debug.Log("[Mahalle Postası] PostaMotoru'na görsel çocuk eklendi, kapsül gizlendi, collider küçüldü.");
    }

    // Çim arka plan: Draw Mode = Tiled (esnetince büyümez, karo karo döşenir), Order in Layer -20.
    // Tiled için sprite'ın Mesh Type'ı Full Rect olmalı (hocanın aldığı uyarı).
    static void CimArkaPlan()
    {
        const string yol = "Assets/Art/Zemin/zemin_cim.png";
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp != null)
        {
            var ayar = new TextureImporterSettings();
            imp.ReadTextureSettings(ayar);
            if (ayar.spriteMeshType != SpriteMeshType.FullRect)
            {
                ayar.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(ayar);
                imp.SaveAndReimport();
                Debug.Log("[Mahalle Postası] zemin_cim Mesh Type = Full Rect.");
            }
        }

        if (GameObject.Find("ArkaPlan_Cim") != null) return;
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (sp == null) { Debug.LogWarning("[Mahalle Postası] zemin_cim.png bulunamadı."); return; }

        var go = new GameObject("ArkaPlan_Cim");
        Undo.RegisterCreatedObjectUndo(go, "Çim arka plan");
        go.transform.position = Vector3.zero;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(102.4f, 102.4f);   // 20 x 20 karo; büyütmek için Inspector'da Size'ı değiştir
        sr.sortingOrder = -20;
        Debug.Log("[Mahalle Postası] Çim arka plan kuruldu (Tiled, Order -20).");
    }

    // ---------------- Ders 21 ----------------
    // Hoca: daireleri ve Square'i sildi, "Environment" adlı boş bir ebeveyn (0,0,0) açtı,
    // yolları, evleri, ağaçları altına dizdi. Kenarlara sık ağaç koydu ki oyuncu dışarı çıkmasın.
    // Bizimki: "Cevre" ebeveyni; altında Yollar / Zemin / Evler / Agaclar grupları.
    // Plan 5.12'lik karo ızgarasında: dış halka yol, ortadan dikey cadde (motor burada başlar),
    // sağda bir çıkmaz sokak, iki blokta evler + parke meydan, dışta ağaç sırası.
    // Sadece Cevre yoksa kurulur; kurulduktan sonra istediğin gibi elle düzenle, araç bir daha dokunmaz.
    // Order in Layer: arka plan -20, yol -10, parke -8, ev 5, çalı 6, çınar 7, selvi 8, motor 10.
    // Plan v3 (ders 22, level-tasarimi skill'i, hocanın haritası kadar büyük: 13 x 9 karo):
    //  - Merkez HUB: Çınaraltı Meydanı (3x3 parke, 2.2 kat çınar = landmark). Motor meydanda başlar.
    //  - İki ana cadde (x = ±2 karo) + dış halka (yumuşak virajlar = hızlı akış) + iç köşeler keskin (yavaş).
    //  - Asimetrik yan sokaklar: batıda yukarıda, doğuda aşağıda; ızgara tekdüzeliği kırılır.
    //  - Çıkmaz sokak (kuzeydoğu) + yanında park: ödül köşesi (ileride paket/çay buraya).
    //  - 6 semt, 18 ev, her evin kapısı (görselin altı) bir yola bakar: Bağ Evleri (batı, bağlık), Cumbalı Sokak (kuzey),
    //    Eski Çarşı (güney), Apartmanlar (doğu), Doğu Evleri, Çıkmaz Parkı.
    //  - Dışta kesintisiz ağaç şeridi.
    static readonly string[] SeviyePlani =
    {
        // grup | dosya | x | y | açı (Z) | Order in Layer | flipX | ölçek
        "Yollar|Yol/yol_viraj.png|-30.72|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|-15.36|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|-10.24|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|-5.12|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|0|0|-10|0|1",
        "Yollar|Yol/yol_T.png|-30.72|5.12|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|10.24|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-30.72|15.36|0|-10|0|1",
        "Yollar|Yol/yol_viraj.png|-30.72|20.48|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-25.6|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-25.6|5.12|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-25.6|20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-20.48|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-20.48|5.12|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-20.48|20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-15.36|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-15.36|5.12|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-15.36|20.48|90|-10|0|1",
        "Yollar|Yol/yol_T.png|-10.24|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-10.24|-15.36|0|-10|0|1",
        "Yollar|Yol/yol_T.png|-10.24|-10.24|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-10.24|-5.12|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-10.24|0|0|-10|0|1",
        "Yollar|Yol/yol_T.png|-10.24|5.12|180|-10|0|1",
        "Yollar|Yol/yol_T.png|-10.24|10.24|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|-10.24|15.36|0|-10|0|1",
        "Yollar|Yol/yol_T.png|-10.24|20.48|270|-10|0|1",
        "Yollar|Yol/yol_duz.png|-5.12|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-5.12|-10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-5.12|10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|-5.12|20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|0|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|0|-10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|0|10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|0|20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|5.12|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|5.12|-10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|5.12|10.24|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|5.12|20.48|90|-10|0|1",
        "Yollar|Yol/yol_T.png|10.24|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|10.24|-15.36|0|-10|0|1",
        "Yollar|Yol/yol_T.png|10.24|-10.24|180|-10|0|1",
        "Yollar|Yol/yol_T.png|10.24|-5.12|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|10.24|0|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|10.24|5.12|0|-10|0|1",
        "Yollar|Yol/yol_T.png|10.24|10.24|180|-10|0|1",
        "Yollar|Yol/yol_duz.png|10.24|15.36|0|-10|0|1",
        "Yollar|Yol/yol_T.png|10.24|20.48|270|-10|0|1",
        "Yollar|Yol/yol_duz.png|15.36|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|15.36|-5.12|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|15.36|20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|20.48|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|20.48|-5.12|90|-10|0|1",
        "Yollar|Yol/yol_cikmaz.png|20.48|10.24|180|-10|0|1",
        "Yollar|Yol/yol_duz.png|20.48|15.36|0|-10|0|1",
        "Yollar|Yol/yol_T.png|20.48|20.48|270|-10|0|1",
        "Yollar|Yol/yol_duz.png|25.6|-20.48|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|25.6|-5.12|90|-10|0|1",
        "Yollar|Yol/yol_duz.png|25.6|20.48|90|-10|0|1",
        "Yollar|Yol/yol_viraj.png|30.72|-20.48|180|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|-15.36|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|-10.24|0|-10|0|1",
        "Yollar|Yol/yol_T.png|30.72|-5.12|180|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|0|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|5.12|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|10.24|0|-10|0|1",
        "Yollar|Yol/yol_duz.png|30.72|15.36|0|-10|0|1",
        "Yollar|Yol/yol_viraj.png|30.72|20.48|270|-10|0|1",
        "Zemin|Zemin/zemin_parke.png|-5.12|-5.12|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|-5.12|0|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|-5.12|5.12|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|0|-5.12|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|0|0|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|0|5.12|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|5.12|-5.12|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|5.12|0|0|-8|0|1",
        "Zemin|Zemin/zemin_parke.png|5.12|5.12|0|-8|0|1",
        "Evler|Ev/ev_koy.png|-25.6|9.99|0|5|0|1",
        "Evler|Ev/ev_koy.png|-20.48|9.99|0|5|1|1",
        "Evler|Ev/ev_koy.png|-15.36|9.99|0|5|0|1",
        "Agaclar|Dogal/agac_cinar.png|-25.6|15.36|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-20.48|15.86|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-15.36|15.36|0|7|0|1",
        "Agaclar|Dogal/cali.png|-21.98|14.16|0|6|0|1",
        "Evler|Ev/ev_koy.png|-25.6|-15.61|0|5|1|1",
        "Evler|Ev/ev_cumbali.png|-20.48|-15.61|0|5|0|1",
        "Evler|Ev/ev_koy.png|-15.36|-15.61|0|5|0|1",
        "Agaclar|Dogal/agac_cinar.png|-26.8|-0.4|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-19.28|0.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-16.56|0.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-24.4|-5.52|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-21.68|-4.52|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-14.16|-4.52|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-26.8|-10.64|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-19.28|-9.64|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-16.56|-9.64|0|7|0|1",
        "Agaclar|Dogal/cali.png|-20.48|-11.94|0|6|0|1",
        "Evler|Ev/ev_cumbali.png|-5.12|15.11|0|5|0|1",
        "Evler|Ev/ev_cumbali.png|0|15.11|0|5|1|1",
        "Evler|Ev/ev_cumbali.png|5.12|15.11|0|5|0|1",
        "Evler|Ev/ev_koy.png|-5.12|-15.61|0|5|0|1",
        "Evler|Ev/ev_cumbali.png|0|-15.61|0|5|1|1",
        "Evler|Ev/ev_koy.png|5.12|-15.61|0|5|1|1",
        "Evler|Ev/ev_apartman.png|15.36|-0.25|0|5|0|1",
        "Evler|Ev/ev_apartman.png|20.48|-0.25|0|5|1|1",
        "Evler|Ev/ev_apartman.png|25.6|-0.25|0|5|0|1",
        "Agaclar|Dogal/agac_selvi.png|15.36|5.52|0|8|0|1",
        "Agaclar|Dogal/cali.png|20.48|5.12|0|6|0|1",
        "Agaclar|Dogal/agac_selvi.png|25.6|5.52|0|8|0|1",
        "Evler|Ev/ev_cumbali.png|15.36|-15.61|0|5|1|1",
        "Evler|Ev/ev_apartman.png|20.48|-15.61|0|5|0|1",
        "Evler|Ev/ev_koy.png|25.6|-15.61|0|5|0|1",
        "Agaclar|Dogal/agac_selvi.png|14.36|-9.74|0|8|0|1",
        "Agaclar|Dogal/cali.png|20.48|-10.24|0|6|0|1",
        "Agaclar|Dogal/agac_cinar.png|26.2|-9.94|0|7|0|1",
        "Agaclar|Dogal/agac_cinar.png|15.36|15.36|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|15.96|10.24|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|25.6|15.36|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|25|10.24|0|8|0|1",
        "Agaclar|Dogal/cali.png|19.18|6.72|0|6|0|1",
        "Agaclar|Dogal/cali.png|21.78|6.72|0|6|0|1",
        "Agaclar|Dogal/agac_cinar.png|0|4.86|0|12|0|2.2",
        "Agaclar|Dogal/agac_selvi.png|-6.66|6.66|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|6.66|6.66|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-6.66|-6.66|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|6.66|-6.66|0|8|0|1",
        "Agaclar|Dogal/cali.png|-5.12|-0.2|0|6|0|1",
        "Agaclar|Dogal/cali.png|5.12|-0.2|0|6|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-33.28|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-33.28|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-30.72|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-30.72|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-28.16|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-28.16|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-25.6|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-25.6|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-23.04|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-23.04|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-20.48|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-20.48|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-17.92|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-17.92|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-15.36|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-15.36|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-12.8|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-12.8|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-10.24|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-10.24|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-7.68|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-7.68|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-5.12|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-5.12|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-2.56|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-2.56|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|0|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|0|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|2.56|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|2.56|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|5.12|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|5.12|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|7.68|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|7.68|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|10.24|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|10.24|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|12.8|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|12.8|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|15.36|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|15.36|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|17.92|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|17.92|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|20.48|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|20.48|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|23.04|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|23.04|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|25.6|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|25.6|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|28.16|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|28.16|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|30.72|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|30.72|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|33.28|25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|33.28|-25.6|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|25.6|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|-25.6|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-23.04|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-23.04|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|-20.48|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-20.48|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-17.92|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|-17.92|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-15.36|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-15.36|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|-12.8|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-12.8|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-10.24|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|-10.24|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-7.68|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-7.68|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|-5.12|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|-5.12|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|-2.56|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|-2.56|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|0|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|0|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|2.56|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|2.56|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|5.12|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|5.12|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|7.68|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|7.68|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|10.24|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|10.24|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|12.8|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|12.8|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|15.36|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|15.36|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|-35.84|17.92|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|17.92|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|20.48|0|8|0|1",
        "Agaclar|Dogal/agac_cinar.png|35.84|20.48|0|7|0|1",
        "Agaclar|Dogal/agac_selvi.png|-35.84|23.04|0|8|0|1",
        "Agaclar|Dogal/agac_selvi.png|35.84|23.04|0|8|0|1"
    };

    const string PlanIsareti = "_plan_v3";

    static void SeviyeKur()
    {
        var mevcut = GameObject.Find(CevreAdi);
        if (mevcut != null)
        {
            if (mevcut.transform.Find(PlanIsareti) != null) return;   // v2 kurulu: elle düzenlemene dokunma
            // Eski plan (v1): silmiyoruz, kapatıp adını değiştiriyoruz. Beğenmezsen sen silersin.
            Undo.RecordObject(mevcut, "Eski mahalle");
            mevcut.name = CevreAdi + (mevcut.transform.Find("_plan_v2") != null ? "_eski_v2" : "_eski");
            mevcut.SetActive(false);
            Debug.Log("[Mahalle Postası] Eski mahalle 'Cevre_eski' olarak kapatıldı (silmek sana kalmış).");
        }

        // Hocanın yaptığı gibi deneme objelerini temizle.
        foreach (var ad in new[] { "Referanslar", TetikAdi, TopAdi, "BoyutTesti" })
        {
            var eski = GameObject.Find(ad);
            if (eski != null) { Undo.DestroyObjectImmediate(eski); Debug.Log("[Mahalle Postası] Silindi: " + ad); }
        }

        var cevre = new GameObject(CevreAdi);
        Undo.RegisterCreatedObjectUndo(cevre, "Cevre");
        cevre.transform.position = Vector3.zero;
        new GameObject(PlanIsareti).transform.SetParent(cevre.transform, false);   // sürüm işareti

        var gruplar = new System.Collections.Generic.Dictionary<string, Transform>();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        int sayac = 0;
        foreach (var satir in SeviyePlani)
        {
            var p = satir.Split('|');
            if (!gruplar.TryGetValue(p[0], out var grup))
            {
                var g = new GameObject(p[0]);
                g.transform.SetParent(cevre.transform, false);
                grup = g.transform;
                gruplar[p[0]] = grup;
            }
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/" + p[1]);
            if (sp == null) { Debug.LogWarning("[Mahalle Postası] Görsel yok: " + p[1]); continue; }
            var go = new GameObject(System.IO.Path.GetFileNameWithoutExtension(p[1]));
            go.transform.SetParent(grup, false);
            go.transform.localPosition = new Vector3(float.Parse(p[2], inv), float.Parse(p[3], inv), 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, float.Parse(p[4], inv));
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = int.Parse(p[5], inv);
            if (p.Length > 6) sr.flipX = p[6] == "1";
            if (p.Length > 7) go.transform.localScale = Vector3.one * float.Parse(p[7], inv);
            sayac++;
        }
        Debug.Log("[Mahalle Postası] Mahalle kuruldu: " + sayac + " parça (Cevre altında).");
    }

    // Yol/zemin karoları arasında ince boşluk (alttaki çim yeşil çizgi gibi görünüyordu):
    // Mesh Type "Tight" karonun kenarını milim içeriden kesiyor. Full Rect = tam kare.
    // Ayrıca otomatik kesim (Multiple) yol_cikmaz'ı 512 yerine 487 piksel kesmişti; Single moda alıp tam kare yapıyoruz.
    static void KaroAyarlari()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Yol", "Assets/Art/Zemin" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (imp == null) continue;
            var ayar = new TextureImporterSettings();
            imp.ReadTextureSettings(ayar);
            bool degisti = false;
            if (ayar.spriteMeshType != SpriteMeshType.FullRect) { ayar.spriteMeshType = SpriteMeshType.FullRect; degisti = true; }
            // Ders 23 düzeltmesi: modu "ayar" üzerinden değiştir. Eskiden imp.spriteImportMode'u değiştirip sonra
            // SetTextureSettings(ayar) çağırıyorduk; ayar içindeki eski mod (Multiple) geri yazılıyordu.
            if (yol.EndsWith("yol_cikmaz.png") && ayar.spriteMode != (int)SpriteImportMode.Single)
            {
                ayar.spriteMode = (int)SpriteImportMode.Single;
                degisti = true;
            }
            if (ayar.wrapMode != TextureWrapMode.Clamp) { ayar.wrapMode = TextureWrapMode.Clamp; degisti = true; }
            if (!degisti) continue;
            imp.SetTextureSettings(ayar);
            imp.SaveAndReimport();
            Debug.Log("[Mahalle Postası] Karo ayarı (Full Rect): " + yol);
        }

        // Multiple -> Single olunca sahnedeki karoların görseli kopar (eski alt-sprite silinir) ya da hâlâ
        // kesik (487 px) olabilir. Adı "yol_cikmaz" olan her karoyu tam kare sprite'a yeniden bağla.
        var tamCikmaz = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Yol/yol_cikmaz.png");
        if (tamCikmaz == null || tamCikmaz.rect.height < 512f) return;
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!sr.gameObject.name.StartsWith("yol_cikmaz")) continue;
            if (sr.sprite == tamCikmaz) continue;
            Undo.RecordObject(sr, "Çıkmaz karo");
            sr.sprite = tamCikmaz;
            Debug.Log("[Mahalle Postası] Çıkmaz sokak karosu tam kareye bağlandı: " + sr.transform.position);
        }
    }

    // Seviye tasarımı ölçüsü: şerit 2.24 birim, motor 0.54 birim genişti (şeridin dörtte biri, yol otoban gibiydi).
    // PPU 360 -> 250: motor ~0.77 x 1.85 birim, şeride üç motor sığar. Sadece hâlâ bizim eski değerimiz (360) ise değişir.
    static void MotorBoyutu(GameObject arac)
    {
        foreach (var dosya in new[] { "Assets/Art/Arac/posta_motoru.png", "Assets/Art/Arac/posta_motoru_hasarli.png" })
        {
            var imp = AssetImporter.GetAtPath(dosya) as TextureImporter;
            if (imp == null || !Mathf.Approximately(imp.spritePixelsPerUnit, 360f)) continue;
            imp.spritePixelsPerUnit = 250f;
            imp.SaveAndReimport();
            Debug.Log("[Mahalle Postası] " + dosya + " PPU 360 -> 250.");
        }
        // Collider hâlâ ders 20'nin hesapladığı boyuttaysa yeni görsele göre güncelle (elle ayarladıysan dokunmaz).
        var kutu = arac.GetComponent<BoxCollider2D>();
        Transform cocuk = arac.transform.Find("posta_motoru");
        var sr = cocuk != null ? cocuk.GetComponent<SpriteRenderer>() : null;
        if (kutu != null && sr != null && sr.sprite != null)
        {
            Vector2 eski = new Vector2(193f, 462f) / 360f * 0.9f;
            if (Vector2.Distance(kutu.size, eski) < 0.02f)
            {
                Undo.RecordObject(kutu, "Collider boyutu");
                kutu.size = sr.sprite.bounds.size * 0.9f;
                Debug.Log("[Mahalle Postası] Motor collider'ı yeni boyuta göre güncellendi.");
            }
        }
    }

    // ---------------- Ders 22 ----------------
    // Hoca her ağaca/çite tek tek collider eklemek yerine büyük, düz çarpışma kutuları koydu:
    // "Ortam Çarpışması" boş ebeveyni + altında pembe Square'ler (Box Collider 2D) + en sonda Sprite Renderer kapalı.
    // Bizimki plan v2'ye göre: 3 ev bloğu (önde kapıya kadar 0.6 birimlik şerit açık), 4 kenar sınırı,
    // Çınaraltı Meydanı AÇIK (kestirme), sadece çınar gövdesi ve iki selvi engel.
    const string CarpismaAdi = "Ortam Carpisma";
    static readonly Color CarpismaRengi = new Color(1f, 0.17f, 0.84f, 0.6f);   // #FF2BD6: dünyada olmayan "çarpışma rengi"

    // Kutular plan v3'ten ve görsellerin GERÇEK sınırlarından hesaplandı (ilk sürümde kenar kutuları ağaçların
    // yarısını açıkta bırakıyordu). Sınırın iç kenarı = çınarın tacının kenarı.
    static readonly string[] CarpismaKutulari =
    {
        // ad | x | y | genişlik | yükseklik
        "Bag Evleri Kuzey|-20.48|13.1|15.36|9.64",
        "Bag Evleri Guney|-20.48|-7.38|15.36|19.88",
        "Cumbali Sokak|0|15.66|15.36|4.52",
        "Eski Carsi|0|-15.06|15.36|4.52",
        "Apartmanlar|20.48|2.86|15.36|9.64",
        "Doguca Evler|20.48|-12.5|15.36|9.64",
        "Cikmaz Parki Sol|15.36|12.8|5.12|10.24",
        "Cikmaz Parki Sag|25.6|12.8|5.12|10.24",
        "Cinar Govde|0|4.86|1.6|1.6",
        "Meydan Selvi 1|-6.66|6.66|0.46|2",
        "Meydan Selvi 2|6.66|6.66|0.46|2",
        "Meydan Selvi 3|-6.66|-6.66|0.46|2",
        "Meydan Selvi 4|6.66|-6.66|0.46|2",
        "Sinir Ust|0|26.36|77.68|5",
        "Sinir Alt|0|-26.36|77.68|5",
        "Sinir Sol|-36.6|0|5|57.2",
        "Sinir Sag|36.6|0|5|57.2"
    };

    static void OrtamCarpismasi()
    {
        var cevre = GameObject.Find(CevreAdi);
        if (cevre == null || cevre.transform.Find(PlanIsareti) == null) return;   // sadece plan v2 için
        var eskiCarp = GameObject.Find(CarpismaAdi);
        if (eskiCarp != null)
        {
            if (eskiCarp.transform.Find("_carp_v3") != null) return;              // var: elle ayarlarına dokunma
            Undo.RecordObject(eskiCarp, "Eski çarpışma");                           // eski plana aitse kapat
            eskiCarp.name = CarpismaAdi + "_eski";
            eskiCarp.SetActive(false);
        }

        var sp = HazirSpriteBul("Square");
        var grup = new GameObject(CarpismaAdi);
        Undo.RegisterCreatedObjectUndo(grup, CarpismaAdi);
        grup.transform.position = Vector3.zero;   // hoca: gruplamayı 0,0,0'a koy (Reset)
        new GameObject("_carp_v3").transform.SetParent(grup.transform, false);

        var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var satir in CarpismaKutulari)
        {
            var p = satir.Split('|');
            var go = new GameObject("Carpisma Kutusu (" + p[0] + ")");
            go.transform.SetParent(grup.transform, false);
            go.transform.localPosition = new Vector3(float.Parse(p[1], inv), float.Parse(p[2], inv), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.color = CarpismaRengi;
            sr.sortingOrder = 50;
            Vector2 boy = sp != null ? (Vector2)sp.bounds.size : Vector2.one;
            go.transform.localScale = new Vector3(float.Parse(p[3], inv) / boy.x, float.Parse(p[4], inv) / boy.y, 1f);
            go.AddComponent<BoxCollider2D>();   // Box Collider 2D (2D olana dikkat!)
            sr.enabled = false;                 // hocanın son adımı: oyuncu pembe kutuları görmesin
        }
        Debug.Log("[Mahalle Postası] Ortam Carpisma kuruldu (" + CarpismaKutulari.Length + " kutu, görünmez). " +
                  "Görmek için: Mahalle Postası > Çarpışma Kutularını Göster-Gizle.");
    }

    // Meydandan geçerken motor çınarın yapraklarının ALTINDAN geçsin: çınar Order 9 -> 12 (motor 10).
    static void CinarUste()
    {
        var cevre = GameObject.Find(CevreAdi);
        if (cevre == null) return;
        foreach (var sr in cevre.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr.sprite == null || !sr.sprite.name.StartsWith("agac_cinar")) continue;
            if (sr.transform.localScale.x < 1.5f || sr.sortingOrder != 9) continue;
            Undo.RecordObject(sr, "Çınar üstte");
            sr.sortingOrder = 12;
        }
    }

    [MenuItem("Mahalle Postası/Çarpışma Kutularını Göster-Gizle")]
    static void CarpismaGosterGizle()
    {
        var grup = GameObject.Find(CarpismaAdi);
        if (grup == null) { Debug.LogWarning("[Mahalle Postası] Önce Sahneyi Kur'a bas."); return; }
        var hepsi = grup.GetComponentsInChildren<SpriteRenderer>(true);
        bool goster = hepsi.Length > 0 && !hepsi[0].enabled;
        foreach (var sr in hepsi) { Undo.RecordObject(sr, "Çarpışma göster/gizle"); sr.enabled = goster; }
        EditorSceneManager.MarkSceneDirty(grup.scene);
        Debug.Log("[Mahalle Postası] Çarpışma kutuları " + (goster ? "görünür" : "gizli") + ".");
    }

    // ---------------- Ders 23 ----------------
    // Etiket (tag): objeye yapıştırılan bir isim kartı. Kod "neye çarptım?" sorusunu etiketle cevaplıyor.
    // Etiket önce oluşturulur (Tag Manager'da +), SONRA objeye atanır; iki ayrı adım.
    static void EtiketEkle(string etiket)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == etiket) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = etiket;
        tm.ApplyModifiedProperties();
        Debug.Log("[Mahalle Postası] Etiket eklendi: " + etiket);
    }

    // Collision.cs, Delivery.cs olarak yeniden adlandırıldı; geride kalan boş dosyayı temizle.
    static void EskiCollisionDosyasiniSil()
    {
        const string yol = "Assets/Scripts/Collision.cs";
        if (!System.IO.File.Exists(yol)) return;
        if (System.IO.File.ReadAllText(yol).Contains("class ")) return;   // içinde kod varsa dokunma
        AssetDatabase.DeleteAsset(yol);
        Debug.Log("[Mahalle Postası] Boş Collision.cs silindi (artık Delivery.cs).");
    }

    // Hoca: "Pickups and Customers" boş grubu (0,0,0), içinde dondurma (Package) ve canavar (Customer), ikisi de trigger.
    // Biz: paket Çınaraltı Meydanı'nda (motorun hemen solunda), müşteri Ayşe Teyze Cumbalı Sokak'ta orta evin kapısında.
    // Yol: meydandan paketi al -> kuzeyden çık -> Cumbalı Sokak -> Ayşe Teyze'nin iğnesine gir.
    static void PaketVeMusteri()
    {
        if (GameObject.Find("Paketler ve Musteriler") != null) return;   // var: elle taşıdıysan dokunma
        var grup = new GameObject("Paketler ve Musteriler");
        Undo.RegisterCreatedObjectUndo(grup, "Paketler ve Musteriler");
        grup.transform.position = Vector3.zero;

        var paket = TetikObje(grup, "Paket", "Assets/Art/Toplanabilir/paket.png", new Vector3(-3f, 2.6f, 0f), 1.6f, 9, "Package");
        var musteri = TetikObje(grup, "Musteri (Ayse Teyze)", "Assets/Art/Karakter/musteri_ayse.png", new Vector3(0f, 13.7f, 0f), 1f, 11, "Customer");
        if (musteri != null)
        {
            // İğne evin kapısının üstünde duruyor; tetik alanı aşağı, yola kadar uzansın ki motor kaldırımdan girebilsin.
            var kutu = musteri.GetComponent<BoxCollider2D>();
            kutu.size = new Vector2(1.6f, 2.6f);
            kutu.offset = new Vector2(0f, -0.7f);
        }
        if (paket != null && musteri != null)
            Debug.Log("[Mahalle Postası] Paket (meydan) ve müşteri Ayşe Teyze (Cumbalı Sokak) kuruldu.");
    }

    static GameObject TetikObje(GameObject grup, string ad, string gorsel, Vector3 yer, float olcek, int sira, string etiket)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(gorsel);
        if (sp == null) { Debug.LogWarning("[Mahalle Postası] Görsel yok: " + gorsel); return null; }
        var go = new GameObject(ad);
        go.transform.SetParent(grup.transform, false);
        go.transform.localPosition = yer;
        go.transform.localScale = Vector3.one * olcek;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = sira;
        var kutu = go.AddComponent<BoxCollider2D>();
        kutu.isTrigger = true;   // içinden geçilecek (hoca: sık sık unuttuğum adım)
        go.tag = etiket;         // etiketi oluşturmak yetmez, objeye atamak da gerekir
        return go;
    }

    // ---------------- Ders 25 ----------------
    // Prefab = tarif. Sahnedeki objeyi (sprite + collider + etiket + ölçek) diske kaydeder; sahneye istediğin kadar
    // kopya (prefab instance) koyarsın. Birinde değişiklik yapıp Inspector'ın en üstünde Overrides > Apply All dersen
    // prefab ve TÜM kopyalar değişir. Konum ve döndürme kopyaya özeldir, prefaba geçmez; ölçek, collider, etiket geçer.
    // Hoca: önce Scripts ve Prefabs klasörleri (düzen), sonra pikabı Project'e sürükleyip prefab yaptı, 2-3 kopya koydu.
    // Biz: Paket prefabı + seviye tasarımında ayırdığımız iki ödül noktasına kopya (çıkmaz sokak sonu, batı sokağı).
    // Kopyalar SADECE prefab ilk oluşturulurken konur; sonra birini silersen ya da taşırsan araç geri koymaz.
    static void PaketPrefabi()
    {
        const string klasor = "Assets/Prefabs";
        const string yol = klasor + "/Paket.prefab";
        var grup = GameObject.Find("Paketler ve Musteriler");
        if (grup == null) return;
        if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) != null) return;   // prefab zaten var

        var paket = grup.transform.Find("Paket");
        if (paket == null) { Debug.LogWarning("[Mahalle Postası] Sahnede 'Paket' yok, prefab yapılamadı."); return; }
        if (!AssetDatabase.IsValidFolder(klasor)) AssetDatabase.CreateFolder("Assets", "Prefabs");

        // Hocanın "sürükle-bırak"ının kod hali: kaydet VE sahnedeki objeyi prefaba bağla (mavi küp olur).
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(paket.gameObject, yol, InteractionMode.UserAction);
        Debug.Log("[Mahalle Postası] Paket prefabı oluşturuldu: " + yol);

        KopyaKoy(prefab, grup, "Paket (Cikmaz Sokak)", new Vector3(20.48f, 10.6f, 0f));   // ödüllü çıkmaz
        KopyaKoy(prefab, grup, "Paket (Bati Sokagi)", new Vector3(-20.48f, 5.12f, 0f));
    }

    static void KopyaKoy(GameObject prefab, GameObject grup, string ad, Vector3 yer)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grup.transform);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.name = ad;
        go.transform.localPosition = yer;
    }

    // ---------------- Ders 27 ----------------
    // Hoca motora Particle System ekledi: Renderer > Material = Default-Particle (yoksa pembe kare çıkar),
    // Start Lifetime rastgele 0.2-0.7, pembe (dondurma) renk, Play On Awake KAPALI, Emission 30,
    // Simulation Space = World (Local olursa parçacıklar motorla birlikte döner, saçma görünür).
    // Biz: Postacı Nuri'nin çantası gibi posta sarısı-beyaz ışıltı. Sadece yoksa eklenir; senin ayarlarına dokunmaz.
    static void PaketIsiltisi(GameObject arac)
    {
        if (arac.GetComponent<ParticleSystem>() != null) return;
        var ps = Undo.AddComponent<ParticleSystem>(arac);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.25f), new Color(1f, 0.97f, 0.85f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = 30f;

        var shape = ps.shape;
        shape.radius = 0.3f;

        // Material: URP projesinde Particles Unlit; bulunamazsa Unity'nin hazır parçacık materyali.
        var r = arac.GetComponent<ParticleSystemRenderer>();
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat");
        if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
        if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
        if (mat != null) r.sharedMaterial = mat;
        else Debug.LogWarning("[Mahalle Postası] Parçacık materyali bulunamadı: Particle System > Renderer > Material'den Default-Particle seç.");
        r.sortingOrder = 9;   // motorun (10) hemen altında: ışıltı motorun arkasından saçılır

        Debug.Log("[Mahalle Postası] PostaMotoru'na paket ışıltısı (Particle System) eklendi.");
    }

    // ---------------- Ders 28 ----------------
    // Hoca: "pickup speed" görselini sahneye koydu, Box Collider 2D + Is Trigger + "Boost" etiketi, adı "Boost Item",
    // pikapların grubuna koydu ve prefab yaptı. Biz: çay bardağı (cay_boost). Prefab + seviye tasarımına göre yerleşim:
    //  - Meydan: motorun hemen önünde (hocanın test yeri gibi).
    //  - Güney düzlüğü (alt çevre yolu) ve doğu caddesi: uzun düz yollar, hız orada keyifli; virajda hız = çarpma.
    // Sadece prefab ilk kez oluşturulurken kurulur; sonra taşırsan/silersen dokunmaz.
    static void CayBoostlari()
    {
        const string yol = "Assets/Prefabs/CayBoost.prefab";
        var grup = GameObject.Find("Paketler ve Musteriler");
        if (grup == null) return;
        if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) != null) return;
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        var ilk = TetikObje(grup, "Cay Boost (Meydan)", "Assets/Art/Toplanabilir/cay_boost.png", new Vector3(0f, 2.4f, 0f), 1.6f, 9, "Boost");
        if (ilk == null) return;
        Undo.RegisterCreatedObjectUndo(ilk, "Cay Boost");
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(ilk, yol, InteractionMode.UserAction);
        KopyaKoy(prefab, grup, "Cay Boost (Guney Duzlugu)", new Vector3(-15.36f, -20.48f, 0f));
        KopyaKoy(prefab, grup, "Cay Boost (Dogu Caddesi)", new Vector3(10.24f, 15.36f, 0f));
        Debug.Log("[Mahalle Postası] Çay boost prefabı ve 3 bardak kuruldu.");
    }

    // ---------------- Ders 29 ----------------
    // Toparlama: hoca 5 paket + 5 müşteri koydu (sayılar eşit), müşteriyi de prefab yaptı, teslimde müşteriyi yok etti.
    // Biz: müşteri prefabı Ayşe Teyze'den; diğer 4 müşteri aynı prefabın kopyası, sadece görseli farklı
    // (kopyada sprite değiştirmek = "instance override"; collider, etiket, tetik alanı prefabdan gelir).
    // Her müşteri farklı semtte, bir evin kapısında; paketler mahallenin farklı uçlarında.
    static void MusterilerVePaketler()
    {
        const string yol = "Assets/Prefabs/Musteri.prefab";
        var grup = GameObject.Find("Paketler ve Musteriler");
        if (grup == null) return;
        if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) != null) return;   // bir kez kurulur
        var ayse = grup.transform.Find("Musteri (Ayse Teyze)");
        if (ayse == null) { Debug.LogWarning("[Mahalle Postası] Ayşe Teyze bulunamadı; müşteri prefabı yapılamadı."); return; }
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(ayse.gameObject, yol, InteractionMode.UserAction);
        MusteriKopya(prefab, grup, "Musteri (Bakkal Cemil)", "musteri_cemil.png", new Vector3(0f, -17.02f, 0f));     // Eski Çarşı
        MusteriKopya(prefab, grup, "Musteri (Kapici Rasim)", "musteri_rasim.png", new Vector3(20.48f, -1.66f, 0f));  // Apartmanlar
        MusteriKopya(prefab, grup, "Musteri (Eczaci Selma)", "musteri_selma.png", new Vector3(15.36f, -17.02f, 0f)); // Doğu Evleri
        MusteriKopya(prefab, grup, "Musteri (Hasan Abi)", "musteri_hasan.png", new Vector3(-20.48f, 8.58f, 0f));     // Bağ Evleri

        var paket = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Paket.prefab");
        if (paket != null)
        {
            KopyaKoy(paket, grup, "Paket (Kuzey Yolu)", new Vector3(-15.36f, 20.48f, 0f));
            KopyaKoy(paket, grup, "Paket (Guney Yolu)", new Vector3(15.36f, -20.48f, 0f));
        }
        Debug.Log("[Mahalle Postası] Müşteri prefabı + 5 müşteri, toplam 5 paket kuruldu.");
    }

    static void MusteriKopya(GameObject prefab, GameObject grup, string ad, string gorsel, Vector3 yer)
    {
        KopyaKoy(prefab, grup, ad, yer);
        var go = grup.transform.Find(ad);
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Karakter/" + gorsel);
        if (go != null && sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
    }

    // Hoca: tüm çarpışma kutularına "World Collision" etiketi; Driver sadece bunlara çarpınca yavaşlıyor.
    static void DunyaCarpismaEtiketi()
    {
        var grup = GameObject.Find(CarpismaAdi);
        if (grup == null) return;
        foreach (var kutu in grup.GetComponentsInChildren<BoxCollider2D>(true))
        {
            if (!kutu.gameObject.CompareTag("Untagged")) continue;   // elle verdiğin etikete dokunma
            Undo.RecordObject(kutu.gameObject, "WorldCollision");
            kutu.gameObject.tag = "WorldCollision";
        }
    }

    // Hoca: Hierarchy > UI > Text - TextMeshPro (Canvas otomatik gelir), sol üste sabitle (anchor), "Boost!", 50 punto,
    // adı "Boost Text"; Driver'daki boostText alanına sürükle. Biz: "ÇAY GÜCÜ!", posta sarısı.
    static void CayYazisi(GameObject arac)
    {
        // Ders 29 düzeltmesi: eskiden "TMP Settings var mı?" diye FindAssets ile bakıyorduk; şablondan gelen
        // TextMesh Pro klasöründe bu arama boş döndü ve yazı hiç kurulmadı (Boost Text = None -> NullReference).
        // Artık doğrudan fontu yüklüyoruz; font varsa yazı kurulur ve font açıkça atanır.
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (font == null)
        {
            var bulunan = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (bulunan.Length > 0) font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(bulunan[0]));
        }
        if (font == null)
        {
            // Font yok: TMP Essentials içe aktarılmamış. Unity hocaya da bunu sordu.
            var tip = TipBul("TMPro.TMP_PackageResourceImporter");
            var m = tip != null ? tip.GetMethod("ImportResources", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static) : null;
            if (m != null)
            {
                m.Invoke(null, new object[] { true, false, false });
                Debug.Log("[Mahalle Postası] TMP Essential Resources içe aktarılıyor. Bitince Sahneyi Kur'a BİR KEZ DAHA bas.");
            }
            else Debug.LogWarning("[Mahalle Postası] Window > TextMeshPro > Import TMP Essential Resources'a bas, sonra Sahneyi Kur'a tekrar bas.");
            return;
        }

        var driver = arac.GetComponent<Driver>();
        if (driver == null) return;
        var so = new SerializedObject(driver);
        var alan = so.FindProperty("boostText");
        if (alan == null || alan.objectReferenceValue != null) return;   // zaten bağlı: dokunma

        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null || canvasGo.GetComponent<Canvas>() == null)
        {
            canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Canvas");
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;   // her ekran boyutunda aynı oran
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        var yaziGo = new GameObject("Cay Text", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(yaziGo, "Cay Text");
        yaziGo.transform.SetParent(canvasGo.transform, false);
        var rt = yaziGo.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);   // anchor: sol üst köşe
        rt.anchoredPosition = new Vector2(40f, -30f);
        rt.sizeDelta = new Vector2(600f, 80f);
        var tmp = yaziGo.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = "ÇAY GÜCÜ!";
        tmp.fontSize = 50f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(1f, 0.82f, 0.25f);

        alan.objectReferenceValue = tmp;   // hocanın "sürükle-bırak el sıkışması"
        so.ApplyModifiedProperties();
        Debug.Log("[Mahalle Postası] Canvas + 'ÇAY GÜCÜ!' yazısı kuruldu ve Driver'a bağlandı.");
    }

    // ================= EK MEKANİKLER (kursta yok, bizim) =================

    static void SahneyiBuildeEkle()
    {
        var liste = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (liste.Exists(s => s.path == SahneYolu)) return;
        liste.Insert(0, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();
        Debug.Log("[Mahalle Postası] Sahne Build listesine eklendi ([R] ile yeniden başlatma için).");
    }

    static TMP_FontAsset FontBul()
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (font == null)
        {
            var bulunan = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (bulunan.Length > 0) font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(bulunan[0]));
        }
        if (font == null) Debug.LogWarning("[Mahalle Postası] TMP fontu yok; ek mekaniklerin yazıları kurulamadı. TMP Essentials'ı içe aktar, tekrar bas.");
        return font;
    }

    static Transform HudCanvas()
    {
        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null || canvasGo.GetComponent<Canvas>() == null)
        {
            canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Canvas");
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }
        return canvasGo.transform;
    }

    // UI kutusu (Image). Varsa dokunmaz, olanı döndürür.
    static RectTransform UiKutu(Transform ebeveyn, string ad, Vector2 anchorPivot, Vector2 konum, Vector2 boyut, Color renk)
    {
        var var_ = ebeveyn.Find(ad);
        if (var_ != null) return (RectTransform)var_;
        var go = new GameObject(ad, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(ebeveyn, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchorPivot;
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        var img = go.AddComponent<Image>();
        img.color = renk;
        return rt;
    }

    // Kutu tüm ebeveyni kaplasın (karartma paneli gibi).
    static RectTransform UiTamEkran(Transform ebeveyn, string ad, Color renk)
    {
        var rt = UiKutu(ebeveyn, ad, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, renk);
        if (rt.anchorMin == rt.anchorMax) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero; }
        return rt;
    }

    // TMP yazısı. Varsa dokunmaz (elle değiştirdiğin yazı/konum korunur).
    static TMP_Text HudYazi(Transform ebeveyn, string ad, Vector2 anchorPivot, Vector2 konum, Vector2 boyut,
                            float punto, Color renk, TextAlignmentOptions hiza, TMP_FontAsset font, string metin, bool kalin = false)
    {
        var var_ = Torun(ebeveyn, ad);   // Ek 6e: panele taşınmış yazıyı da bul (yoksa kopyası yaratılıyordu)
        if (var_ != null) return var_.GetComponent<TMP_Text>();
        var go = new GameObject(ad, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(ebeveyn, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchorPivot;
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = metin;
        tmp.fontSize = punto;
        tmp.color = renk;
        tmp.alignment = hiza;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        if (kalin) tmp.fontStyle = FontStyles.Bold;
        tmp.raycastTarget = false;
        return tmp;
    }

    // Script alanını SADECE boşsa bağlar (Inspector'da elle değiştirdiysen dokunmaz).
    static void Bagla(Object hedef, string alan, Object deger)
    {
        if (hedef == null || deger == null) return;
        var so = new SerializedObject(hedef);
        var p = so.FindProperty(alan);
        if (p == null || p.objectReferenceValue != null) return;
        p.objectReferenceValue = deger;
        so.ApplyModifiedProperties();
    }

    static T BilesenEkle<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    // ---------------- Ek 3: Hasarlı motor ----------------
    // MotorHasari scripti + egzozdan gri duman (hasarlıyken) + sol altta "Motor: Sağlam" yazısı.
    static void EkMotorHasari(GameObject arac, TMP_FontAsset font)
    {
        var hasar = BilesenEkle<MotorHasari>(arac);

        var duman = arac.transform.Find("Duman");
        if (duman == null)
        {
            var go = new GameObject("Duman");
            Undo.RegisterCreatedObjectUndo(go, "Duman");
            go.transform.SetParent(arac.transform, false);
            go.transform.localPosition = new Vector3(0f, -0.8f, 0f);   // motorun arkası (egzoz). Elle kaydırabilirsin.
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.35f, 0.35f, 0.35f, 0.8f), new Color(0.6f, 0.6f, 0.6f, 0.6f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 14f;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = 0.15f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);
            var boy = ps.sizeOverLifetime; boy.enabled = true;
            boy.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.6f));
            var r = go.GetComponent<ParticleSystemRenderer>();
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat");
            if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
            if (mat != null) r.sharedMaterial = mat;
            r.sortingOrder = 9;
            duman = go.transform;
        }

        var canvas = HudCanvas();
        var motorText = HudYazi(canvas, "Motor Text", new Vector2(0f, 0f), new Vector2(40f, 30f), new Vector2(700f, 60f),
                                36f, new Color(0.55f, 0.95f, 0.55f), TextAlignmentOptions.BottomLeft, font, "Motor: Sağlam", true);

        var gorsel = arac.transform.Find("posta_motoru");
        if (gorsel != null) Bagla(hasar, "motorGorseli", gorsel.GetComponent<SpriteRenderer>());
        Bagla(hasar, "saglamSprite", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Arac/posta_motoru.png"));
        Bagla(hasar, "hasarliSprite", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Arac/posta_motoru_hasarli.png"));
        Bagla(hasar, "duman", duman.GetComponent<ParticleSystem>());
        Bagla(hasar, "motorText", motorText);
    }

    // ---------------- Ek 1: Zaman + bahşiş ----------------
    // TeslimatSayaci + üst şerit (para, hedef, süre), alt mesaj, mesai sonu paneli, motorun yanında hedef oku.
    static void EkTeslimatSayaci(GameObject arac, TMP_FontAsset font)
    {
        var sayaci = BilesenEkle<TeslimatSayaci>(arac);
        var canvas = HudCanvas();
        var sari = new Color(1f, 0.82f, 0.25f);

        // Okunabilirlik için üstte yarı saydam şerit. En arkada dursun (ilk çocuk).
        var serit = UiKutu(canvas, "Ust Serit", new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 150f), new Color(0f, 0f, 0f, 0.35f));
        if (serit.anchorMin.x == 0.5f) { serit.anchorMin = new Vector2(0f, 1f); serit.anchorMax = new Vector2(1f, 1f); serit.sizeDelta = new Vector2(0f, 150f); }
        serit.SetAsFirstSibling();
        serit.GetComponent<Image>().raycastTarget = false;

        var para = HudYazi(canvas, "Para Text", new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(500f, 80f),
                           50f, sari, TextAlignmentOptions.TopRight, font, "0 TL", true);
        var hedefT = HudYazi(canvas, "Hedef Text", new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(1000f, 60f),
                             40f, Color.white, TextAlignmentOptions.Top, font, "Mahalledeki kolilerden birini al", true);
        var sure = HudYazi(canvas, "Sure Text", new Vector2(0.5f, 1f), new Vector2(0f, -85f), new Vector2(700f, 55f),
                           34f, Color.white, TextAlignmentOptions.Top, font, "");
        var mesaj = HudYazi(canvas, "Mesaj Text", new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(1500f, 70f),
                            36f, sari, TextAlignmentOptions.Bottom, font, "", true);

        // (Ek 5'ten beri mesai sonu ekranı "Gun Sonu Ekrani"; eski Bitis Paneli kurulmaz.)

        // Hedef oku: motorun çocuğu, script her kare yerini ve yönünü ayarlar.
        const string okYolu = "Assets/Art/UI/hedef_ok.png";
        var imp = AssetImporter.GetAtPath(okYolu) as TextureImporter;
        if (imp != null && (imp.textureType != TextureImporterType.Sprite || imp.spritePixelsPerUnit != 200f))
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 200f;   // 128 px -> 0.64 birim
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }
        var ok = arac.transform.Find("Hedef Oku");
        if (ok == null)
        {
            var go = new GameObject("Hedef Oku");
            Undo.RegisterCreatedObjectUndo(go, "Hedef Oku");
            go.transform.SetParent(arac.transform, false);
            go.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(okYolu);
            sr.sortingOrder = 15;   // her şeyin üstünde
            if (sr.sprite == null) Debug.LogWarning("[Mahalle Postası] hedef_ok.png bulunamadı; Hedef Oku'na sprite'ı elle ata.");
            ok = go.transform;
        }

        Bagla(sayaci, "hedefOku", ok);
        Bagla(sayaci, "paraText", para);
        Bagla(sayaci, "hedefText", hedefT);
        Bagla(sayaci, "sureText", sure);
        Bagla(sayaci, "mesajText", mesaj);
    }

    // ---------------- Ek 2: Muhtar Bey kartı ----------------
    // Kart verileri: musteri | metin | evet cevabı | para | süre | hasar | sonuç | hayır cevabı | para | süre | hasar | sonuç
    // Sadece Assets/Kartlar'da o dosya YOKSA oluşturulur; sonra kartları Inspector'dan istediğin gibi değiştir.
    static readonly string[] KartVerisi =
    {
        "Ayse_1|Ayse Teyze|Kedi yine Nermin'in çatısına çıktı! İndiriver evladım, sana börek sararım.|İndiririm teyze|25|-4|0|Ayşe Teyze: \"Börek sıcak sıcak, al bakayım!\"|Acelem var teyze|-10|0|0|Ayşe Teyze: \"Öyleyse bahşişi geri ver!\"",
        "Ayse_2|Ayse Teyze|Bu kavanozlar torunuma gidecek, içi reçel. Yolun üstüyse götürüver?|Götürürüm teyze|35|-5|0|Ayşe Teyze: \"Kırılırsa bilmem ha, ona göre!\"|Kargoya ver teyze|0|0|0|Ayşe Teyze: \"Kargo mu? O paraya bir kavanoz daha yaparım!\"",
        "Cemil_1|Bakkal Cemil|Veresiye defterini Rasim'e uğratsana, borcunu bir görsün. Ekmek paramız bu!|Uğratırım abi|30|-4|0|Cemil: \"Helal! Rasim'in suratını sonra anlatırsın.\"|Ben postacıyım abi|-5|0|0|Cemil: \"Postacıymış... Ekmeğe zam geldi o zaman.\"",
        "Cemil_2|Bakkal Cemil|Motor tıkırdıyor gibi. Arkada çırak var, bir baksın mı? 40 lira, dostluğuna.|Baksın abi|-40|-3|-4|Çırak: \"Abi bu bujiyi kim taktı ya?\" Motor tamir.|Gerek yok abi|0|0|1|Cemil: \"Tıkırtı kendi kendine geçmez, benden söylemesi.\"",
        "Rasim_1|Kapici Rasim|Aramızda kalsın, arka sokaktan kestirme var. Göstereyim mi? Çay parasına.|Göster Rasim|-15|8|0|Rasim: \"Bostanın yanından sap. Kimseye söyleme ama.\"|Yolu bilirim|0|0|0|Rasim: \"Sen bilirsin. Ben söyledim, aklında olsun.\"",
        "Rasim_2|Kapici Rasim|Yönetici çay parası topluyor. Sen de koy bir şey, kapıyı sana hep açık tutarım.|Koy 20 lira|-20|5|0|Rasim: \"Eyvallah. Bu kapı artık sana hep açık.\"|Sonra Rasim|0|-3|0|Rasim: \"Sonra... Kapı da sonra açılır o zaman.\"",
        "Selma_1|Eczaci Selma|Ayşe Hanım'ın ilacı hazır, akşama yetişmesi lazım. Siz götürebilir misiniz?|Yetiştiririm|35|-4|0|Selma: \"Sağ olun. Geç kalırsa ararım ama, söyleyeyim.\"|Yarın getiririm|0|0|0|Selma: \"Gerek yok, dükkanı kapatınca kendim götürürüm.\"",
        "Selma_2|Eczaci Selma|Motorunuz vuruk vuruk olmuş. Biraz yavaş gidin, rica ediyorum.|Haklısınız|0|-4|-1|Selma: \"Yavaş giden geç kalır ama sağ kalır.\" Bir darbe gitti.|Postacıyım abla|0|0|0|Selma: \"Sonra gelip yara bandı istemeyin, söyledim.\"",
        "Hasan_1|Hasan Abi|Gel bir el tavla at abi, çayın benden! Maç da başlıyor, kaçma.|Bir el atalım|15|-6|0|Hasan: \"Yendin be! Al şunu, bahşiş benden.\"|Akşama abi|0|0|0|Hasan: \"Kaçtı yine, kaçtı! Akşam bekliyorum.\"",
        "Hasan_2|Hasan Abi|Kahveye on çay söyledim, tepsiyi motorla getirsene. Bahşişi dolgun, söz!|Getiririm abi|45|0|1|Hasan: \"Bir bardak döküldü ama olsun, eline sağlık!\"|Motor tepsi taşımaz|-5|0|0|Hasan: \"Peh! Çaylar soğudu, bu da senin hatan.\"",
    };

    static void KartlariOlustur()
    {
        const string klasor = "Assets/Kartlar";
        if (!AssetDatabase.IsValidFolder(klasor)) AssetDatabase.CreateFolder("Assets", "Kartlar");
        int yeni = 0;
        foreach (var satir in KartVerisi)
        {
            var p = satir.Split('|');
            string yol = klasor + "/" + p[0] + ".asset";
            if (AssetDatabase.LoadAssetAtPath<TeslimatKarti>(yol) != null) continue;
            var k = ScriptableObject.CreateInstance<TeslimatKarti>();
            k.musteri = p[1];
            k.metin = p[2];
            k.evetCevabi = p[3];
            k.evet = new KartEtkisi { para = int.Parse(p[4]), sureBonusu = float.Parse(p[5], System.Globalization.CultureInfo.InvariantCulture), hasar = int.Parse(p[6]), sonuc = p[7] };
            k.hayirCevabi = p[8];
            k.hayir = new KartEtkisi { para = int.Parse(p[9]), sureBonusu = float.Parse(p[10], System.Globalization.CultureInfo.InvariantCulture), hasar = int.Parse(p[11]), sonuc = p[12] };
            AssetDatabase.CreateAsset(k, yol);
            yeni++;
        }
        if (yeni > 0) { AssetDatabase.SaveAssets(); Debug.Log("[Mahalle Postası] " + yeni + " teslimat kartı oluşturuldu (Assets/Kartlar)."); }
    }

    static void EkMuhtarKartlari(GameObject arac, TMP_FontAsset font)
    {
        KartlariOlustur();
        var canvas = HudCanvas();
        var koyu = new Color(0.17f, 0.12f, 0.10f);

        var yonetici = canvas.Find("Muhtar Kartlari");
        if (yonetici == null)
        {
            var go = new GameObject("Muhtar Kartlari", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go, "Muhtar Kartlari");
            go.transform.SetParent(canvas, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
            yonetici = go.transform;
        }
        yonetici.SetAsLastSibling();   // kart her şeyin önünde
        var mk = BilesenEkle<MuhtarKartlari>(yonetici.gameObject);

        var panel = yonetici.Find("Kart Paneli");
        if (panel == null)
        {
            var p = UiTamEkran(yonetici, "Kart Paneli", new Color(0f, 0f, 0f, 0.55f));
            var kart = UiKutu(p, "Kart", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000f, 600f), new Color(0.97f, 0.91f, 0.78f));
            HudYazi(kart, "Ust Yazi", new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(900f, 40f),
                    26f, new Color(0.70f, 0.15f, 0.12f), TextAlignmentOptions.Top, font, "MUHTAR BEY'İN MAHALLESİ", true);
            var portre = UiKutu(kart, "Portre", new Vector2(0f, 1f), new Vector2(40f, -80f), new Vector2(200f, 200f), Color.white);
            portre.GetComponent<Image>().preserveAspect = true;
            HudYazi(kart, "Isim Text", new Vector2(0f, 1f), new Vector2(270f, -80f), new Vector2(690f, 60f),
                    42f, koyu, TextAlignmentOptions.TopLeft, font, "Ayşe Teyze", true);
            HudYazi(kart, "Metin Text", new Vector2(0f, 1f), new Vector2(270f, -150f), new Vector2(690f, 190f),
                    34f, koyu, TextAlignmentOptions.TopLeft, font, "\"Kart metni\"");
            HudYazi(kart, "Sonuc Text", new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(920f, 110f),
                    30f, new Color(0.45f, 0.18f, 0.12f), TextAlignmentOptions.Center, font, "");
            var sol = UiKutu(kart, "Sol Kutu", new Vector2(0f, 0f), new Vector2(40f, 40f), new Vector2(440f, 90f), new Color(0.85f, 0.42f, 0.36f));
            HudYazi(sol, "Sol Text", new Vector2(0f, 0.5f), new Vector2(25f, 0f), new Vector2(400f, 80f),
                    32f, Color.white, TextAlignmentOptions.Left, font, "[A]  Hayır", true);
            var sag = UiKutu(kart, "Sag Kutu", new Vector2(1f, 0f), new Vector2(-40f, 40f), new Vector2(440f, 90f), new Color(0.38f, 0.66f, 0.40f));
            HudYazi(sag, "Sag Text", new Vector2(1f, 0.5f), new Vector2(-25f, 0f), new Vector2(400f, 80f),
                    32f, Color.white, TextAlignmentOptions.Right, font, "Evet  [D]", true);
            p.gameObject.SetActive(false);   // oyunda kapalı başlar; düzenlemek için Hierarchy'de aç
            panel = p;
        }

        var k = panel.Find("Kart");
        Bagla(mk, "panel", panel.gameObject);
        if (k != null)
        {
            var portreT = k.Find("Portre");
            if (portreT != null) Bagla(mk, "portre", portreT.GetComponent<Image>());
            Bagla(mk, "isimText", Bul<TMP_Text>(k, "Isim Text"));
            Bagla(mk, "metinText", Bul<TMP_Text>(k, "Metin Text"));
            Bagla(mk, "sonucText", Bul<TMP_Text>(k, "Sonuc Text"));
            Bagla(mk, "solText", Bul<TMP_Text>(k, "Sol Kutu/Sol Text"));
            Bagla(mk, "sagText", Bul<TMP_Text>(k, "Sag Kutu/Sag Text"));
        }
        Bagla(mk, "sayaci", arac.GetComponent<TeslimatSayaci>());
        Bagla(mk, "motor", arac.GetComponent<MotorHasari>());
        Bagla(arac.GetComponent<TeslimatSayaci>(), "kartlar", mk);

        // Kart listesi boşsa Assets/Kartlar'daki bütün kartları koy (yeni kart ekleyince listeye elle de sürükleyebilirsin).
        var so = new SerializedObject(mk);
        var dizi = so.FindProperty("kartlar");
        if (dizi != null && dizi.arraySize == 0)
        {
            var guidler = AssetDatabase.FindAssets("t:TeslimatKarti", new[] { "Assets/Kartlar" });
            dizi.arraySize = guidler.Length;
            for (int i = 0; i < guidler.Length; i++)
                dizi.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<TeslimatKarti>(AssetDatabase.GUIDToAssetPath(guidler[i]));
            so.ApplyModifiedProperties();
            Debug.Log("[Mahalle Postası] Muhtar Bey kartları bağlandı: " + guidler.Length + " kart.");
        }
    }

    static T Bul<T>(Transform ebeveyn, string yol) where T : Component
    {
        var t = ebeveyn.Find(yol);
        return t != null ? t.GetComponent<T>() : null;
    }

    // ---------------- Ek 4-5: Gün döngüsü + gün sonu geliştirme ekranı ----------------
    // GunDongusu (motorda) + sağ üstte saat + "Gun Sonu Ekrani" (4 geliştirme kartı, tıklanır düğmeler).
    // Görseller: Assets/Art/UI/Gelistirme/ altına ChatGPT'den gelen PNG'leri koy, Sahneyi Kur'a tekrar bas:
    //   gun_sonu_arka.png, kart_zemin.png, ikon_motor.png, ikon_kasko.png, ikon_cay.png, ikon_bahsis.png
    // Sadece BOŞ görsel yuvalarına atanır; elle koyduğun görsele dokunmaz.
    const string GelistirmeGorselleri = "Assets/Art/UI/Gelistirme/";
    static readonly string[] IkonDosyalari = { "ikon_motor.png", "ikon_kasko.png", "ikon_cay.png", "ikon_bahsis.png" };

    static void EkGunDongusu(GameObject arac, TMP_FontAsset font)
    {
        var canvas = HudCanvas();
        var koyu = new Color(0.17f, 0.12f, 0.10f);
        var sari = new Color(1f, 0.82f, 0.25f);

        // Ek 4'ün yazılı "Bitis Paneli" artık yok; yerine görselli ekran geliyor. (Ctrl+Z ile geri alınabilir.)
        var eski = canvas.Find("Bitis Paneli");
        if (eski != null) { Undo.DestroyObjectImmediate(eski.gameObject); Debug.Log("[Mahalle Postası] Eski Bitis Paneli kaldırıldı (yerine Gun Sonu Ekrani)."); }

        var gun = BilesenEkle<GunDongusu>(arac);
        var saat = HudYazi(canvas, "Saat Text", new Vector2(1f, 1f), new Vector2(-40f, -95f), new Vector2(500f, 55f),
                           36f, Color.white, TextAlignmentOptions.TopRight, font, "Gün 1   09:00", true);

        // Tıklanır düğmeler için EventSystem (yeni Input System modülüyle).
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
            Undo.RegisterCreatedObjectUndo(es, "EventSystem");
            var modul = TipBul("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
            if (modul != null) es.AddComponent(modul);
            else es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            Debug.Log("[Mahalle Postası] EventSystem eklendi (düğmelere tıklamak için).");
        }

        var ekran = canvas.Find("Gun Sonu Ekrani");
        if (ekran == null)
        {
            var p = UiTamEkran(canvas, "Gun Sonu Ekrani", new Color(0.08f, 0.06f, 0.10f, 0.95f));
            var arka = UiTamEkran(p, "Arka Plan", new Color(1f, 1f, 1f, 0f));   // görsel gelene kadar görünmez
            arka.GetComponent<Image>().raycastTarget = false;
            // ChatGPT görseli 3:2 (1536x1024); ekran 16:9. Envelope = ekranı tam kaplar, taşan kenarı kırpar, esnetmez.
            var fit = arka.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 1.5f;
            UiTamEkran(p, "Karartma", new Color(0f, 0f, 0f, 0.35f)).GetComponent<Image>().raycastTarget = false;

            HudYazi(p, "Baslik Text", new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(1200f, 110f),
                    80f, sari, TextAlignmentOptions.Top, font, "GÜN 1 BİTTİ", true);
            HudYazi(p, "Ozet Text", new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(1500f, 100f),
                    36f, Color.white, TextAlignmentOptions.Top, font, "5/5 teslimat   Kazanç: 0 TL");
            HudYazi(p, "Cuzdan Text", new Vector2(0.5f, 1f), new Vector2(0f, -255f), new Vector2(800f, 60f),
                    44f, sari, TextAlignmentOptions.Top, font, "Cüzdan: 0 TL", true);

            float[] xler = { -630f, -210f, 210f, 630f };
            for (int i = 0; i < 4; i++)
            {
                var kart = UiKutu(p, "Kart " + (i + 1), new Vector2(0.5f, 0.5f), new Vector2(xler[i], -50f), new Vector2(360f, 540f),   // 2:3, ChatGPT kart görseliyle aynı oran
                                  new Color(0.97f, 0.91f, 0.78f));
                var ikon = UiKutu(kart, "Ikon", new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(200f, 200f), new Color(0.8f, 0.75f, 0.65f, 0.6f));
                ikon.GetComponent<Image>().preserveAspect = true;
                HudYazi(kart, "Ad Text", new Vector2(0.5f, 1f), new Vector2(0f, -250f), new Vector2(320f, 50f),
                        36f, koyu, TextAlignmentOptions.Top, font, "Geliştirme", true);
                HudYazi(kart, "Etki Text", new Vector2(0.5f, 1f), new Vector2(0f, -303f), new Vector2(320f, 40f),
                        28f, koyu, TextAlignmentOptions.Top, font, "Etki");
                HudYazi(kart, "Seviye Text", new Vector2(0.5f, 1f), new Vector2(0f, -345f), new Vector2(320f, 36f),
                        24f, new Color(0.45f, 0.35f, 0.28f), TextAlignmentOptions.Top, font, "Seviye 0/3");
                HudYazi(kart, "Fiyat Text", new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(320f, 44f),
                        34f, koyu, TextAlignmentOptions.Bottom, font, "0 TL", true);
                UiButon(kart, "Al Buton", new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(280f, 70f),
                        new Color(0.85f, 0.42f, 0.36f), "AL  [" + (i + 1) + "]", font, 30f);
            }

            HudYazi(p, "Mesaj Text", new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(1400f, 50f),
                    32f, Color.white, TextAlignmentOptions.Bottom, font, "");
            UiButon(p, "Yeni Gun Buton", new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(560f, 80f),
                    new Color(0.38f, 0.66f, 0.40f), "YENİ GÜNE BAŞLA  [Boşluk]", font, 34f);

            p.gameObject.SetActive(false);   // oyunda kapalı başlar; düzenlemek için Hierarchy'de aç
            ekran = p;
        }
        ekran.SetAsLastSibling();

        // Görseller (varsa ve yuva boşsa).
        GorselYuvasi(ekran.Find("Arka Plan"), "gun_sonu_arka.png", false);
        for (int i = 0; i < 4; i++)
        {
            var kart = ekran.Find("Kart " + (i + 1));
            if (kart == null) continue;
            GorselYuvasi(kart, "kart_zemin.png", false);
            GorselYuvasi(kart.Find("Ikon"), IkonDosyalari[i], true);
        }

        // Bağlantılar (sadece boş alanlar).
        var dukkan = BilesenEkle<GelistirmeDukkani>(ekran.gameObject);
        Bagla(dukkan, "baslikText", Bul<TMP_Text>(ekran, "Baslik Text"));
        Bagla(dukkan, "ozetText", Bul<TMP_Text>(ekran, "Ozet Text"));
        Bagla(dukkan, "cuzdanText", Bul<TMP_Text>(ekran, "Cuzdan Text"));
        Bagla(dukkan, "mesajText", Bul<TMP_Text>(ekran, "Mesaj Text"));
        Bagla(dukkan, "yeniGunButon", Bul<Button>(ekran, "Yeni Gun Buton"));
        var so = new SerializedObject(dukkan);
        var dizi = so.FindProperty("kartlar");
        if (dizi != null)
        {
            if (dizi.arraySize < 4) dizi.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                var kart = ekran.Find("Kart " + (i + 1));
                if (kart == null) continue;
                var e = dizi.GetArrayElementAtIndex(i);
                AlanDoldur(e, "adText", Bul<TMP_Text>(kart, "Ad Text"));
                AlanDoldur(e, "etkiText", Bul<TMP_Text>(kart, "Etki Text"));
                AlanDoldur(e, "seviyeText", Bul<TMP_Text>(kart, "Seviye Text"));
                AlanDoldur(e, "fiyatText", Bul<TMP_Text>(kart, "Fiyat Text"));
                AlanDoldur(e, "alButon", Bul<Button>(kart, "Al Buton"));
            }
            so.ApplyModifiedProperties();
        }

        Bagla(gun, "saatText", saat);
        Bagla(gun, "sayaci", arac.GetComponent<TeslimatSayaci>());
        Bagla(gun, "dukkan", dukkan);
        Bagla(arac.GetComponent<TeslimatSayaci>(), "gunDongusu", gun);
    }

    static void AlanDoldur(SerializedProperty eleman, string alan, Object deger)
    {
        var p = eleman.FindPropertyRelative(alan);
        if (p != null && p.objectReferenceValue == null && deger != null) p.objectReferenceValue = deger;
    }

    // Ek 8b: düğme yazısı tek satır, kenarlardan pay bırakır, sığmazsa küçülür ("TAM EKRAN: KAPALI" iki satıra taşıyordu).
    static void DugmeYazisiniSigdir(Button b)
    {
        if (b == null) return;
        var t = b.GetComponentInChildren<TMP_Text>(true);
        if (t == null || t.enableAutoSizing) return;   // zaten ayarlı ya da elle ayarladın
        Undo.RecordObject(t, "Düğme yazısı");
        var rt = t.rectTransform;
        Undo.RecordObject(rt, "Düğme yazısı");
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(28f, 6f); rt.offsetMax = new Vector2(-28f, -6f);   // butonun süslü kenarına binmesin
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.alignment = TextAlignmentOptions.Center;
        t.fontSizeMax = t.fontSize;
        t.fontSizeMin = 16f;
        t.enableAutoSizing = true;
    }

    static void TumDugmeleriSigdir(Transform kok)
    {
        if (kok == null) return;
        foreach (var b in kok.GetComponentsInChildren<Button>(true)) DugmeYazisiniSigdir(b);
    }

    // Düğme = renkli kutu (Image) + Button + ortasında yazı. Varsa dokunmaz.
    static Button UiButon(Transform ebeveyn, string ad, Vector2 anchorPivot, Vector2 konum, Vector2 boyut,
                          Color renk, string yazi, TMP_FontAsset font, float punto)
    {
        var rt = UiKutu(ebeveyn, ad, anchorPivot, konum, boyut, renk);
        var b = rt.GetComponent<Button>();
        if (b == null)
        {
            b = Undo.AddComponent<Button>(rt.gameObject);
            b.targetGraphic = rt.GetComponent<Image>();
            var c = b.colors;
            c.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);   // parası yetmeyince soluk
            b.colors = c;
            HudYazi(rt, "Yazi", new Vector2(0.5f, 0.5f), Vector2.zero, boyut, punto, Color.white, TextAlignmentOptions.Center, font, yazi, true);
        }
        DugmeYazisiniSigdir(b);
        return b;
    }

    // Image yuvası boşsa Assets/Art/UI/Gelistirme/<dosya> varsa onu takar (Sprite olarak içe aktarır).
    static void GorselYuvasi(Transform t, string dosya, bool oranKoru)
    {
        if (t == null) return;
        var img = t.GetComponent<Image>();
        if (img == null || img.sprite != null) return;
        string yol = GelistirmeGorselleri + dosya;
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return;   // görsel henüz yok
        if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
        }
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (sp == null) return;
        Undo.RecordObject(img, "Görsel");
        img.sprite = sp;
        img.color = Color.white;
        img.preserveAspect = oranKoru;
        Debug.Log("[Mahalle Postası] Görsel takıldı: " + dosya);
    }

    // ---------------- Ek 6: HUD görselleri (ChatGPT) + motor can çubuğu ----------------
    // Para ve saat için küçük panel + ikon, hedef yazısının arkasına şerit, sol altta motor can çubuğu,
    // düğmelere (geliştirme kartları, yeni gün, Muhtar Bey kartı) kırmızı/yeşil buton görseli.
    // Görseller Assets/Art/UI/Hud/ altında; yoksa paneller görünmez bekler, can çubuğu düz renk çalışır.
    const string HudYolu = "Assets/Art/UI/Hud/";

    static void EkHudGorselleri(GameObject arac, TMP_FontAsset font)
    {
        var canvas = HudCanvas();
        var gorunmez = new Color(1f, 1f, 1f, 0f);

        var paraP = UiKutu(canvas, "Para Paneli", new Vector2(1f, 1f), new Vector2(-20f, -14f), new Vector2(330f, 80f), gorunmez);
        ArkayaAl(paraP, canvas.Find("Para Text"));
        var paraIkon = UiKutu(paraP, "Para Ikon", new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(62f, 62f), gorunmez);

        var saatP = UiKutu(canvas, "Saat Paneli", new Vector2(1f, 1f), new Vector2(-20f, -98f), new Vector2(380f, 62f), gorunmez);
        ArkayaAl(saatP, canvas.Find("Saat Text"));
        var saatIkon = UiKutu(saatP, "Saat Ikon", new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(48f, 48f), gorunmez);

        var serit = UiKutu(canvas, "Hedef Seridi", new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(1150f, 78f), gorunmez);
        ArkayaAl(serit, canvas.Find("Hedef Text"));

        foreach (var t in new Transform[] { paraP, paraIkon, saatP, saatIkon, serit })
            t.GetComponent<Image>().raycastTarget = false;

        // Motor can çubuğu: kap (görselsiz) -> çerçeve, üstünde dolgu (çerçevenin koyu kanalının içine oturur).
        // Ölçüler ChatGPT çerçevesine göre (1499x294 görsel; kanal x 298-1470, y 99-190).
        var cubuk = canvas.Find("Motor Cubugu");
        if (cubuk == null)
        {
            var go = new GameObject("Motor Cubugu", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go, "Motor Cubugu");
            go.transform.SetParent(canvas, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            rt.anchoredPosition = new Vector2(25f, 20f);
            rt.sizeDelta = new Vector2(580f, 113f);   // çerçeve görseliyle aynı oran (1499x294)

            UiTamEkran(go.transform, "Cerceve", gorunmez).GetComponent<Image>().raycastTarget = false;
            var dolgu = UiTamEkran(go.transform, "Can Dolgu", new Color(0.45f, 0.8f, 0.4f));
            dolgu.offsetMin = new Vector2(115f, 40f);   // dolgu tam kanalın ölçüsünde (ChatGPT dolgusu 12.8:1)
            dolgu.offsetMax = new Vector2(-11f, -38f);  // elle ayarlayabilirsin
            var img = dolgu.GetComponent<Image>();
            img.sprite = BeyazSprite();
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
            img.raycastTarget = false;
            cubuk = go.transform;
        }
        else
        {
            // Ek 6'nın ilk sürümüyle kurulduysa (çerçeve görseli gelmeden): ölçüleri çerçeveye göre düzelt, elle değiştirdiysen dokunma.
            var crt = (RectTransform)cubuk;
            if (crt.sizeDelta == new Vector2(520f, 96f)) { Undo.RecordObject(crt, "Motor Cubugu"); crt.sizeDelta = new Vector2(490f, 96f); }
            var drt = cubuk.Find("Can Dolgu") as RectTransform;
            if (drt != null && drt.offsetMin == new Vector2(105f, 30f) && drt.offsetMax == new Vector2(-22f, -30f))
            {
                Undo.RecordObject(drt, "Can Dolgu");
                drt.offsetMin = new Vector2(100f, 36f);
                drt.offsetMax = new Vector2(-12f, -35f);
            }
            // Ek 6b: çubuk biraz büyüdü (490x96 -> 580x113).
            if (crt.sizeDelta == new Vector2(490f, 96f)) { Undo.RecordObject(crt, "Motor Cubugu"); crt.sizeDelta = new Vector2(580f, 113f); }
            if (drt != null && drt.offsetMin == new Vector2(100f, 36f) && drt.offsetMax == new Vector2(-12f, -35f))
            {
                Undo.RecordObject(drt, "Can Dolgu");
                drt.offsetMin = new Vector2(118f, 43f);
                drt.offsetMax = new Vector2(-14f, -41f);
            }
            if (drt != null && drt.offsetMin == new Vector2(118f, 43f) && drt.offsetMax == new Vector2(-14f, -41f))
            {
                Undo.RecordObject(drt, "Can Dolgu");   // Ek 6c: ChatGPT dolgusu kanalı tam doldursun
                drt.offsetMin = new Vector2(115f, 40f);
                drt.offsetMax = new Vector2(-11f, -38f);
            }
            if (drt != null) drt.SetAsLastSibling();   // dolgu çerçevenin üstünde
        }

        // Ek 6b: dolguya düz beyaz yerine kırık yüzeyli dolgu görseli (renk koddan gelir: yeşil -> sarı -> kırmızı).
        var dolguImg = Bul<Image>(cubuk, "Can Dolgu");
        var dolguSp = AssetDatabase.LoadAssetAtPath<Sprite>(HudYolu + "can_dolgu.png");
        if (dolguSp == null)
        {
            var dimp = AssetImporter.GetAtPath(HudYolu + "can_dolgu.png") as TextureImporter;
            if (dimp != null) { dimp.textureType = TextureImporterType.Sprite; dimp.spriteImportMode = SpriteImportMode.Single; dimp.SaveAndReimport(); dolguSp = AssetDatabase.LoadAssetAtPath<Sprite>(HudYolu + "can_dolgu.png"); }
        }
        if (dolguImg != null && dolguSp != null && (dolguImg.sprite == null || dolguImg.sprite == BeyazSprite()))
        {
            Undo.RecordObject(dolguImg, "Can Dolgu");
            dolguImg.sprite = dolguSp;
        }
        Bagla(arac.GetComponent<MotorHasari>(), "canDolgu", Bul<Image>(cubuk, "Can Dolgu"));

        // "Motor: ..." yazısı can çubuğunun üstüne (araç koyduğu yerde duruyorsa).
        var mt = canvas.Find("Motor Text") as RectTransform;
        if (mt != null && mt.anchoredPosition == new Vector2(40f, 30f) && mt.sizeDelta == new Vector2(700f, 60f))
        {
            Undo.RecordObject(mt, "Motor Text");
            mt.anchoredPosition = new Vector2(40f, 140f);
            var yazi = mt.GetComponent<TMP_Text>();
            Undo.RecordObject(yazi, "Motor Text");
            yazi.fontSize = 30f;
        }

        // Ek 6c: ChatGPT'nin yeşil/sarı/kırmızı dolguları (varsa) MotorHasari'ya bağlanır; kod hasara göre değiştirir.
        var mh = arac.GetComponent<MotorHasari>();
        foreach (var (alan, dosya) in new[] { ("dolguYesil", "can_dolgu_yesil.png"), ("dolguSari", "can_dolgu_sari.png"), ("dolguKirmizi", "can_dolgu_kirmizi.png") })
        {
            var yol = HudYolu + dosya;
            var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (imp == null) continue;
            if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
            Bagla(mh, alan, AssetDatabase.LoadAssetAtPath<Sprite>(yol));
        }

        if (mt != null && mt.anchoredPosition == new Vector2(40f, 122f))   // Ek 6b: büyüyen çubuğun üstüne
        {
            Undo.RecordObject(mt, "Motor Text");
            mt.anchoredPosition = new Vector2(40f, 140f);
        }

        // Görseller (yuva boşsa ve dosya varsa).
        Yuva(paraP, HudYolu + "panel_kucuk.png", false, true, 0.45f, 0.45f);
        Yuva(paraIkon, HudYolu + "ikon_para.png", true);
        Yuva(saatP, HudYolu + "panel_kucuk.png", false, true, 0.45f, 0.45f);
        Yuva(saatIkon, HudYolu + "ikon_saat.png", true);
        Yuva(serit, HudYolu + "serit.png", false, true, 1.05f, 0.45f);   // kurdele uçları + süs esnemesin
        Yuva(cubuk.Find("Cerceve"), HudYolu + "can_cubugu.png", false);

        // Ek 6b: yazılar panellerden taşıyordu -> her yazı kendi panelinin çocuğu olur, içinde ortalanır,
        // sığmazsa otomatik küçülür (Auto Size). Sadece bir kez taşınır; sonra panelin içinde elle ayarlayabilirsin.
        var kahve = new Color(0.30f, 0.17f, 0.10f);
        YaziyiPaneleKoy(canvas, "Para Text", paraP, new Vector4(86f, 6f, 24f, 6f), TextAlignmentOptions.Right, 46f, null);
        YaziyiPaneleKoy(canvas, "Saat Text", saatP, new Vector4(70f, 5f, 22f, 5f), TextAlignmentOptions.Right, 34f, null);
        YaziyiPaneleKoy(canvas, "Hedef Text", serit, new Vector4(120f, 8f, 120f, 8f), TextAlignmentOptions.Center, 36f, kahve);
        var sureRt = canvas.Find("Sure Text") as RectTransform;
        if (sureRt != null && sureRt.anchoredPosition == new Vector2(0f, -85f))
        {
            Undo.RecordObject(sureRt, "Sure Text");
            sureRt.anchoredPosition = new Vector2(0f, -100f);   // şeridin altına
        }

        var ekran = canvas.Find("Gun Sonu Ekrani");
        if (ekran != null)
        {
            for (int i = 1; i <= 4; i++) Yuva(ekran.Find("Kart " + i + "/Al Buton"), HudYolu + "buton_kirmizi.png", false, true, 0.45f, 0.45f);
            Yuva(ekran.Find("Yeni Gun Buton"), HudYolu + "buton_yesil.png", false, true, 0.45f, 0.45f);
        }
        var kart = canvas.Find("Muhtar Kartlari/Kart Paneli/Kart");
        if (kart != null)
        {
            Yuva(kart.Find("Sol Kutu"), HudYolu + "buton_kirmizi.png", false, true, 0.45f, 0.45f);
            Yuva(kart.Find("Sag Kutu"), HudYolu + "buton_yesil.png", false, true, 0.45f, 0.45f);
        }
    }

    // ---------------- Ek 6d ----------------
    // Mesaj (+71 TL ...) lacivert panelin içinde, panel yazı kadar genişler (Layout Group + Content Size Fitter).
    // Muhtar Bey kartına ChatGPT zemini (varsa). "Motor: ..." yazısı gizlenir (can çubuğu yetiyor).
    static void EkMesajVeKart(GameObject arac)
    {
        var canvas = HudCanvas();
        var mp = canvas.Find("Mesaj Paneli");
        if (mp == null)
        {
            var rt = UiKutu(canvas, "Mesaj Paneli", new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(600f, 76f), new Color(1f, 1f, 1f, 0f));
            rt.GetComponent<Image>().raycastTarget = false;
            var hl = Undo.AddComponent<HorizontalLayoutGroup>(rt.gameObject);
            hl.padding = new RectOffset(48, 48, 8, 8);
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = true;
            var csf = Undo.AddComponent<ContentSizeFitter>(rt.gameObject);
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;   // panel yazı kadar
            csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            mp = rt;
        }
        var mt = canvas.Find("Mesaj Text");
        if (mt != null)
        {
            Undo.SetTransformParent(mt, mp, "Mesaj Text panele");
            mt.localScale = Vector3.one;
            var tmp = mt.GetComponent<TMP_Text>();
            Undo.RecordObject(tmp, "Mesaj Text");
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 34f;
            mp.gameObject.SetActive(false);   // mesaj yokken gizli (oyunda kod açıp kapatır)
            Debug.Log("[Mahalle Postası] Mesaj Text, Mesaj Paneli'nin içine alındı.");
        }
        Yuva(mp, HudYolu + "panel_kucuk.png", false, true, 0.45f, 0.45f);
        Bagla(arac.GetComponent<TeslimatSayaci>(), "mesajPaneli", mp.gameObject);

        var kart = canvas.Find("Muhtar Kartlari/Kart Paneli/Kart");
        if (kart != null) Yuva(kart, HudYolu + "muhtar_kart_zemin.png", false);

        var motorYazi = canvas.Find("Motor Text");
        if (motorYazi != null && motorYazi.gameObject.activeSelf && ((RectTransform)motorYazi).anchoredPosition == new Vector2(40f, 140f))
        {
            Undo.RecordObject(motorYazi.gameObject, "Motor Text gizle");
            motorYazi.gameObject.SetActive(false);   // geri istersen Hierarchy'de aç ve biraz kaydır
        }
    }

    // Yazıyı panelin içine taşır: panelin tamamını kaplar (pay kadar içeride), dikeyde ortalı, sığmazsa küçülür.
    // pay = sol, alt, sağ, üst. Yazı zaten taşınmışsa (canvas'ın doğrudan çocuğu değilse) dokunmaz.
    static void YaziyiPaneleKoy(Transform canvas, string yaziAdi, Transform panel, Vector4 pay, TextAlignmentOptions hiza, float enBuyuk, Color? renk)
    {
        if (panel == null) return;
        var t = canvas.Find(yaziAdi);
        if (t == null) return;
        Undo.SetTransformParent(t, panel, "HUD yazısı panele");
        var rt = (RectTransform)t;
        Undo.RecordObject(rt, "HUD yazısı");
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(pay.x, pay.y);
        rt.offsetMax = new Vector2(-pay.z, -pay.w);
        rt.localScale = Vector3.one;
        var tmp = t.GetComponent<TMP_Text>();
        if (tmp == null) return;
        Undo.RecordObject(tmp, "HUD yazısı");
        tmp.alignment = hiza;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 16f;
        tmp.fontSizeMax = enBuyuk;
        if (renk.HasValue) tmp.color = renk.Value;
        Debug.Log("[Mahalle Postası] " + yaziAdi + " paneline yerleştirildi.");
    }

    // Panel yazının hemen arkasında dursun (aynı ebeveynde, yazıdan önce çizilsin).
    static void ArkayaAl(Transform panel, Transform yazi)
    {
        if (panel == null || yazi == null || panel.parent != yazi.parent) return;
        if (panel.GetSiblingIndex() > yazi.GetSiblingIndex()) panel.SetSiblingIndex(yazi.GetSiblingIndex());
    }

    static Sprite BeyazSprite()
    {
        const string yol = "Assets/Art/UI/beyaz.png";
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp != null && (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single))
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    // Genel görsel yuvası. dilimli = 9-slice: kenarlar bozulmadan genişler (düğme, panel, şerit).
    // yatay/dikey = kenar payı, görselin yüksekliğine oranla. Yuva doluysa (elle koyduysan) dokunmaz.
    static void Yuva(Transform t, string yol, bool oranKoru, bool dilimli = false, float yatay = 0.45f, float dikey = 0.45f)
    {
        if (t == null) return;
        var img = t.GetComponent<Image>();
        if (img == null || img.sprite != null) return;
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return;   // görsel henüz yok
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        var kenar = dilimli ? new Vector4(h * yatay, h * dikey, h * yatay, h * dikey) : Vector4.zero;   // sol, alt, sağ, üst
        if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single || imp.spriteBorder != kenar)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.spriteBorder = kenar;
            imp.SaveAndReimport();
        }
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (sp == null) return;
        Undo.RecordObject(img, "Görsel");
        img.sprite = sp;
        img.color = Color.white;
        img.preserveAspect = oranKoru;
        if (dilimli)
        {
            img.type = Image.Type.Sliced;
            float rh = ((RectTransform)t).rect.height;
            if (rh > 1f) img.pixelsPerUnitMultiplier = sp.rect.height / rh;   // görselin tam yüksekliği kutuya otursun
        }
        Debug.Log("[Mahalle Postası] Görsel takıldı: " + yol);
    }

    // ---------------- Ek 6e: kopya yazı temizliği + mahalle fontu + kart düzeni ----------------
    // Hata: yazılar panellere taşınınca araç onları bulamayıp yenilerini yaratıyordu (09:00 + 09:30 = "09:80").
    // Artık HudYazi bütün alt objelerde arar; burada da eskiden kalan kopyalar silinir (scriptin bağlı olduğu kalır).
    static void KopyaYazilariTemizle(GameObject arac)
    {
        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;
        var sayaci = arac.GetComponent<TeslimatSayaci>();
        var gun = arac.GetComponent<GunDongusu>();
        var hasar = arac.GetComponent<MotorHasari>();
        Temizle(canvasGo.transform, "Para Text", Alan(sayaci, "paraText"));
        Temizle(canvasGo.transform, "Hedef Text", Alan(sayaci, "hedefText"));
        Temizle(canvasGo.transform, "Sure Text", Alan(sayaci, "sureText"));
        Temizle(canvasGo.transform, "Mesaj Text", Alan(sayaci, "mesajText"));
        Temizle(canvasGo.transform, "Saat Text", Alan(gun, "saatText"));
        Temizle(canvasGo.transform, "Motor Text", Alan(hasar, "motorText"));
    }

    static Object Alan(Object sahip, string alan)
    {
        if (sahip == null) return null;
        var p = new SerializedObject(sahip).FindProperty(alan);
        return p != null ? p.objectReferenceValue : null;
    }

    static void Temizle(Transform kok, string ad, Object tutulacak)
    {
        var hepsi = new System.Collections.Generic.List<Transform>();
        foreach (var t in kok.GetComponentsInChildren<Transform>(true)) if (t.name == ad) hepsi.Add(t);
        if (hepsi.Count < 2) return;
        Transform kalan = null;
        foreach (var t in hepsi) if (tutulacak != null && t.GetComponent<TMP_Text>() == tutulacak) kalan = t;
        if (kalan == null) kalan = hepsi[0];
        foreach (var t in hepsi)
            if (t != kalan) Undo.DestroyObjectImmediate(t.gameObject);
        Debug.Log("[Mahalle Postası] " + ad + ": " + (hepsi.Count - 1) + " kopya silindi.");
    }

    static Transform Torun(Transform kok, string ad)
    {
        foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            if (t != kok && t.name == ad) return t;
        return null;
    }

    // Mahalle fontu: Baloo 2 Bold (SIL OFL, Türkçe harflerin hepsi var). Assets/Fonts/Baloo2-Bold.ttf'den
    // dinamik TMP font asset'i yapılır; Canvas'taki LiberationSans yazılar buna geçer (elle başka font verdiysen dokunmaz).
    const string FontTtf = "Assets/Fonts/Baloo2-Bold.ttf";
    const string FontAsset = "Assets/Fonts/Baloo2-Bold SDF.asset";

    static TMP_FontAsset MahalleFontu()
    {
        var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAsset);
        if (fa != null) return fa;
        var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontTtf);
        if (ttf == null) return null;
        fa = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                                           AtlasPopulationMode.Dynamic, true);
        if (fa == null) return null;
        fa.name = "Baloo2-Bold SDF";
        AssetDatabase.CreateAsset(fa, FontAsset);
        if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0] != null)
        {
            fa.atlasTextures[0].name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        }
        if (fa.material != null)
        {
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        var yedek = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (yedek != null) fa.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { yedek };   // ₺ gibi eksikler için
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        Debug.Log("[Mahalle Postası] Mahalle fontu oluşturuldu: " + FontAsset);
        return fa;
    }

    static void FontuUygula(TMP_FontAsset fa)
    {
        var canvasGo = GameObject.Find("Canvas");
        if (fa == null || canvasGo == null) return;
        int n = 0;
        foreach (var t in canvasGo.GetComponentsInChildren<TMP_Text>(true))
        {
            if (t.font != null && !t.font.name.StartsWith("LiberationSans")) continue;   // elle verdiğin fonta dokunma
            Undo.RecordObject(t, "Mahalle fontu");
            t.font = fa;
            n++;
        }
        if (n > 0) Debug.Log("[Mahalle Postası] " + n + " yazı mahalle fontuna geçti.");
    }

    // Muhtar Bey kartı: ChatGPT zemini 1.75:1 ve üstte başlık bandı var. Kart 1050x600 olur, içerik bandın altına iner.
    // Sadece aracın koyduğu varsayılan yerlerdeyse taşır.
    static void MuhtarKartDuzeni()
    {
        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;
        var kart = canvasGo.transform.Find("Muhtar Kartlari/Kart Paneli/Kart") as RectTransform;
        if (kart == null) return;
        if (kart.sizeDelta == new Vector2(1000f, 600f)) { Undo.RecordObject(kart, "Kart"); kart.sizeDelta = new Vector2(1050f, 600f); }
        Tasi(kart, "Ust Yazi", new Vector2(0f, -22f), new Vector2(0f, -82f), null);
        Tasi(kart, "Portre", new Vector2(40f, -80f), new Vector2(48f, -140f), null);
        Tasi(kart, "Isim Text", new Vector2(270f, -80f), new Vector2(280f, -140f), null);
        Tasi(kart, "Metin Text", new Vector2(270f, -150f), new Vector2(280f, -200f), new Vector2(700f, 150f));
        Tasi(kart, "Sonuc Text", new Vector2(0f, 150f), new Vector2(0f, 145f), new Vector2(940f, 95f));
        Tasi(kart, "Sol Kutu", new Vector2(40f, 40f), new Vector2(52f, 48f), null);
        Tasi(kart, "Sag Kutu", new Vector2(-40f, 40f), new Vector2(-52f, 48f), null);
    }

    static void Tasi(Transform ebeveyn, string ad, Vector2 eski, Vector2 yeni, Vector2? boyut)
    {
        var rt = ebeveyn.Find(ad) as RectTransform;
        if (rt == null || rt.anchoredPosition != eski) return;
        Undo.RecordObject(rt, ad);
        rt.anchoredPosition = yeni;
        if (boyut.HasValue) rt.sizeDelta = boyut.Value;
    }

    // ---------------- Ek 7: Sesler ----------------
    // "Ses" objesi + SesYoneticisi; Assets/Audio'daki klipler sırayla bağlanır. Müzik sıkıştırılır, efektler hafızada açık.
    static readonly string[] SesDosyalari = { "paket", "teslim", "carpma", "cay", "hasar", "kart", "tik", "buton", "gun_bitti", "satin", "yanlis", "uyari" };

    static void EkSesler(GameObject arac)
    {
        var go = GameObject.Find("Ses");
        if (go == null)
        {
            go = new GameObject("Ses");
            Undo.RegisterCreatedObjectUndo(go, "Ses");
        }
        var sy = BilesenEkle<SesYoneticisi>(go);

        AudioClip Klip(string ad, bool muzikMi)
        {
            string yol = "Assets/Audio/" + ad + ".wav";
            var imp = AssetImporter.GetAtPath(yol) as AudioImporter;
            if (imp == null) return null;
            var ayar = imp.defaultSampleSettings;
            var istenen = muzikMi ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            if (ayar.loadType != istenen || imp.forceToMono != true)
            {
                ayar.loadType = istenen;
                ayar.compressionFormat = muzikMi ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
                ayar.quality = 0.6f;
                imp.defaultSampleSettings = ayar;
                imp.forceToMono = true;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
        }

        var so = new SerializedObject(sy);
        var dizi = so.FindProperty("klipler");
        if (dizi != null)
        {
            if (dizi.arraySize < SesDosyalari.Length) dizi.arraySize = SesDosyalari.Length;
            for (int i = 0; i < SesDosyalari.Length; i++)
            {
                var e = dizi.GetArrayElementAtIndex(i);
                if (e.objectReferenceValue == null) e.objectReferenceValue = Klip(SesDosyalari[i], false);
            }
            so.ApplyModifiedProperties();
        }
        Bagla(sy, "muzik", Klip("muzik", true));
        Bagla(sy, "motorSesi", Klip("motor_dongu", false));
        Bagla(sy, "motor", arac.transform);
    }

    // ======================= Ek 8: ANA MENÜ + DURAKLATMA =======================
    // Menü: Mahalle Postası > Menüyü Kur  -> Assets/Scenes/AnaMenu.unity (Build'de ilk sahne).
    // Arka plan katmanları Assets/Art/Menu'de (şimdilik bizim çizdiklerimiz; ChatGPT'den gelince aynı adla değişir).
    const string MenuSahneYolu = "Assets/Scenes/AnaMenu.unity";
    const string MenuGorselYolu = "Assets/Art/Menu/";

    [MenuItem("Mahalle Postası/Menüyü Kur")]
    public static void MenuyuKur()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        UnityEngine.SceneManagement.Scene sahne;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuSahneYolu) != null)
            sahne = EditorSceneManager.OpenScene(MenuSahneYolu, OpenSceneMode.Single);
        else
        {
            sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(sahne, MenuSahneYolu);
        }

        var font = MahalleFontu();
        if (font == null) font = FontBul();
        if (font == null) return;

        if (Object.FindFirstObjectByType<Camera>() == null)
        {
            var k = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            Undo.RegisterCreatedObjectUndo(k, "Kamera");
            k.tag = "MainCamera";
            var cam = k.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.15f, 0.13f, 0.2f);
            k.transform.position = new Vector3(0f, 0f, -10f);
        }
        EventSystemVarMi();

        var canvasGo = GameObject.Find("Menu Canvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("Menu Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Menu Canvas");
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = canvasGo.GetComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920f, 1080f);
            sc.matchWidthOrHeight = 0.5f;
        }
        var cv = canvasGo.transform;
        var bos = new Color(1f, 1f, 1f, 0f);
        var krem = new Color(1f, 0.95f, 0.85f);
        var sari = new Color(1f, 0.82f, 0.25f);
        var kahve = new Color(0.30f, 0.17f, 0.10f);
        var kirmizi = new Color(0.70f, 0.15f, 0.12f);

        // --- Arka plan (parallax) ---
        var arka = UiTamEkran(cv, "Arka Plan", bos);
        arka.SetAsFirstSibling();
        arka.GetComponent<Image>().raycastTarget = false;
        var gok = UiTamEkran(arka, "Gokyuzu", Color.white);
        var gunes = UiKutu(arka, "Gunes", new Vector2(0.5f, 0.5f), new Vector2(420f, 40f), new Vector2(320f, 320f), Color.white);
        var b1 = UiKutu(arka, "Bulut 1", new Vector2(0.5f, 0.5f), new Vector2(-600f, 330f), new Vector2(420f, 150f), Color.white);
        var b2 = UiKutu(arka, "Bulut 2", new Vector2(0.5f, 0.5f), new Vector2(150f, 260f), new Vector2(320f, 120f), Color.white);
        var b3 = UiKutu(arka, "Bulut 3", new Vector2(0.5f, 0.5f), new Vector2(700f, 380f), new Vector2(520f, 170f), Color.white);
        var kus = UiKutu(arka, "Kus", new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(120f, 90f), bos);
        var uzak = UiSerit(arka, "Uzak Sira", 200f, 420f, 1920f / 2048f);
        var yakin = UiSerit(arka, "Yakin Sira", 150f, 560f, 1920f / 2048f);
        var yol = UiSerit(arka, "Yol", 0f, 200f, 1920f / 1024f);
        var motor = UiKutu(arka, "Motor", new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(300f, 230f), bos);
        motor.SetAsLastSibling();
        if (motor.sizeDelta == new Vector2(300f, 230f)) { Undo.RecordObject(motor, "Motor"); motor.sizeDelta = new Vector2(300f, 298f); }   // ChatGPT motoru ~kare
        foreach (var t in arka.GetComponentsInChildren<Image>(true)) t.raycastTarget = false;
        MenuGorseli(gok, "gokyuzu.png", false);
        MenuGorseli(gunes, "gunes.png", true);
        MenuGorseli(b1, "bulut_1.png", true); MenuGorseli(b2, "bulut_2.png", true); MenuGorseli(b3, "bulut_3.png", true);
        MenuGorseli(motor, "motor_yan.png", true);
        MenuGorseli(kus, "kus_1.png", true);
        MenuSerit(uzak, "uzak_sira.png"); MenuSerit(yakin, "yakin_sira.png"); MenuSerit(yol, "yol_seridi.png");

        // --- Başlık ---
        var baslik = UiKutu(cv, "Baslik", new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(1100f, 320f), bos);
        baslik.GetComponent<Image>().raycastTarget = false;
        if (baslik.sizeDelta == new Vector2(1100f, 320f)) { Undo.RecordObject(baslik, "Baslik"); baslik.sizeDelta = new Vector2(1300f, 330f); }   // amblem 5:1, yazı lacivert alana sığsın
        var logo = UiTamEkran(baslik, "Logo", bos);
        logo.GetComponent<Image>().raycastTarget = false;
        MenuGorseli(logo, "logo_amblem.png", true);
        HudYazi(baslik, "Baslik Golge", new Vector2(0.5f, 0.5f), new Vector2(6f, 22f), new Vector2(1000f, 150f), 120f, new Color(0.18f, 0.08f, 0.06f, 0.85f), TextAlignmentOptions.Center, font, "MUHTAR BEY", true);
        HudYazi(baslik, "Baslik Text", new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(1000f, 150f), 120f, krem, TextAlignmentOptions.Center, font, "MUHTAR BEY", true);
        HudYazi(baslik, "Alt Baslik", new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(900f, 90f), 64f, sari, TextAlignmentOptions.Center, font, "Mahalle Postası", true);
        var bilgi = HudYazi(cv, "Bilgi Text", new Vector2(0.5f, 1f), new Vector2(0f, -380f), new Vector2(900f, 50f), 32f, Color.white, TextAlignmentOptions.Center, font, "Mahalle seni bekliyor!");

        // --- Düğmeler ---
        var dug = UiKutu(cv, "Dugmeler", new Vector2(0.5f, 0.5f), new Vector2(0f, -140f), new Vector2(480f, 560f), bos);
        dug.GetComponent<Image>().raycastTarget = false;
        var oyna = MenuDugme(dug, "Oyna Buton", 200f, "OYNA", "buton_yesil.png", font);
        var yeni = MenuDugme(dug, "Yeni Oyun Buton", 95f, "YENİ OYUN", "buton_kirmizi.png", font);
        var nasil = MenuDugme(dug, "Nasil Buton", -10f, "NASIL OYNANIR", "panel_kucuk.png", font);
        var ayar = MenuDugme(dug, "Ayarlar Buton", -115f, "AYARLAR", "panel_kucuk.png", font);
        var cikis = MenuDugme(dug, "Cikis Buton", -220f, "ÇIKIŞ", "buton_kirmizi.png", font);

        // --- Paneller ---
        var nasilP = MenuPaneli(cv, "Nasil Paneli", "NASIL OYNANIR", font, kirmizi);
        HudYazi(nasilP.Find("Kart"), "Metin", new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(900f, 330f), 27f, kahve, TextAlignmentOptions.TopLeft, font,
            "• <b>W / S</b> ileri-geri, <b>A / D</b> dön.\n" +
            "• <color=#2F7FBF>Mavi ok</color> en yakın koliyi, <color=#C98A10>sarı ok</color> müşteriyi gösterir.\n" +
            "• Erken teslim = dolgun bahşiş. Süre biterse müşteri küser.\n" +
            "• Çay hız verir ama çarparsan motor hasar alır.\n" +
            "• Teslimattan sonra mahalleli bir şey ister: <b>A</b> hayır, <b>D</b> evet.\n" +
            "• Gün 18:00'de biter; kazancınla motorunu geliştir.\n" +
            "• <b>ESC</b> duraklat, <b>M</b> ses.");
        var nasilKapat = MenuPanelDugme(nasilP.Find("Kart"), "Kapat Buton", new Vector2(0f, 45f), "TAMAM", "buton_yesil.png", font);

        var ayarP = MenuPaneli(cv, "Ayarlar Paneli", "AYARLAR", font, kirmizi);
        var ak = ayarP.Find("Kart");
        var muzikY = HudYazi(ak, "Muzik Yazi", new Vector2(0.5f, 1f), new Vector2(-250f, -170f), new Vector2(220f, 50f), 32f, kahve, TextAlignmentOptions.Left, font, "Müzik", true);
        var muzikS = UiSlider(ak, "Muzik Slider", new Vector2(130f, -175f), new Vector2(520f, 40f));
        var efektY = HudYazi(ak, "Efekt Yazi", new Vector2(0.5f, 1f), new Vector2(-250f, -250f), new Vector2(220f, 50f), 32f, kahve, TextAlignmentOptions.Left, font, "Efektler", true);
        var efektS = UiSlider(ak, "Efekt Slider", new Vector2(130f, -255f), new Vector2(520f, 40f));
        // Ek 14: ses kaydırıcılarına ChatGPT görselleri + yazıların soluna ikon (yazılar ikon için biraz sağa kaydı).
        YerDegistir(muzikY != null ? muzikY.transform : null, new Vector2(-300f, -170f), new Vector2(260f, 50f), new Vector2(-250f, -170f), new Vector2(220f, 50f));
        YerDegistir(efektY != null ? efektY.transform : null, new Vector2(-300f, -250f), new Vector2(260f, 50f), new Vector2(-250f, -250f), new Vector2(220f, 50f));
        SesIkonu(ak, "Muzik Ikon", new Vector2(-405f, -163f), 64f, "ikon_muzik.png");
        SesIkonu(ak, "Efekt Ikon", new Vector2(-405f, -243f), 64f, "ikon_efekt.png");
        KaydiriciGorsel(muzikS);
        KaydiriciGorsel(efektS);
        var tamEkran = MenuPanelDugme(ak, "Tam Ekran Buton", new Vector2(0f, 165f), "TAM EKRAN", "panel_kucuk.png", font);
        var teRt = (RectTransform)tamEkran.transform;
        if (teRt.sizeDelta == new Vector2(320f, 80f)) { Undo.RecordObject(teRt, "Tam Ekran"); teRt.sizeDelta = new Vector2(460f, 80f); }
        // Ek 15: Tam Ekran sola, yanına dil düğmesi.
        YerDegistir(teRt, new Vector2(0f, 165f), new Vector2(460f, 80f), new Vector2(-240f, 165f), new Vector2(440f, 80f));
        var dilB = MenuPanelDugme(ak, "Dil Buton", new Vector2(240f, 165f), "DİL", "panel_kucuk.png", font);
        var dilRt = (RectTransform)dilB.transform;
        if (dilRt.sizeDelta == new Vector2(320f, 80f)) { Undo.RecordObject(dilRt, "Dil"); dilRt.sizeDelta = new Vector2(440f, 80f); }
        DilDugmesiBagla(dilB, AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/buton.wav"));
        var ayarKapat = MenuPanelDugme(ak, "Kapat Buton", new Vector2(0f, 45f), "TAMAM", "buton_yesil.png", font);

        var onayP = MenuPaneli(cv, "Onay Paneli", "YENİ OYUN", font, kirmizi);
        HudYazi(onayP.Find("Kart"), "Metin", new Vector2(0.5f, 1f), new Vector2(0f, -190f), new Vector2(880f, 160f), 34f, kahve, TextAlignmentOptions.Center, font,
            "Gün, cüzdan ve bütün geliştirmeler sıfırlanacak.\nEmin misin?");
        var evet = MenuPanelDugme(onayP.Find("Kart"), "Evet Buton", new Vector2(-190f, 45f), "SIFIRLA", "buton_kirmizi.png", font);
        var vazgec = MenuPanelDugme(onayP.Find("Kart"), "Vazgec Buton", new Vector2(190f, 45f), "VAZGEÇ", "buton_yesil.png", font);

        // --- Yönetici, ses, animasyon ---
        var yon = cv.Find("Menu Yonetici");
        if (yon == null)
        {
            var g = new GameObject("Menu Yonetici", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(g, "Menu Yonetici");
            g.transform.SetParent(cv, false);
            yon = g.transform;
        }
        var ana = BilesenEkle<AnaMenu>(yon.gameObject);
        var anim = BilesenEkle<MenuAnimasyon>(yon.gameObject);
        var kaynak = yon.GetComponent<AudioSource>();
        if (kaynak == null)
        {
            kaynak = Undo.AddComponent<AudioSource>(yon.gameObject);
            kaynak.loop = true;
            kaynak.playOnAwake = false;
            kaynak.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/muzik.wav");
        }

        Bagla(ana, "oynaText", oyna.GetComponentInChildren<TMP_Text>(true));
        Bagla(ana, "bilgiText", bilgi);
        Bagla(ana, "nasilPaneli", nasilP.gameObject);
        Bagla(ana, "ayarlarPaneli", ayarP.gameObject);
        Bagla(ana, "onayPaneli", onayP.gameObject);
        Bagla(ana, "muzikSlider", muzikS);
        Bagla(ana, "efektSlider", efektS);
        Bagla(ana, "tamEkranText", tamEkran.GetComponentInChildren<TMP_Text>(true));
        Bagla(ana, "muzikKaynak", kaynak);
        Bagla(ana, "tikSesi", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/buton.wav"));
        Bagla(ana, "cikisDugmesi", cikis.gameObject);   // Ek 16: WebGL'de gizlenir

        Dinleyici(oyna, ana.Oyna); Dinleyici(yeni, ana.YeniOyun); Dinleyici(nasil, ana.Nasil);
        Dinleyici(ayar, ana.Ayarlar); Dinleyici(cikis, ana.Cikis);
        Dinleyici(nasilKapat, ana.KapatSesli); Dinleyici(ayarKapat, ana.KapatSesli); Dinleyici(tamEkran, ana.TamEkran);
        Dinleyici(evet, ana.YeniOyunOnay); Dinleyici(vazgec, ana.KapatSesli);

        var so = new SerializedObject(anim);
        var kat = so.FindProperty("katmanlar");
        if (kat != null && kat.arraySize == 0)
        {
            var liste = new (RectTransform r, float h)[] { (uzak, 0.006f), (yakin, 0.02f), (yol, 0.09f) };
            kat.arraySize = liste.Length;
            for (int i = 0; i < liste.Length; i++)
            {
                kat.GetArrayElementAtIndex(i).FindPropertyRelative("gorsel").objectReferenceValue = liste[i].r.GetComponent<RawImage>();
                kat.GetArrayElementAtIndex(i).FindPropertyRelative("hiz").floatValue = liste[i].h;
            }
        }
        DiziDoldur(so, "bulutlar", new Object[] { b1, b2, b3 });
        DiziDoldur(so, "dugmeler", new Object[] { oyna.transform, yeni.transform, nasil.transform, ayar.transform, cikis.transform });
        var kus1 = AssetDatabase.LoadAssetAtPath<Sprite>(MenuGorselYolu + "kus_1.png");
        var kus2 = AssetDatabase.LoadAssetAtPath<Sprite>(MenuGorselYolu + "kus_2.png");
        if (kus1 != null && kus2 != null) DiziDoldur(so, "kusKareleri", new Object[] { kus1, kus2 });
        so.ApplyModifiedProperties();
        Bagla(anim, "gunes", gunes);
        Bagla(anim, "motor", motor);
        Bagla(anim, "kus", kus.GetComponent<Image>());
        Bagla(anim, "baslik", baslik);

        FontuUygulaKok(canvasGo.transform, font);
        TumDugmeleriSigdir(canvasGo.transform);
        DilFontlari(font);              // Ek 15
        DilYazilariniBagla();
        nasilP.gameObject.SetActive(false); ayarP.gameObject.SetActive(false); onayP.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(sahne);
        EditorSceneManager.SaveScene(sahne);
        MenuBuildAyari();
        Debug.Log("[Mahalle Postası] Ana menü kuruldu: " + MenuSahneYolu + " (Build'de ilk sahne). Play'e bas, dene.");
    }

    static void EventSystemVarMi()
    {
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
        Undo.RegisterCreatedObjectUndo(es, "EventSystem");
        var modul = TipBul("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
        if (modul != null) es.AddComponent(modul); else es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    static RectTransform UiSerit(Transform p, string ad, float y, float yukseklik, float uvGenislik)
    {
        var t = p.Find(ad);
        if (t != null) return (RectTransform)t;
        var go = new GameObject(ad, typeof(RectTransform), typeof(RawImage));
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(p, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0f); rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(0f, yukseklik);
        var ri = go.GetComponent<RawImage>();
        ri.uvRect = new Rect(0f, 0f, uvGenislik, 1f);
        ri.raycastTarget = false;
        return rt;
    }

    static void MenuGorseli(RectTransform t, string dosya, bool oranKoru)
    {
        Yuva(t, MenuGorselYolu + dosya, oranKoru);
    }

    static void MenuSerit(RectTransform t, string dosya)
    {
        var ri = t.GetComponent<RawImage>();
        if (ri == null || ri.texture != null) return;
        string yol = MenuGorselYolu + dosya;
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return;
        if (imp.wrapMode != TextureWrapMode.Repeat || imp.mipmapEnabled)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.wrapMode = TextureWrapMode.Repeat;   // uvRect kaydıkça döşensin
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }
        Undo.RecordObject(ri, "Şerit");
        ri.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
    }

    static Button MenuDugme(Transform p, string ad, float y, string yazi, string gorsel, TMP_FontAsset font)
    {
        var b = UiButon(p, ad, new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(460f, 90f), new Color(0.85f, 0.42f, 0.36f), yazi, font, 40f);
        Yuva(b.transform, HudYolu + gorsel, false, true, 0.45f, 0.45f);
        return b;
    }

    static Button MenuPanelDugme(Transform p, string ad, Vector2 konum, string yazi, string gorsel, TMP_FontAsset font)
    {
        var b = UiButon(p, ad, new Vector2(0.5f, 0f), konum, new Vector2(320f, 80f), new Color(0.85f, 0.42f, 0.36f), yazi, font, 34f);
        Yuva(b.transform, HudYolu + gorsel, false, true, 0.45f, 0.45f);
        return b;
    }

    static RectTransform MenuPaneli(Transform cv, string ad, string baslik, TMP_FontAsset font, Color renk)
    {
        var p = UiTamEkran(cv, ad, new Color(0f, 0f, 0f, 0.6f));
        var kart = UiKutu(p, "Kart", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1050f, 600f), new Color(0.97f, 0.91f, 0.78f));
        Yuva(kart, HudYolu + "muhtar_kart_zemin.png", false);
        HudYazi(kart, "Baslik", new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(800f, 46f), 34f, renk, TextAlignmentOptions.Center, font, baslik, true);
        p.SetAsLastSibling();
        return p;
    }

    static Slider UiSlider(Transform p, string ad, Vector2 konum, Vector2 boyut)
    {
        var t = p.Find(ad);
        if (t != null) return t.GetComponent<Slider>();
        var res = new DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
        };
        var go = DefaultControls.CreateSlider(res);
        go.name = ad;
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(p, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        var s = go.GetComponent<Slider>();
        s.minValue = 0f; s.maxValue = 1f; s.value = 1f;
        var bg = go.transform.Find("Background");
        if (bg != null) bg.GetComponent<Image>().color = new Color(0.10f, 0.17f, 0.27f);
        var fill = go.transform.Find("Fill Area/Fill");
        if (fill != null) fill.GetComponent<Image>().color = new Color(0.42f, 0.75f, 0.29f);
        var h = go.transform.Find("Handle Slide Area/Handle");
        if (h != null) { h.GetComponent<Image>().color = new Color(0.95f, 0.71f, 0.19f); ((RectTransform)h).sizeDelta = new Vector2(44f, 16f); }
        return s;
    }

    // ---------------- Ek 14: ses kaydırıcısı görselleri (ChatGPT) ----------------
    // kaydirici_ray: hardal çerçeve + lacivert kanal (1303x105; kanal sol 24, sağ 25, üst 22, alt 24 px).
    // Dolgu kanalın içine, mühür tutamak kanal boyunca kayar. Sadece Unity'nin hazır gri görselleri duruyorsa değiştirir;
    // elle başka görsel koyduysan dokunmaz.
    static void KaydiriciGorsel(Slider s)
    {
        if (s == null) return;
        var ray = SpriteHazirla(HudYolu + "kaydirici_ray.png", 0.45f, 0.45f);
        var dolgu = SpriteHazirla(HudYolu + "kaydirici_dolgu.png", 0.42f, 0.42f);
        var tut = SpriteHazirla(HudYolu + "kaydirici_tutamak.png", 0f, 0f);
        if (ray == null) return;   // görsel henüz yok
        var rt = (RectTransform)s.transform;
        float H = rt.rect.height > 1f ? rt.rect.height : rt.sizeDelta.y;
        float k = H / ray.rect.height;
        float L = 24f * k, R = 25f * k, T = 22f * k, B = 24f * k;

        var bg = s.transform.Find("Background") as RectTransform;
        var bgImg = bg != null ? bg.GetComponent<Image>() : null;
        if (bgImg != null && HazirGri(bgImg))
        {
            Undo.RecordObject(bg, "Kaydirici"); Undo.RecordObject(bgImg, "Kaydirici");
            bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one; bg.offsetMin = bg.offsetMax = Vector2.zero;
            bgImg.sprite = ray; bgImg.type = Image.Type.Sliced; bgImg.color = Color.white;
            bgImg.pixelsPerUnitMultiplier = ray.rect.height / H;
        }

        var fa = s.transform.Find("Fill Area") as RectTransform;
        var fill = s.fillRect;
        var fillImg = fill != null ? fill.GetComponent<Image>() : null;
        if (fa != null && fillImg != null && dolgu != null && HazirGri(fillImg))
        {
            Undo.RecordObject(fa, "Kaydirici"); Undo.RecordObject(fill, "Kaydirici"); Undo.RecordObject(fillImg, "Kaydirici");
            fa.anchorMin = Vector2.zero; fa.anchorMax = Vector2.one;
            fa.offsetMin = new Vector2(L, B); fa.offsetMax = new Vector2(-R, -T);   // tam lacivert kanal
            fill.sizeDelta = Vector2.zero; fill.anchoredPosition = Vector2.zero;
            fillImg.sprite = dolgu; fillImg.type = Image.Type.Sliced; fillImg.color = Color.white;
            fillImg.pixelsPerUnitMultiplier = dolgu.rect.height / Mathf.Max(H - T - B, 1f);
        }

        var ha = s.transform.Find("Handle Slide Area") as RectTransform;
        var h = s.handleRect;
        var hImg = h != null ? h.GetComponent<Image>() : null;
        if (ha != null && hImg != null && tut != null && HazirGri(hImg))
        {
            Undo.RecordObject(ha, "Kaydirici"); Undo.RecordObject(h, "Kaydirici"); Undo.RecordObject(hImg, "Kaydirici");
            ha.anchorMin = Vector2.zero; ha.anchorMax = Vector2.one;
            ha.offsetMin = new Vector2(L, 0f); ha.offsetMax = new Vector2(-R, 0f);  // mühür kanalın başından sonuna kayar
            h.sizeDelta = new Vector2(H * 1.6f, H * 0.6f);                          // 40 yükseklikte 64x64 mühür
            hImg.sprite = tut; hImg.type = Image.Type.Simple; hImg.preserveAspect = true; hImg.color = Color.white;
        }
        EditorUtility.SetDirty(s);
    }

    // Unity'nin DefaultControls gri görselleri (Background / UISprite / Knob) hâlâ duruyor mu?
    static bool HazirGri(Image i)
    {
        return i.sprite == null || i.sprite.name == "Background" || i.sprite.name == "UISprite" || i.sprite.name == "Knob";
    }

    // PNG'yi sprite olarak içe aktarır (9-slice kenarı görsel yüksekliğine oranla), sprite'ı döndürür. Görsel yoksa null.
    static Sprite SpriteHazirla(string yol, float yatay, float dikey)
    {
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return null;
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        var kenar = new Vector4(h * yatay, h * dikey, h * yatay, h * dikey);
        if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single || imp.spriteBorder != kenar)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.spriteBorder = kenar;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    // Müzik / efekt yazısının solundaki küçük ikon (tıklamayı engellemez).
    static void SesIkonu(Transform kart, string ad, Vector2 konum, float boyut, string dosya)
    {
        var ik = UiKutu(kart, ad, new Vector2(0.5f, 1f), konum, new Vector2(boyut, boyut), new Color(1f, 1f, 1f, 0f));
        ik.GetComponent<Image>().raycastTarget = false;
        Yuva(ik, HudYolu + dosya, true);
    }

    // Obje hâlâ aracın eski koyduğu yerdeyse yenisine taşır; elle oynadıysan dokunmaz.
    static void YerDegistir(Transform t, Vector2 eskiKonum, Vector2 eskiBoyut, Vector2 yeniKonum, Vector2 yeniBoyut)
    {
        var rt = t as RectTransform;
        if (rt == null || rt.anchoredPosition != eskiKonum || rt.sizeDelta != eskiBoyut) return;
        Undo.RecordObject(rt, "Tasi");
        rt.anchoredPosition = yeniKonum;
        rt.sizeDelta = yeniBoyut;
    }

    // ---------------- Ek 15: dil seçeneği (11 dil) ----------------
    // Metinler Assets/Resources/ceviriler.txt'de. Sabit yazılara (düğme, başlık, Nasıl Oynanır...) DilYazisi eklenir:
    // araç yazının Türkçesine bakıp tablodaki anahtarı bulur. Kodun değiştirdiği yazılara (para, saat, kart...) dokunmaz,
    // onları scriptler Dil.Al ile yazıyor. Rusça/Japonca/Çince/Korece harfler için yedek fontlar Baloo 2'ye bağlanır.
    static void EkDilOyun(TMP_FontAsset font)
    {
        DilFontlari(font);
        var kart = HudCanvas().Find("Oyun Menusu/Duraklat Paneli/Kart");
        if (kart != null)
        {
            YerDegistir(kart, Vector2.zero, new Vector2(900f, 560f), Vector2.zero, new Vector2(900f, 620f));   // dil düğmesine yer
            var b = UiButon(kart, "Dil Buton", new Vector2(0.5f, 0f), new Vector2(0f, 145f), new Vector2(400f, 64f),
                            new Color(0.12f, 0.2f, 0.32f), "DİL", font, 28f);
            Yuva(b.transform, HudYolu + "panel_kucuk.png", false, true, 0.45f, 0.45f);
            DilDugmesiBagla(b, null);   // oyunda tık sesini SesYoneticisi çalar
        }
        DilYazilariniBagla();
    }

    static void DilDugmesiBagla(Button b, AudioClip tik)
    {
        if (b == null) return;
        var dd = b.GetComponent<DilDugmesi>();
        if (dd == null) dd = Undo.AddComponent<DilDugmesi>(b.gameObject);
        Bagla(dd, "yazi", b.GetComponentInChildren<TMP_Text>(true));
        if (tik != null) Bagla(dd, "tikSesi", tik);
        Dinleyici(b, dd.Sonraki);
    }

    // Sahnedeki sabit Türkçe yazılara DilYazisi takar. Bir scriptin alanına bağlı yazılar atlanır (onları kod yazıyor).
    static void DilYazilariniBagla()
    {
        var kokler = EditorSceneManager.GetActiveScene().GetRootGameObjects();
        var koddan = new System.Collections.Generic.HashSet<Object>();
        var bizim = typeof(DilYazisi).Assembly;
        foreach (var k in kokler)
            foreach (var mb in k.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || mb is DilYazisi || mb.GetType().Assembly != bizim) continue;
                var it = new SerializedObject(mb).GetIterator();
                while (it.NextVisible(true))
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue is TMP_Text)
                        koddan.Add(it.objectReferenceValue);
            }
        int n = 0;
        foreach (var k in kokler)
            foreach (var t in k.GetComponentsInChildren<TMP_Text>(true))
            {
                if (koddan.Contains(t) || t.GetComponent<DilYazisi>() != null || t.GetComponentInParent<DilDugmesi>(true) != null) continue;
                string anahtar = Dil.TurkceAnahtar(t.text);
                if (anahtar == null) continue;
                var dy = Undo.AddComponent<DilYazisi>(t.gameObject);
                var so = new SerializedObject(dy);
                so.FindProperty("anahtar").stringValue = anahtar;
                so.ApplyModifiedPropertiesWithoutUndo();
                n++;
            }
        if (n > 0) Debug.Log("[Mahalle Postası] " + n + " yazıya dil desteği (DilYazisi) eklendi.");
    }

    // Yedek fontlar (SIL OFL): Kiril + Japonca = M PLUS Rounded 1c, Çince = ZCOOL KuaiLe, Korece = Jua.
    static readonly string[] DilFontAdlari = { "MPLUSRounded1c-Bold-Mahalle", "ZCOOLKuaiLe-Mahalle", "Jua-Mahalle" };

    static void DilFontlari(TMP_FontAsset ana)
    {
        if (ana == null) return;
        var liste = ana.fallbackFontAssetTable ?? new System.Collections.Generic.List<TMP_FontAsset>();
        bool degisti = false;
        int yer = 0;
        foreach (var ad in DilFontAdlari)
        {
            var fa = YedekFontAsset("Assets/Fonts/" + ad + ".ttf", "Assets/Fonts/" + ad + " SDF.asset", ad + " SDF");
            if (fa == null) continue;
            if (!liste.Contains(fa)) { liste.Insert(Mathf.Min(yer, liste.Count), fa); degisti = true; }
            yer++;
        }
        if (!degisti) return;
        ana.fallbackFontAssetTable = liste;
        EditorUtility.SetDirty(ana);
        AssetDatabase.SaveAssets();
        Debug.Log("[Mahalle Postası] Dil fontları Baloo 2'nin yedeğine bağlandı (Rusça, Çince, Japonca, Korece).");
    }

    static TMP_FontAsset YedekFontAsset(string ttfYol, string assetYol, string ad)
    {
        var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetYol);
        if (fa != null) return fa;
        var ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfYol);
        if (ttf == null) return null;
        // 64 px örnekleme: Çince/Japonca harf çok, atlas sayfası az dolsun.
        fa = TMP_FontAsset.CreateFontAsset(ttf, 64, 6, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                                           AtlasPopulationMode.Dynamic, true);
        if (fa == null) return null;
        fa.name = ad;
        AssetDatabase.CreateAsset(fa, assetYol);
        if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0] != null)
        {
            fa.atlasTextures[0].name = ad + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        }
        if (fa.material != null)
        {
            fa.material.name = ad + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    static void Dinleyici(Button b, UnityEngine.Events.UnityAction a)
    {
        if (b == null || b.onClick.GetPersistentEventCount() > 0) return;   // elle bağladıysan dokunma
        UnityEditor.Events.UnityEventTools.AddPersistentListener(b.onClick, a);
        EditorUtility.SetDirty(b);
    }

    static void DiziDoldur(SerializedObject so, string alan, Object[] degerler)
    {
        var p = so.FindProperty(alan);
        if (p == null || p.arraySize > 0) return;
        p.arraySize = degerler.Length;
        for (int i = 0; i < degerler.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = degerler[i];
    }

    static void FontuUygulaKok(Transform kok, TMP_FontAsset fa)
    {
        if (fa == null) return;
        foreach (var t in kok.GetComponentsInChildren<TMP_Text>(true))
        {
            if (t.font != null && t.font != fa && !t.font.name.StartsWith("LiberationSans")) continue;
            if (t.font == fa) continue;
            Undo.RecordObject(t, "Font");
            t.font = fa;
        }
    }

    // Build sırası: AnaMenu ilk, SampleScene ikinci.
    static void MenuBuildAyari()
    {
        var liste = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(s => s.path == MenuSahneYolu);
        liste.Insert(0, new EditorBuildSettingsScene(MenuSahneYolu, true));
        if (!liste.Exists(s => s.path == SahneYolu)) liste.Insert(1, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();
    }

    // Oyun içinde ESC menüsü (Sahneyi Kur ekler).
    static void EkDuraklatMenusu(TMP_FontAsset font)
    {
        var canvas = HudCanvas();
        var kok = canvas.Find("Oyun Menusu");
        if (kok == null)
        {
            var g = new GameObject("Oyun Menusu", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(g, "Oyun Menusu");
            g.transform.SetParent(canvas, false);
            var rt = (RectTransform)g.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
            kok = g.transform;
        }
        kok.SetAsLastSibling();
        var om = BilesenEkle<OyunMenusu>(kok.gameObject);
        var panel = kok.Find("Duraklat Paneli") as RectTransform;
        Button devam = null, menu = null;
        if (panel == null)
        {
            panel = UiTamEkran(kok, "Duraklat Paneli", new Color(0f, 0f, 0f, 0.6f));
            var kart = UiKutu(panel, "Kart", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 620f), new Color(0.97f, 0.91f, 0.78f));
            var kahveRenk = new Color(0.30f, 0.17f, 0.10f);
            HudYazi(kart, "Baslik", new Vector2(0.5f, 1f), new Vector2(0f, -74f), new Vector2(600f, 44f), 34f, new Color(0.70f, 0.15f, 0.12f), TextAlignmentOptions.Center, font, "DURAKLATILDI", true);
            HudYazi(kart, "Muzik Yazi", new Vector2(0.5f, 1f), new Vector2(-205f, -150f), new Vector2(200f, 50f), 30f, kahveRenk, TextAlignmentOptions.Left, font, "Müzik", true);
            UiSlider(kart, "Muzik Slider", new Vector2(135f, -155f), new Vector2(430f, 40f));
            HudYazi(kart, "Efekt Yazi", new Vector2(0.5f, 1f), new Vector2(-205f, -220f), new Vector2(200f, 50f), 30f, kahveRenk, TextAlignmentOptions.Left, font, "Efektler", true);
            UiSlider(kart, "Efekt Slider", new Vector2(135f, -225f), new Vector2(430f, 40f));
            HudYazi(kart, "Ipucu", new Vector2(0.5f, 1f), new Vector2(0f, -295f), new Vector2(760f, 80f), 26f, kahveRenk, TextAlignmentOptions.Center, font,
                "ESC: devam   ·   M: ses aç/kapat\n<size=80%>Ana menüye dönersen bugünün kazancı gider.</size>");
            devam = UiButon(kart, "Devam Buton", new Vector2(0.5f, 0f), new Vector2(-170f, 45f), new Vector2(300f, 80f), new Color(0.38f, 0.66f, 0.40f), "DEVAM", font, 34f);
            menu = UiButon(kart, "Menu Buton", new Vector2(0.5f, 0f), new Vector2(170f, 45f), new Vector2(300f, 80f), new Color(0.85f, 0.42f, 0.36f), "ANA MENÜ", font, 34f);
            panel.gameObject.SetActive(false);
        }
        var k2 = panel.Find("Kart");
        if (k2 != null)
        {
            Yuva(k2, HudYolu + "muhtar_kart_zemin.png", false);
            if (devam == null) devam = Bul<Button>(k2, "Devam Buton");
            if (menu == null) menu = Bul<Button>(k2, "Menu Buton");
            if (devam != null) Yuva(devam.transform, HudYolu + "buton_yesil.png", false, true, 0.45f, 0.45f);
            if (menu != null) Yuva(menu.transform, HudYolu + "buton_kirmizi.png", false, true, 0.45f, 0.45f);
        }
        Bagla(om, "panel", panel.gameObject);
        if (k2 != null)
        {
            Bagla(om, "muzikSlider", Bul<Slider>(k2, "Muzik Slider"));
            Bagla(om, "efektSlider", Bul<Slider>(k2, "Efekt Slider"));
            // Ek 14: kaydırıcı görselleri + ikonlar. İlk sürümle kurulduysa yazı ve kaydırıcıyı ikona yer açacak kadar kaydır.
            YerDegistir(Torun(k2, "Muzik Yazi"), new Vector2(-250f, -150f), new Vector2(240f, 50f), new Vector2(-205f, -150f), new Vector2(200f, 50f));
            YerDegistir(Torun(k2, "Efekt Yazi"), new Vector2(-250f, -220f), new Vector2(240f, 50f), new Vector2(-205f, -220f), new Vector2(200f, 50f));
            YerDegistir(k2.Find("Muzik Slider"), new Vector2(110f, -155f), new Vector2(460f, 40f), new Vector2(135f, -155f), new Vector2(430f, 40f));
            YerDegistir(k2.Find("Efekt Slider"), new Vector2(110f, -225f), new Vector2(460f, 40f), new Vector2(135f, -225f), new Vector2(430f, 40f));
            SesIkonu(k2, "Muzik Ikon", new Vector2(-350f, -145f), 60f, "ikon_muzik.png");
            SesIkonu(k2, "Efekt Ikon", new Vector2(-350f, -215f), 60f, "ikon_efekt.png");
            KaydiriciGorsel(Bul<Slider>(k2, "Muzik Slider"));
            KaydiriciGorsel(Bul<Slider>(k2, "Efekt Slider"));
        }
        Dinleyici(devam, om.Devam);
        Dinleyici(menu, om.AnaMenuyeDon);
    }

    // ---------------- Ek 16: Build (Windows + WebGL) ----------------
    // Çıktılar proje klasöründe Builds/ altına: Builds/Windows (exe) ve Builds/WebGL (index.html, itch.io için).
    // Sahneler: AnaMenu (ilk) + SampleScene. Hedef değişince Unity varlıkları yeniden işler, ilk seferde uzun sürebilir.
    const string BuildKlasoru = "Builds";
    const string ExeAdi = "MuhtarBey_MahallePostasi";

    [MenuItem("Mahalle Postası/Build Al/Windows (PC)", false, 100)]
    static void BuildWindows()
    {
        BuildAl(BuildTarget.StandaloneWindows64, BuildKlasoru + "/Windows/" + ExeAdi + ".exe");
    }

    [MenuItem("Mahalle Postası/Build Al/WebGL (tarayıcı, itch.io)", false, 101)]
    static void BuildWebGL()
    {
        WebGLAyarlari();
        BuildAl(BuildTarget.WebGL, BuildKlasoru + "/WebGL");
    }

    [MenuItem("Mahalle Postası/Build Al/İkisi de (önce Windows, sonra WebGL)", false, 102)]
    static void BuildIkisi()
    {
        if (BuildAl(BuildTarget.StandaloneWindows64, BuildKlasoru + "/Windows/" + ExeAdi + ".exe", false)) BuildWebGL();
    }

    // itch.io dosyaları sıkıştırma başlığıyla sunmuyor; "decompression fallback" açık olmazsa oyun siyah ekranda kalır.
    static void WebGLAyarlari()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.defaultWebScreenWidth = 1280;   // itch.io'da "Viewport dimensions" da 1280 x 720 olsun
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = true;
    }

    static bool BuildAl(BuildTarget hedef, string yol, bool klasoruAc = true)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        var grup = BuildPipeline.GetBuildTargetGroup(hedef);
        if (!BuildPipeline.IsBuildTargetSupported(grup, hedef))
        {
            string modul = hedef == BuildTarget.WebGL ? "Web Build Support" : "Windows Build Support";
            EditorUtility.DisplayDialog("Build", modul + " modülü yüklü değil.\n\nUnity Hub > Installs > Unity 6 sürümünün yanındaki dişli > Add modules > "
                                        + modul + " işaretle, kur, sonra tekrar dene.", "Tamam");
            return false;
        }

        var sahneler = new System.Collections.Generic.List<string>();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuSahneYolu) != null) sahneler.Add(MenuSahneYolu);
        else Debug.LogWarning("[Mahalle Postası] Ana menü sahnesi yok; build menüsüz olacak. Önce Mahalle Postası > Menüyü Kur.");
        sahneler.Add(SahneYolu);

        var secenek = new BuildPlayerOptions
        {
            scenes = sahneler.ToArray(),
            locationPathName = yol,
            target = hedef,
            targetGroup = grup,
            options = BuildOptions.None,
        };
        var ozet = BuildPipeline.BuildPlayer(secenek).summary;
        if (ozet.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("[Mahalle Postası] " + hedef + " build hazır: " + System.IO.Path.GetFullPath(yol)
                      + "  (" + (ozet.totalSize / (1024f * 1024f)).ToString("0.0") + " MB, " + ozet.totalTime.TotalMinutes.ToString("0.0") + " dk)");
            if (klasoruAc) EditorUtility.RevealInFinder(System.IO.Path.GetFullPath(yol));
            return true;
        }
        Debug.LogError("[Mahalle Postası] " + hedef + " build olmadı: " + ozet.result + ", " + ozet.totalErrors + " hata. Console'daki kırmızı satırlara bak.");
        EditorUtility.DisplayDialog("Build", hedef + " build olmadı (" + ozet.totalErrors + " hata). Console'daki hataların ekran görüntüsünü at.", "Tamam");
        return false;
    }

    // Test için: cüzdanı ve bütün geliştirmeleri sıfırlar (PlayerPrefs).
    [MenuItem("Mahalle Postası/Kayıtları Sıfırla (gün + cüzdan + geliştirmeler)")]
    static void KayitlariSifirla()
    {
        if (!EditorUtility.DisplayDialog("Kayıtları sıfırla", "Gün, cüzdan ve bütün geliştirmeler sıfırlansın mı?", "Sıfırla", "Vazgeç")) return;
        PlayerPrefs.DeleteKey("cuzdan");
        PlayerPrefs.DeleteKey("gun");
        foreach (var k in new[] { Kayit.Hiz, Kayit.Kasko, Kayit.Cay, Kayit.Bahsis }) PlayerPrefs.DeleteKey(k);
        PlayerPrefs.Save();
        Debug.Log("[Mahalle Postası] Cüzdan ve geliştirmeler sıfırlandı.");
    }

    // ---------------- Yardımcı ----------------
    // Sprite objesini menü/seçim kullanmadan, doğrudan oluşturur.
    // (Eskiden "2D Object > Sprites" menüsünü çağırıp seçili objeyi alıyorduk; Unity seçimi geç güncellediği için
    //  bazen yanlış objeyi (kamera, ışık) tutuyordu. Ders 18'de bu hata oldu, artık menü kullanılmıyor.)
    static GameObject SpriteOlustur(string menuYolu, string spriteAdi, string objeAdi)
    {
        var go = new GameObject(objeAdi);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = HazirSpriteBul(spriteAdi);
        if (sr.sprite == null)
            Debug.LogWarning("[Mahalle Postası] " + spriteAdi + " sprite bulunamadı; " + objeAdi + "'a sprite'ı elle ata.");
        Undo.RegisterCreatedObjectUndo(go, objeAdi);
        return go;
    }

    // Unity 2D paketinin kendi hazır şekillerini bulur (Capsule, Circle, Square...).
    static Sprite HazirSpriteBul(string ad)
    {
        Sprite yedek = null;
        foreach (var guid in AssetDatabase.FindAssets(ad + " t:Sprite", new[] { "Packages" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            if (sprite == null || sprite.name != ad) continue;
            if (yol.Contains("ObjectMenuCreation")) return sprite;   // menünün kullandığı asıl sprite
            if (yedek == null) yedek = sprite;
        }
        return yedek;
    }

    // Ders 18 hatasının onarımı: yanlışlıkla Circle yapılan kamera ve ışığı eski haline getirir.
    static void HatalariOnar()
    {
        Camera kam = Camera.main;
        if (kam == null) kam = Object.FindFirstObjectByType<Camera>();
        if (kam != null)
        {
            var cc = kam.GetComponent<CircleCollider2D>();
            if (cc != null) { Undo.DestroyObjectImmediate(cc); Debug.Log("[Mahalle Postası] Onarım: Main Camera'daki Circle Collider 2D silindi."); }
            var rb = kam.GetComponent<Rigidbody2D>();
            if (rb != null) { Undo.DestroyObjectImmediate(rb); Debug.Log("[Mahalle Postası] Onarım: Main Camera'daki Rigidbody 2D silindi."); }
        }

        Type isikTipi = TipBul("UnityEngine.Rendering.Universal.Light2D");
        if (isikTipi != null)
        {
            foreach (var o in Object.FindObjectsByType(isikTipi, FindObjectsSortMode.None))
            {
                var isik = (o as Component).gameObject;
                if (!isik.name.StartsWith(TopAdi)) continue;   // sadece yanlışlıkla "Circle..." olanlar
                Undo.RecordObject(isik, "Işık adı");
                isik.name = "Global Light 2D";
                var cc = isik.GetComponent<CircleCollider2D>();
                if (cc != null) Undo.DestroyObjectImmediate(cc);
                var rb = isik.GetComponent<Rigidbody2D>();
                if (rb != null) Undo.DestroyObjectImmediate(rb);
                Debug.Log("[Mahalle Postası] Onarım: ışığın adı 'Global Light 2D' olarak düzeltildi.");
            }
        }
    }
}
