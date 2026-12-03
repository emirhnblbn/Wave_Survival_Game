using System.Collections;
using UnityEngine;

public class DalgaYoneticisi : MonoBehaviour
{
    [Header("Düşmanlar")]
    public GameObject dusmanPrefab;
    public GameObject zirhliDusmanPrefab;

    [Header("Zırhlı Düşman Ayarları")]
    public int zirhliBaslangicDalgasi = 3;         // Kaçıncı dalgadan itibaren çıksın
    [Range(0f, 1f)]
    public float zirhliCikmaIhtimali = 0.25f;      // 0.25 = %25 ihtimalle zırhlı doğar

    [Header("Dalga Ayarları")]
    public float dalgaSuresi = 15f;          // Bir dalganın süresi (saniye)
    public int baslangicDusmanSayisi = 3;    // 1. dalgadaki düşman sayısı
    public int dalgaBasinaArtis = 2;         // Her dalgada eklenen düşman sayısı
    public float zorlukArtisi = 0.1f;        // Her dalgada düşman hız artışı (0.1 = %10)
    public int maxAktifDusman = 30;          // Sahnedeki en fazla düşman (performans için)
    public float ekranDisiMesafe = 2f;       // Ekran kenarından ne kadar dışarıda doğsunlar

    [Header("Durum (sadece izlemek için)")]
    public int mevcutDalga = 0;
    public float zorlukCarpani = 1f;

    private Camera kamera;

    void Start()
    {
        kamera = Camera.main;

        if (dusmanPrefab == null)
        {
            Debug.LogError("DalgaYoneticisi: Dusman Prefab kutusu boş! Prefab'ı Inspector'dan sürükle.");
            return;
        }

        StartCoroutine(DalgaDongusu());
    }

    IEnumerator DalgaDongusu()
    {
        while (true)
        {
            yield return StartCoroutine(DalgaOlustur());
        }
    }

    // Bir dalgayı başlatır: düşmanları dalga süresine yayarak doğurur.
    IEnumerator DalgaOlustur()
    {
        mevcutDalga++;
        ZorluguArtir();

        int dusmanSayisi = baslangicDusmanSayisi + (mevcutDalga - 1) * dalgaBasinaArtis;
        float aralik = dalgaSuresi / dusmanSayisi;

        Debug.Log("Dalga " + mevcutDalga + " başladı: " + dusmanSayisi + " düşman, hız çarpanı " + zorlukCarpani);

        for (int i = 0; i < dusmanSayisi; i++)
        {
            if (transform.childCount < maxAktifDusman)
            {
                DusmanDogur();
            }
            yield return new WaitForSeconds(aralik);
        }
    }

    void ZorluguArtir()
    {
        zorlukCarpani = 1f + (mevcutDalga - 1) * zorlukArtisi;
    }

    void DusmanDogur()
    {
        Vector3 konum = EkranDisiNokta();

        GameObject secilenPrefab = dusmanPrefab;
        if (zirhliDusmanPrefab != null && mevcutDalga >= zirhliBaslangicDalgasi && Random.value < zirhliCikmaIhtimali)
        {
            secilenPrefab = zirhliDusmanPrefab;
        }

        GameObject dusman = Instantiate(secilenPrefab, konum, Quaternion.identity, transform);

        DusmanHareket hareket = dusman.GetComponent<DusmanHareket>();
        if (hareket != null)
        {
            hareket.hiz *= zorlukCarpani;
        }
    }

    // Kameranın görüş alanının hemen dışında, rastgele bir kenardan nokta seçer.
    Vector3 EkranDisiNokta()
    {
        float yarimYukseklik = kamera.orthographicSize;
        float yarimGenislik = yarimYukseklik * kamera.aspect;
        Vector3 merkez = kamera.transform.position;

        float x;
        float y;

        switch (Random.Range(0, 4))
        {
            case 0: // üst
                x = Random.Range(-yarimGenislik, yarimGenislik);
                y = yarimYukseklik + ekranDisiMesafe;
                break;
            case 1: // alt
                x = Random.Range(-yarimGenislik, yarimGenislik);
                y = -(yarimYukseklik + ekranDisiMesafe);
                break;
            case 2: // sol
                x = -(yarimGenislik + ekranDisiMesafe);
                y = Random.Range(-yarimYukseklik, yarimYukseklik);
                break;
            default: // sağ
                x = yarimGenislik + ekranDisiMesafe;
                y = Random.Range(-yarimYukseklik, yarimYukseklik);
                break;
        }

        return new Vector3(merkez.x + x, merkez.y + y, 0f);
    }
}