using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    [Header("Takip Ayarları")]
    public Transform hedef;         // Boş bırakılırsa "Player" tag'li objeyi bulur
    public float yumusaklik = 8f;

    [Header("Harita Sınırları")]
    public bool otomatikSinirBul = true;    // "GameBackground" objesinin boyutunu otomatik alır
    public string arkaplanObjesiAdi = "GameBackground";
    public Vector2 haritaMin = new Vector2(-20f, -12f);
    public Vector2 haritaMax = new Vector2(20f, 12f);

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (hedef == null)
        {
            GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
            if (oyuncu != null)
            {
                hedef = oyuncu.transform;
            }
        }

        if (otomatikSinirBul)
        {
            GameObject arkaplan = GameObject.Find(arkaplanObjesiAdi);
            if (arkaplan != null)
            {
                SpriteRenderer sr = arkaplan.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    haritaMin = sr.bounds.min;
                    haritaMax = sr.bounds.max;
                }
            }
        }
    }

    void LateUpdate()
    {
        if (hedef == null || cam == null) return;

        Vector3 hedefKonum = new Vector3(hedef.position.x, hedef.position.y, transform.position.z);
        Vector3 yeniKonum = Vector3.Lerp(transform.position, hedefKonum, Time.deltaTime * yumusaklik);

        float yarimYukseklik = cam.orthographicSize;
        float yarimGenislik = yarimYukseklik * cam.aspect;

        float minX = haritaMin.x + yarimGenislik;
        float maxX = haritaMax.x - yarimGenislik;
        float minY = haritaMin.y + yarimYukseklik;
        float maxY = haritaMax.y - yarimYukseklik;

        // Harita kameradan küçükse ortala, büyükse sınırla (dışarıdaki boşluk görünmez)
        yeniKonum.x = (minX > maxX) ? (haritaMin.x + haritaMax.x) * 0.5f : Mathf.Clamp(yeniKonum.x, minX, maxX);
        yeniKonum.y = (minY > maxY) ? (haritaMin.y + haritaMax.y) * 0.5f : Mathf.Clamp(yeniKonum.y, minY, maxY);

        transform.position = yeniKonum;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 merkez = new Vector3((haritaMin.x + haritaMax.x) * 0.5f, (haritaMin.y + haritaMax.y) * 0.5f, 0f);
        Vector3 boyut = new Vector3(haritaMax.x - haritaMin.x, haritaMax.y - haritaMin.y, 0f);
        Gizmos.DrawWireCube(merkez, boyut);
    }
}
