using System.Runtime.CompilerServices;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class AnaKarakterYürüme : MonoBehaviour
{
    public float yürümehızı = 5f;
    public bool ölümü { get; private set; }
    public Vector2 hareketgirdisi { get; private set; }

    private Rigidbody2D rb;

    private Animator anim;



    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {

        if (ölümü)
        {
            hareketgirdisi = Vector2.zero;
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        hareketgirdisi = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = hareketgirdisi * yürümehızı;
    }
    public void Kill()
    {
        ölümü = true;
    }
}
