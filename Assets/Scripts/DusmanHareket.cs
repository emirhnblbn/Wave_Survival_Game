using UnityEngine;

public class DusmanHareket : MonoBehaviour
{
    public float hiz = 2f;
    public float saldiriMesafesi = 1f;

    private Transform hedef;
    private Animator animator;
    private Vector3 baslangicOlcek;

    void Start()
    {
        baslangicOlcek = transform.localScale;
        animator = GetComponentInChildren<Animator>();

        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
        if (oyuncu != null) hedef = oyuncu.transform;
    }

    void Update()
    {
        if (hedef == null) return;

        float mesafe = Vector2.Distance(transform.position, hedef.position);
        bool yakinda = mesafe <= saldiriMesafesi;

        if (animator != null)
        {
            animator.SetBool("Saldiriyor", yakinda);
        }

        if (!yakinda)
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