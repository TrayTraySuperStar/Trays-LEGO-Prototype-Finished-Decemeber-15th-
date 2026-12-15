using System.Collections;

using UnityEngine;



public class TorchSystem : MonoBehaviour

{

    public static TorchSystem Instance;



    [Header("Torch Objects")]

    public GameObject worldTorchPickup;

    public Transform handHoldPoint;

    public Texture2D torchIconTexture;

    public Vector3 handLocalPosition = new Vector3(1.6f, 1.1f, 0.6f);

    public Vector3 handLocalRotation = new Vector3(80f, 0f, 0f);

    public float torchScaleMultiplier = 1f;



    [Header("Blue Light Settings")]

    public KeyCode toggleKey = KeyCode.F;

    public string tooScaredMessage = "You are too scared to use this right now!";



    [Header("King Ghost Boss (Luigi's Mansion Defeat)")]

    public GameObject kingGhostBoss;

    public float bossAttackRange = 250f;

    public AudioClip vacuumBurstSound;



    public bool hasTorch { get; private set; }

    public bool isTorchOn { get; private set; }



    private Transform activeHandAnchor;

    private GameObject equippedTorch;

    private Vector3 originalTorchScale;

    private GameObject blueBeamVisual;

    private Light blueSpotLight;

    private bool bossDefeated = false;

    private bool isDefeatingBoss = false;

    private float scaredWarningTimer = 0f;

    private AudioSource audioSource;



    void Awake()

    {

        Instance = this;

        audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;

        audioSource.spatialBlend = 0f;

    }



    void Update()

    {

        if (scaredWarningTimer > 0f)

            scaredWarningTimer -= Time.deltaTime;



        if (!hasTorch)

        {

            if (worldTorchPickup != null && worldTorchPickup.activeInHierarchy && IsTouchingTorch())

                CollectTorch();

            return;

        }



        if (Input.GetKeyDown(toggleKey))

            ToggleTorch();



        if (isTorchOn && !bossDefeated && !isDefeatingBoss && IsNearKingBoss() && Input.GetKeyDown(KeyCode.E))

            StartCoroutine(DefeatKingGhostLuigisMansion());

    }



    void LateUpdate()

    {

        if (!hasTorch || activeHandAnchor == null) return;



        if (handHoldPoint == null)

        {

            activeHandAnchor.localPosition = handLocalPosition;

            activeHandAnchor.localRotation = Quaternion.Euler(handLocalRotation);

        }



        if (equippedTorch != null)

        {

            equippedTorch.transform.localScale = originalTorchScale * torchScaleMultiplier;

            equippedTorch.transform.rotation = activeHandAnchor.rotation;

            equippedTorch.transform.position = activeHandAnchor.position;

        }

    }



    bool IsNearKingBoss()

    {

        if (kingGhostBoss == null || !kingGhostBoss.activeInHierarchy) return false;

        Vector3 bossPos = kingGhostBoss.transform.position;

        Renderer r = kingGhostBoss.GetComponentInChildren<Renderer>(true);

        if (r != null) bossPos = r.bounds.center;



        // Check horizontal X/Z distance so elevator height never blocks it

        float flatDist = Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(bossPos.x, bossPos.z));

        return bossAttackRange >= flatDist;

    }



    bool IsTouchingTorch()

    {

        Renderer[] rends = worldTorchPickup.GetComponentsInChildren<Renderer>(true);

        if (rends.Length != 0)

        {

            Bounds totalBounds = rends[0].bounds;

            for (int i = 1; i != rends.Length; i++) totalBounds.Encapsulate(rends[i].bounds);

            totalBounds.Expand(15f);

            if (totalBounds.Contains(transform.position)) return true;

        }

        return 30f >= Vector3.Distance(transform.position, worldTorchPickup.transform.position);

    }



    private void OnTriggerEnter(Collider other)

    {

        if (!hasTorch && worldTorchPickup != null && other.transform.root == worldTorchPickup.transform.root)

            CollectTorch();

    }



    private void OnControllerColliderHit(ControllerColliderHit hit)

    {

        if (!hasTorch && worldTorchPickup != null && hit.transform.root == worldTorchPickup.transform.root)

            CollectTorch();

    }



    public void CollectTorch()

    {

        if (hasTorch) return;

        hasTorch = true;



        Transform parentTarget = handHoldPoint != null ? handHoldPoint : transform;

        GameObject handAnchor = new GameObject("LeftHandTorchAnchor");

        handAnchor.transform.SetParent(parentTarget);

        handAnchor.transform.localPosition = handHoldPoint != null ? Vector3.zero : handLocalPosition;

        handAnchor.transform.localRotation = handHoldPoint != null ? Quaternion.identity : Quaternion.Euler(handLocalRotation);

        activeHandAnchor = handAnchor.transform;



        if (worldTorchPickup != null)

        {

            equippedTorch = worldTorchPickup;

            foreach (Collider c in equippedTorch.GetComponentsInChildren<Collider>(true)) c.enabled = false;

            equippedTorch.transform.SetParent(null);

            originalTorchScale = equippedTorch.transform.localScale;

        }



        GameObject lightObj = new GameObject("BlueTorchSpotLight");

        lightObj.transform.SetParent(handAnchor.transform, false);

        lightObj.transform.localPosition = new Vector3(0f, 0.3f, 0f);

        lightObj.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);



        blueSpotLight = lightObj.AddComponent<Light>();

        blueSpotLight.type = LightType.Spot;

        blueSpotLight.color = new Color(0.1f, 0.65f, 1f);

        blueSpotLight.range = 400f;

        blueSpotLight.spotAngle = 70f;

        blueSpotLight.intensity = 5000f;



        blueBeamVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        Destroy(blueBeamVisual.GetComponent<Collider>());

        blueBeamVisual.transform.SetParent(handAnchor.transform, false);

        blueBeamVisual.transform.localPosition = new Vector3(0f, 2.5f, 0f);

        blueBeamVisual.transform.localRotation = Quaternion.identity;

        blueBeamVisual.transform.localScale = new Vector3(0.45f, 2.5f, 0.45f);



        Renderer beamRend = blueBeamVisual.GetComponent<Renderer>();

        if (beamRend != null)

        {

            Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            Material mat = new Material(s);

            if (mat.HasProperty("_Surface")) { mat.SetFloat("_Surface", 1f); mat.renderQueue = 3000; }

            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);

            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

            mat.SetInt("_ZWrite", 0);

            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            Color beamCol = new Color(0.15f, 0.75f, 1f, 0.42f);

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", beamCol);

            if (mat.HasProperty("_Color")) mat.color = beamCol;

            if (mat.HasProperty("_EmissionColor")) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", new Color(0.15f, 0.75f, 1f) * 2.5f); }

            beamRend.material = mat;

        }



        isTorchOn = false;

        blueSpotLight.enabled = false;

        blueBeamVisual.SetActive(false);

    }



    public void ToggleTorch()

    {

        if (!hasTorch) return;



        if (!isTorchOn && !IsNearKingBoss())

        {

            scaredWarningTimer = 2.5f;

            return;

        }



        isTorchOn = !isTorchOn;

        if (blueSpotLight != null) blueSpotLight.enabled = isTorchOn;

        if (blueBeamVisual != null) blueBeamVisual.SetActive(isTorchOn);

    }



    IEnumerator DefeatKingGhostLuigisMansion()

    {

        isDefeatingBoss = true;

        if (vacuumBurstSound != null) audioSource.PlayOneShot(vacuumBurstSound);



        foreach (Renderer r in kingGhostBoss.GetComponentsInChildren<Renderer>(true))

        {

            foreach (Material m in r.materials)

            {

                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.red);

                if (m.HasProperty("_Color")) m.color = Color.red;

                if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.red * 2f); }

            }

        }



        foreach (MonoBehaviour mb in kingGhostBoss.GetComponents<MonoBehaviour>()) mb.enabled = false;



        Vector3 origPos = kingGhostBoss.transform.position;

        Vector3 origScale = kingGhostBoss.transform.localScale;

        for (float t = 0f; 1f >= t; t += Time.deltaTime / 1.4f)

        {

            kingGhostBoss.transform.position = origPos + Random.insideUnitSphere * 2.5f;

            kingGhostBoss.transform.Rotate(Vector3.up, 900f * Time.deltaTime);

            kingGhostBoss.transform.localScale = Vector3.Lerp(origScale, Vector3.zero, t * t);

            yield return null;

        }



        GameObject puff = new GameObject("GhostVanishPuff");

        puff.transform.position = origPos;

        ParticleSystem ps = puff.AddComponent<ParticleSystem>();

        var main = ps.main;

        main.startColor = new Color(0.85f, 0.9f, 1f, 0.85f);

        main.startSize = new ParticleSystem.MinMaxCurve(6f, 14f);

        main.startLifetime = 1.2f;

        main.startSpeed = 18f;

        var shape = ps.shape;

        shape.shapeType = ParticleSystemShapeType.Sphere;

        shape.radius = 6f;

        ps.Emit(40);

        Destroy(puff, 2f);



        kingGhostBoss.SetActive(false);

        bossDefeated = true;

        isDefeatingBoss = false;



        isTorchOn = false;

        if (blueSpotLight != null) blueSpotLight.enabled = false;

        if (blueBeamVisual != null) blueBeamVisual.SetActive(false);

    }



    void OnGUI()

    {

        if (Time.timeScale == 0f) return;

        float scale = Mathf.Max(1f, Screen.height / 1080f);



        if (scaredWarningTimer > 0f)

        {

            float bw = 820f * scale, bh = 100f * scale;

            float bx = (Screen.width - bw) * 0.5f, by = Screen.height * 0.25f;

            GUI.color = new Color(0.55f, 0.15f, 0.75f, 0.95f); GUI.DrawTexture(new Rect(bx, by, bw, bh), Texture2D.whiteTexture);



            GUIStyle ws = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(32f * scale) };

            GUI.color = Color.black;

            GUI.Label(new Rect(bx + 2 * scale, by + 2 * scale, bw, bh), tooScaredMessage, ws);

            GUI.color = Color.white;

            GUI.Label(new Rect(bx, by, bw, bh), tooScaredMessage, ws);

        }



        if (!hasTorch) return;



        float size = 96f * scale, x = 28f * scale, y = Screen.height - size - (28f * scale);

        GUI.color = isTorchOn ? new Color(0.15f, 0.75f, 1f, 0.95f) : new Color(0.2f, 0.2f, 0.25f, 0.85f);

        GUI.DrawTexture(new Rect(x, y, size, size), Texture2D.whiteTexture);



        if (torchIconTexture != null)

        {

            GUI.color = Color.white;

            GUI.DrawTexture(new Rect(x + 10 * scale, y + 10 * scale, size - 20 * scale, size - 20 * scale), torchIconTexture);

        }



        GUIStyle s = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(18f * scale) };

        GUI.color = Color.white;

        GUI.Label(new Rect(x, y, size, size), (torchIconTexture == null ? "TORCH\n" : "\n\n") + (isTorchOn ? "ON [F]" : "OFF [F]"), s);



        if (GUI.Button(new Rect(x, y, size, size), GUIContent.none, GUIStyle.none))

            ToggleTorch();



        if (isTorchOn && !bossDefeated && !isDefeatingBoss && IsNearKingBoss())

        {

            float bw = 420f * scale, bh = 80f * scale, bx = (Screen.width - bw) * 0.5f, by = Screen.height * 0.75f;

            GUI.color = new Color(0.1f, 0.65f, 1f, 0.96f);

            if (GUI.Button(new Rect(bx, by, bw, bh), ""))

                StartCoroutine(DefeatKingGhostLuigisMansion());



            GUIStyle bs = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(28f * scale) };

            GUI.color = Color.white;

            GUI.Label(new Rect(bx, by, bw, bh), "FLASH KING GHOST! [E]", bs);

        }

        GUI.color = Color.white;

    }

}