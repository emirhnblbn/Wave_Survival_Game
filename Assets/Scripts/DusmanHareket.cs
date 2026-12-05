using UnityEngine;

public class DusmanHareket : MonoBehaviour
{
    public float hiz = 2f;
    public float saldiriMesafesi = 1f;

    [Header("Saldırı Ayarları")]
    public float saldiriHasari = 10f;
    public float saldiriSuresi = 1f;

    private Transform hedef;
    private CanSistemi hedefCan;
    private Animator animator;
    private Vector3 baslangicOlcek;
    private float sonrakiSaldiriZamani = 0f;

    void Start()
    {
        baslangicOlcek = transform.localScale;
        animator = GetComponentInChildren<Animator>();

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
            if (animator != null) animator.SetBool("Saldiriyor", false);
            return;
        }

        float mesafe = Vector2.Distance(transform.position, hedef.position);
        bool yakinda = mesafe <= saldiriMesafesi;

        if (animator != null)
        {
            animator.SetBool("Saldiriyor", yakinda);
        }

        if (yakinda)
        {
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