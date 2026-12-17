using UnityEngine;

public class DusmanHareket : MonoBehaviour
{
    public float hiz = 2f;
    public float saldiriMesafesi = 1.5f;
    public float saldiriCikisPayi = 0.4f;

    [Header("Saldırı Ayarları")]
    public float saldiriHasari = 10f;
    public float saldiriSuresi = 1f;

    [Header("Hit Ayarları")]
    public float hitDurmaSuresi = 0.25f;

    [Header("Ölüm Ayarları")]
    public float olumYokOlmaSuresi = 0.4f;

    private Transform hedef;
    private CanSistemi hedefCan;
    private Animator animator;
    private Rigidbody2D rb;
    private Vector3 baslangicOlcek;
    private bool saldiriyor = false;
    private bool oldu = false;
    private float sonrakiSaldiriZamani = 0f;
    private float hitBitisZamani = 0f;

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
        if (oldu || hedef == null) return;

        if (Time.time < hitBitisZamani)
        {
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }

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

    public void HasarAldi()
    {
        if (oldu) return;
        hitBitisZamani = Time.time + hitDurmaSuresi;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (animator != null) animator.SetTrigger("Hit");
    }

    public void Ol()
    {
        if (oldu) return;
        oldu = true;
        saldiriyor = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("Saldiriyor", false);
            animator.SetTrigger("Oldu");
        }

        Destroy(gameObject, olumYokOlmaSuresi);
    }
}
