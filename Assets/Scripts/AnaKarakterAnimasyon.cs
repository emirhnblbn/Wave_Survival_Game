using UnityEngine;

public class AnaKarakterAnimasyon : MonoBehaviour
{
    [Header("Saldırı Ayarları")]
    public float saldiriHasari = 25f;
    public float saldiriMenzili = 2.0f;
    public float saldiriBeklemeSuresi = 0.25f;

    private Animator anim;
    private AnaKarakterYürüme yürüyüş;
    private int vurussayac = 0;
    private float sonrakiSaldiriZamani = 0f;

    private int deneme=0;

    void Awake()
    {
        anim = GetComponent<Animator>();
        yürüyüş = GetComponent<AnaKarakterYürüme>();
    }

    void Update()
    {
      
        if (yürüyüş.ölümü || Time.timeScale == 0f) return;

        Vector2 input = yürüyüş.hareketgirdisi;
        anim.SetBool("isWalking", input.sqrMagnitude > 0f);

        if (input.x > 0f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (input.x < 0f)
            transform.localScale = new Vector3(-1f, 1f, 1f);

        if (Input.GetMouseButtonDown(0))
        {
            TriggerAttack();
        }
    }

    public void TriggerAttack()
    {
        if (yürüyüş.ölümü || Time.time < sonrakiSaldiriZamani) return;

        sonrakiSaldiriZamani = Time.time + saldiriBeklemeSuresi;

        if (vurussayac == 0) anim.SetTrigger("Attack1");
        else if (vurussayac == 1) anim.SetTrigger("Attack2");
        else anim.SetTrigger("Attack3");

        vurussayac = (vurussayac + 1) % 3;

        // Menzildeki düşmanlara hasar ver
        for (int i = CanSistemi.TumCanlilar.Count - 1; i >= 0; i--)
        {
            CanSistemi hedefCan = CanSistemi.TumCanlilar[i];
            if (hedefCan == null || hedefCan.gameObject == gameObject || hedefCan.olduMu) continue;

            if (Vector2.Distance(transform.position, hedefCan.transform.position) <= saldiriMenzili)
            {
                hedefCan.HasarAl(saldiriHasari);
            }
        }
    }

    public void TriggerDie()
    {
        yürüyüş.Kill();
        anim.SetBool("isWalking", false);
        anim.SetBool("isDead", true);
    }
}