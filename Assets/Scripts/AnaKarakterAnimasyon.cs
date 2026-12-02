using UnityEngine;

public class AnaKarakterAnimasyon : MonoBehaviour
{
    private Animator anim;
    private AnaKarakterYürüme yürüyüş;
    private int vurussayac = 0;

    private int deneme=0;

    void Awake()
    {
        anim = GetComponent<Animator>();
        yürüyüş = GetComponent<AnaKarakterYürüme>();
    }

    void Update()
    {
      
        if (yürüyüş.ölümü) return;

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
        if (yürüyüş.ölümü) return;

        if (vurussayac == 0) anim.SetTrigger("Attack1");
        else if (vurussayac == 1) anim.SetTrigger("Attack2");
        else anim.SetTrigger("Attack3");

        vurussayac = (vurussayac + 1) % 3;
    }

    public void TriggerDie()
    {
        yürüyüş.Kill();
        anim.SetBool("isWalking", false);
        anim.SetBool("isDead", true);
    }
}