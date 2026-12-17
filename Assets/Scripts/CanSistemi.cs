using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanSistemi : MonoBehaviour
{
    public static readonly List<CanSistemi> TumCanlilar = new List<CanSistemi>();

    [Header("Can Ayarları")]
    public float maxCan = 100f;
    public float mevcutCan = 100f;
    public bool olduMu { get; private set; }

    [Header("Can Barı Görünümü")]
    public bool canBariGoster = true;
    public float barYukseklik = 1.6f;
    public float barGenislik = 64f;
    public float barKalinlik = 8f;
    public Color barRengi = new Color(0.15f, 0.85f, 0.25f, 0.95f);

    private SpriteRenderer[] spriteRenderers;
    private Coroutine hasarEfektCoroutine;
    private DusmanHareket dusmanHareket;
    private static Texture2D beyazDoku;

    private void OnEnable()
    {
        if (!TumCanlilar.Contains(this))
        {
            TumCanlilar.Add(this);
        }
    }

    private void OnDisable()
    {
        TumCanlilar.Remove(this);
    }

    private void OnDestroy()
    {
        TumCanlilar.Remove(this);
    }

    private void Awake()
    {
        mevcutCan = maxCan;
        olduMu = false;
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        dusmanHareket = GetComponent<DusmanHareket>();
    }

    public void HasarAl(float hasar)
    {
        if (olduMu || hasar <= 0f) return;

        mevcutCan = Mathf.Max(0f, mevcutCan - hasar);

        if (gameObject.activeInHierarchy && spriteRenderers != null && spriteRenderers.Length > 0)
        {
            if (hasarEfektCoroutine != null)
            {
                StopCoroutine(hasarEfektCoroutine);
            }
            hasarEfektCoroutine = StartCoroutine(HasarParlamasi());
        }

        if (mevcutCan <= 0f)
        {
            Ol();
        }
        else if (dusmanHareket != null)
        {
            dusmanHareket.HasarAldi();
        }
    }

    private void Ol()
    {
        if (olduMu) return;
        olduMu = true;

        // Ana karakter ise dead animation oynat
        AnaKarakterAnimasyon karakterAnim = GetComponent<AnaKarakterAnimasyon>();
        if (karakterAnim != null)
        {
            karakterAnim.TriggerDie();
            return;
        }

        // Düşman ise ölme animasyonunu oynat ve sonra yok et
        DusmanHareket dusman = GetComponent<DusmanHareket>();
        if (dusman != null)
        {
            dusman.Ol();
            return;
        }

        Destroy(gameObject);
    }

    private IEnumerator HasarParlamasi()
    {
        SetSpriteColor(new Color(1f, 0.35f, 0.35f, 1f));
        yield return new WaitForSeconds(0.1f);
        SetSpriteColor(Color.white);
        hasarEfektCoroutine = null;
    }

    private void SetSpriteColor(Color renk)
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = renk;
            }
        }
    }

    private void OnGUI()
    {
        if (!canBariGoster || olduMu || Time.timeScale == 0f || Camera.main == null) return;

        if (beyazDoku == null)
        {
            beyazDoku = new Texture2D(1, 1);
            beyazDoku.SetPixel(0, 0, Color.white);
            beyazDoku.Apply();
        }

        Vector3 dunyaKonum = transform.position + new Vector3(0f, barYukseklik, 0f);
        Vector3 ekranKonum = Camera.main.WorldToScreenPoint(dunyaKonum);
        if (ekranKonum.z <= 0f) return;

        float x = ekranKonum.x - barGenislik * 0.5f;
        float y = Screen.height - ekranKonum.y - barKalinlik * 0.5f;

        // Siyah çerçeve
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(x - 1f, y - 1f, barGenislik + 2f, barKalinlik + 2f), beyazDoku);

        // Arka plan koyu gri
        GUI.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
        GUI.DrawTexture(new Rect(x, y, barGenislik, barKalinlik), beyazDoku);

        // Can doluluk oranı
        float oran = Mathf.Clamp01(mevcutCan / Mathf.Max(1f, maxCan));
        GUI.color = barRengi;
        GUI.DrawTexture(new Rect(x, y, barGenislik * oran, barKalinlik), beyazDoku);
        GUI.color = Color.white;
    }
}
