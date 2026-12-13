using UnityEngine;

public class DusmanHareket : MonoBehaviour
{
    public float hiz = 2f;
    public float saldiriMesafesi = 1.5f;
    public float saldiriCikisPayi = 0.4f;

    [Header("Saldırı Ayarları")]
    public float saldiriHasari = 10f;
    public float saldiriSuresi = 1f;

    private Transform hedef;
    private CanSistemi hedefCan;
    private Animator animator;
    private Rigidbody2D rb;
    private Vector3 baslangicOlcek;
    private bool saldiriyor = false;
    private float sonrakiSaldiriZamani = 0f;

    void Start()
    {
        baslangicOlcek = transform.localScale;
        rb = GetComponent<Rigidbody2D>();

        // Doğrudan altındaki "Gorsel" objesinin Animator'ını bulur
        Transform gorsel = transform.Find("Gorsel");
        if (gorsel != null)
            animator = gorsel.GetComponent<Animator>();
        else
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError(gameObject.name + " -> Gorsel üzerinde Animator bulunamadı!");

        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
        if (oyuncu != null)
        {
            hedef = oyuncu.transform;
            hedefCan = oyuncu.GetComponent<CanSistemi>();
        }
    }

    void Update()
    {
        if (hedef == null) return;

        if (hedefCan != null && hedefCan.olduMu)
        {
            saldiriyor = false;
            if (animator != null) animator.SetBool("Saldiriyor", false);
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }

        // Görselin gerçek dünya pozisyonu ile hedef arasındaki mesafeyi ölçer
        Vector3 merkezNokta = (animator != null) ? animator.transform.position : transform.position;
        float mesafe = Vector2.Distance(merkezNokta, hedef.position);

        if (!saldiriyor && mesafe <= saldiriMesafesi)
        {
            saldiriyor = true;
            if (animator != null) animator.SetBool("Saldiriyor", true);
        }
        else if (saldiriyor && mesafe > saldiriMesafesi + saldiriCikisPayi)
        {
            saldiriyor = false;
            if (animator != null) animator.SetBool("Saldiriyor", false);
        }

        if (saldiriyor)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            if (Time.time >= sonrakiSaldiriZamani)
            {
                sonrakiSaldiriZamani = Time.time + saldiriSuresi;
                if (hedefCan != null)
                {
                    hedefCan.HasarAl(saldiriHasari);
                }
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(
                transform.position, hedef.position, hiz * Time.deltaTime);
        }

        float yon = hedef.position.x < transform.position.x ? -1f : 1f;
        transform.localScale = new Vector3(
            Mathf.Abs(baslangicOlcek.x) * yon,
            baslangicOlcek.y,
            baslangicOlcek.z);
    }
}
