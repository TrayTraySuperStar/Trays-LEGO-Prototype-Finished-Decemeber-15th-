using UnityEngine;

using TMPro;

using System.Collections;



public class CarStageGate : MonoBehaviour

{

    public Transform player;

    public Transform carSectionEndPoint;

    public TMP_Text barrierText;

    public float finishTriggerDistance = 300f;

    public float fadeOutDuration = 1.5f;



    [Header("Trial Complete Banner & Sound")]

    public AudioClip unlockSound;

    [Range(0f, 1f)] public float unlockSoundVolume = 1f;

    public string trialCompleteMessage = "TRIAL COMPLETE!";

    public float bannerDuration = 3.5f;



    private bool unlocked = false;

    private float trialBannerTimer;

    private Collider barrierCollider;

    private Renderer barrierRenderer;

    private AudioSource uiAudioSource;



    private void Awake()

    {

        uiAudioSource = gameObject.AddComponent<AudioSource>();

        uiAudioSource.playOnAwake = false;

        uiAudioSource.spatialBlend = 0f; // 2D sound so it is always loud and clear

    }



    private void Start()

    {

        barrierCollider = GetComponent<Collider>();

        barrierRenderer = GetComponent<Renderer>();

        if (barrierText != null) barrierText.text = "Pass car section to go on to the next zone";

    }



    private void Update()

    {

        if (trialBannerTimer > 0f) trialBannerTimer -= Time.deltaTime;



        if (unlocked || player == null) return;



        Transform target = carSectionEndPoint != null ? carSectionEndPoint : transform;

        Vector2 p2D = new Vector2(player.position.x, player.position.z);

        Vector2 t2D = new Vector2(target.position.x, target.position.z);



        if (Vector2.Distance(p2D, t2D) <= finishTriggerDistance)

        {

            UnlockCarBarrier();

        }

    }



    private void OnCollisionEnter(Collision col)

    {

        if (!unlocked && player != null && col.transform.root == player.root)

            UnlockCarBarrier();

    }



    private void OnTriggerEnter(Collider other)

    {

        if (!unlocked && player != null && other.transform.root == player.root)

            UnlockCarBarrier();

    }



    private void UnlockCarBarrier()

    {

        unlocked = true;

        trialBannerTimer = bannerDuration;



        if (unlockSound != null && uiAudioSource != null)

            uiAudioSource.PlayOneShot(unlockSound, unlockSoundVolume);



        StartCoroutine(FadeOutBarrier());

    }



    private IEnumerator FadeOutBarrier()

    {

        if (barrierCollider != null) barrierCollider.enabled = false;

        if (barrierText != null) barrierText.text = "CAR TRIAL COMPLETE! NEXT ZONE UNLOCKED!";



        Color startColor = Color.red;

        if (barrierRenderer != null)

        {

            Material mat = barrierRenderer.material;

            mat.SetFloat("_Surface", 1f);

            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);

            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

            mat.SetInt("_ZWrite", 0);

            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            mat.renderQueue = 3000;

            startColor = mat.color;

        }



        Color textStart = barrierText != null ? barrierText.color : Color.white;



        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.1f, fadeOutDuration))

        {

            float alpha = Mathf.Lerp(1f, 0f, t);

            if (barrierRenderer != null)

            {

                Color c = startColor; c.a = alpha;

                barrierRenderer.material.color = c;

            }

            if (barrierText != null)

            {

                Color tc = textStart; tc.a = alpha;

                barrierText.color = tc;

            }

            yield return null;

        }



        if (barrierRenderer != null) barrierRenderer.enabled = false;

        if (barrierText != null) barrierText.gameObject.SetActive(false);



        while (trialBannerTimer > 0f)

            yield return null;



        gameObject.SetActive(false);

    }



    private void OnGUI()

    {

        if (trialBannerTimer <= 0f || Time.timeScale == 0f) return;



        GUI.backgroundColor = Color.white;

        GUI.contentColor = Color.white;

        float scale = Mathf.Max(1f, Screen.height / 1080f);

        float p = 1f - (trialBannerTimer / bannerDuration);

        float a = p < 0.15f ? p / 0.15f : (p > 0.8f ? (1f - p) / 0.2f : 1f);

        float pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.06f;



        float bw = 760f * scale * pulse, bh = 140f * scale * pulse;

        float bx = (Screen.width - bw) * 0.5f, by = Screen.height * 0.28f - bh * 0.5f;



        GUI.color = new Color(0.08f, 0.78f, 0.82f, 0.96f * a);

        GUI.DrawTexture(new Rect(bx, by, bw, bh), Texture2D.whiteTexture);



        GUI.color = new Color(1f, 1f, 1f, a);

        GUIStyle bs = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(48f * scale * pulse) };

        GUI.Label(new Rect(bx, by, bw, bh), trialCompleteMessage + "\nNEXT ZONE UNLOCKED!", bs);

        GUI.color = Color.white;

    }

}