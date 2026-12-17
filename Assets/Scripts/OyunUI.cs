using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif

public class OyunUI : MonoBehaviour
{
    [Header("Oyuncu Referansı (Boşsa otomatik bulunur)")]
    [SerializeField] private CanSistemi oyuncuCan;

    [Header("Bloodlines Dark UI Görselleri")]
    [SerializeField] private Sprite canBarArkaPlan;
    [SerializeField] private Sprite canBarDolgu;
    [SerializeField] private Sprite panelArkaPlan;
    [SerializeField] private Sprite kirmiziButonNormal;
    [SerializeField] private Sprite kirmiziButonHover;
    [SerializeField] private Sprite griButonNormal;
    [SerializeField] private Sprite griButonHover;
    [SerializeField] private Sprite butonBasili;
    [SerializeField] private Sprite duraklatIkonNormal;
    [SerializeField] private Sprite duraklatIkonHover;

    [Header("Yazı Tipi ve Sesler")]
    [SerializeField] private Font yaziTipi;
    [SerializeField] private AudioClip tiklamaSesi;
    [SerializeField] private AudioClip uzerineGelmeSesi;

    private Image canDolguResmi;
    private GameObject duraklatPaneli;
    private GameObject olumPaneli;
    private AudioSource sesKaynagi;

    private bool oyunDuraklatildi = false;
    private bool oyunBitti = false;
    private bool olumSekansiBasladi = false;
    private float gosterilenCanOrani = 1f;

    private void Awake()
    {
        Time.timeScale = 1f;
        sesKaynagi = gameObject.AddComponent<AudioSource>();
        sesKaynagi.playOnAwake = false;
        sesKaynagi.ignoreListenerPause = true;

        EnsureEventSystem();
        HedefOyuncuyuBul();
        BuildUI();
    }

    private void Update()
    {
        if (oyuncuCan == null)
        {
            HedefOyuncuyuBul();
        }

        CanBariniGuncelle();

        if (!oyunBitti && !olumSekansiBasladi && oyuncuCan != null && oyuncuCan.olduMu)
        {
            olumSekansiBasladi = true;
            StartCoroutine(OlumEkraniSekansi());
            return;
        }

        if (!oyunBitti && !olumSekansiBasladi && EscBasildiMi())
        {
            if (oyunDuraklatildi)
                OyunuDevamEttir();
            else
                OyunuDuraklat();
        }
    }

    private bool EscBasildiMi()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }

    private void HedefOyuncuyuBul()
    {
        GameObject oyuncu = GameObject.FindGameObjectWithTag("Player");
        if (oyuncu != null)
        {
            oyuncuCan = oyuncu.GetComponent<CanSistemi>();
        }

        if (oyuncuCan == null)
        {
            AnaKarakterAnimasyon anim = FindFirstObjectByType<AnaKarakterAnimasyon>();
            if (anim != null)
            {
                oyuncuCan = anim.GetComponent<CanSistemi>();
            }
        }

        if (oyuncuCan != null)
        {
            // Ana karakterin kafasının üstündeki eski barı kapat
            oyuncuCan.canBariGoster = false;
        }
    }

    private void CanBariniGuncelle()
    {
        if (oyuncuCan == null || canDolguResmi == null) return;

        float hedefOran = Mathf.Clamp01(oyuncuCan.mevcutCan / Mathf.Max(1f, oyuncuCan.maxCan));
        gosterilenCanOrani = Mathf.Lerp(gosterilenCanOrani, hedefOran, Time.unscaledDeltaTime * 8f);
        canDolguResmi.fillAmount = gosterilenCanOrani;
    }

    private IEnumerator OlumEkraniSekansi()
    {
        if (oyunDuraklatildi)
        {
            oyunDuraklatildi = false;
            if (duraklatPaneli != null) duraklatPaneli.SetActive(false);
        }

        // dead animation (2 saniye) oynayana kadar bekle
        yield return new WaitForSecondsRealtime(2.0f);

        oyunBitti = true;
        Time.timeScale = 0f;
        if (olumPaneli != null)
        {
            olumPaneli.SetActive(true);
        }
    }

    public void OyunuDuraklat()
    {
        if (oyunBitti || olumSekansiBasladi) return;
        oyunDuraklatildi = true;
        Time.timeScale = 0f;
        if (duraklatPaneli != null) duraklatPaneli.SetActive(true);
    }

    public void OyunuDevamEttir()
    {
        oyunDuraklatildi = false;
        Time.timeScale = 1f;
        if (duraklatPaneli != null) duraklatPaneli.SetActive(false);
    }

    public void TekrarOyna()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OyundanCik()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void EnsureEventSystem()
    {
        EventSystem es = FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esObj.AddComponent<InputSystemUIInputModule>();
#else
            esObj.AddComponent<StandaloneInputModule>();
#endif
        }
    }

    private Font GetFont()
    {
        if (yaziTipi != null) return yaziTipi;
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    private void BuildUI()
    {
        GameObject canvasObj = new GameObject("OyunUICanvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Sol Üst Can Barı
        BuildHealthBar(canvasObj.transform);

        // 2. Sağ Üst Duraklat (Pause) Butonu
        BuildTopRightPauseButton(canvasObj.transform);

        // 3. Duraklat Menüsü (ESC -> Devam Et / Çık)
        duraklatPaneli = BuildMenuModal(
            canvasObj.transform,
            "DuraklatPaneli",
            "OYUN DURAKLATILDI",
            "DEVAM ET",
            OyunuDevamEttir,
            "ÇIKIŞ",
            OyundanCik
        );
        duraklatPaneli.SetActive(false);

        // 4. Ölüm / Game Over Menüsü (dead animation sonrası -> Tekrar Oyna / Çık)
        olumPaneli = BuildMenuModal(
            canvasObj.transform,
            "OlumPaneli",
            "ÖLDÜN",
            "TEKRAR OYNA",
            TekrarOyna,
            "ÇIKIŞ",
            OyundanCik
        );
        olumPaneli.SetActive(false);
    }

    private void BuildHealthBar(Transform parent)
    {
        GameObject container = new GameObject("SolUstCanBari");
        container.transform.SetParent(parent, false);

        RectTransform rect = container.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(28f, -24f);
        rect.sizeDelta = new Vector2(360f, 54f);

        // Arka plan çerçeve (Bloodlines empty bar)
        Image bgImg = container.AddComponent<Image>();
        bgImg.sprite = canBarArkaPlan;
        bgImg.type = Image.Type.Simple;
        bgImg.preserveAspect = false;
        bgImg.color = Color.white;

        // Kırmızı dolgu (Bloodlines full bar)
        GameObject fillObj = new GameObject("CanDolgu");
        fillObj.transform.SetParent(container.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        canDolguResmi = fillObj.AddComponent<Image>();
        canDolguResmi.sprite = canBarDolgu;
        canDolguResmi.type = Image.Type.Filled;
        canDolguResmi.fillMethod = Image.FillMethod.Horizontal;
        canDolguResmi.fillOrigin = (int)Image.OriginHorizontal.Left;
        canDolguResmi.fillAmount = 1f;
        canDolguResmi.raycastTarget = false;
    }

    private void BuildTopRightPauseButton(Transform parent)
    {
#if UNITY_EDITOR
        if (duraklatIkonNormal == null)
        {
            duraklatIkonNormal = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Alebardium/Bloodlines UI/Textures/Icon/Icons_settins_frame.png");
        }
        if (duraklatIkonHover == null)
        {
            duraklatIkonHover = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Alebardium/Bloodlines UI/Textures/Icon/Icons_20.png");
        }
#endif

        Sprite normal = duraklatIkonNormal != null ? duraklatIkonNormal : griButonNormal;
        Sprite hover = duraklatIkonHover != null ? duraklatIkonHover : griButonHover;

        Button pauseBtn = CreateBloodlinesButton(
            parent,
            "DuraklatButonu",
            "",
            new Vector2(68f, 68f),
            normal,
            hover,
            OyunuDuraklat
        );

        RectTransform rect = pauseBtn.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-28f, -24f);
    }

    private GameObject BuildMenuModal(
        Transform parent,
        string objAdi,
        string baslik,
        string ilkButonMetni,
        UnityEngine.Events.UnityAction ilkButonAksiyon,
        string ikinciButonMetni,
        UnityEngine.Events.UnityAction ikinciButonAksiyon)
    {
        // Karanlık tam ekran arka plan örtüsü
        GameObject overlay = new GameObject(objAdi);
        overlay.transform.SetParent(parent, false);

        RectTransform overlayRect = overlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImg = overlay.AddComponent<Image>();
        overlayImg.color = new Color(0f, 0f, 0f, 0.72f);

        // Gotik çerçeveli orta panel (Frame_main_menu_red)
        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(overlay.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(460f, 440f);

        Image panelImg = panel.AddComponent<Image>();
        if (panelArkaPlan != null)
        {
            panelImg.sprite = panelArkaPlan;
            panelImg.type = Image.Type.Simple;
            panelImg.color = Color.white;
        }
        else
        {
            panelImg.color = new Color(0.06f, 0.06f, 0.06f, 0.96f);
        }

        // Başlık
        GameObject titleObj = new GameObject("Baslik");
        titleObj.transform.SetParent(panel.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -46f);
        titleRect.sizeDelta = new Vector2(460f, 70f);

        Text titleText = titleObj.AddComponent<Text>();
        titleText.font = GetFont();
        titleText.text = baslik;
        titleText.fontSize = 36;
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = new Color(0.88f, 0.16f, 0.16f, 1f);

        // 1. Buton (Devam Et / Tekrar Oyna - Kırmızı)
        Button btn1 = CreateBloodlinesButton(
            panel.transform,
            "BirinciButon",
            ilkButonMetni,
            new Vector2(300f, 76f),
            kirmiziButonNormal,
            kirmiziButonHover,
            ilkButonAksiyon
        );
        btn1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 10f);

        // 2. Buton (Çıkış - Gri)
        Button btn2 = CreateBloodlinesButton(
            panel.transform,
            "IkinciButon",
            ikinciButonMetni,
            new Vector2(300f, 76f),
            griButonNormal,
            griButonHover,
            ikinciButonAksiyon
        );
        btn2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -92f);

        return overlay;
    }

    private Button CreateBloodlinesButton(
        Transform parent,
        string name,
        string label,
        Vector2 size,
        Sprite normalSprite,
        Sprite hoverSprite,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.sprite = normalSprite;
        img.type = Image.Type.Simple;
        img.color = Color.white;

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        if (hoverSprite != null || butonBasili != null)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            SpriteState state = new SpriteState
            {
                highlightedSprite = hoverSprite != null ? hoverSprite : normalSprite,
                selectedSprite = hoverSprite != null ? hoverSprite : normalSprite,
                pressedSprite = butonBasili != null ? butonBasili : normalSprite
            };
            btn.spriteState = state;
        }

        btn.onClick.AddListener(() =>
        {
            if (tiklamaSesi != null && sesKaynagi != null)
                sesKaynagi.PlayOneShot(tiklamaSesi);
            onClick?.Invoke();
        });

        // Buton yazısı
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text btnText = textObj.AddComponent<Text>();
        btnText.font = GetFont();
        btnText.text = label;
        btnText.fontSize = 24;
        btnText.fontStyle = FontStyle.Bold;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = new Color(0.95f, 0.92f, 0.88f, 1f);
        btnText.raycastTarget = false;

        return btn;
    }
}
