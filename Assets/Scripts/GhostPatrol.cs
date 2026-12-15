using System.Collections;

using UnityEngine;

using UnityEngine.Video;

using UnityEngine.UI;



public class GhostPatrol : MonoBehaviour

{

    [Header("Patrol Movement (Back & Forth Along Platform)")]

    public Vector3 moveDirection = Vector3.right;

    public float moveDistance = 200f;

    public float moveSpeed = 80f;

    public bool startReversed = false;

    public bool flipFacingOnTurn = true;



    [Header("Checkpoint Respawn")]

    public Transform spawnPoint;

    public float spawnHeightOffset = 30f;



    [Header("Player Kill & Game Over Settings")]

    public float killRadius = 20f;

    public GameObject gameOverUI;



    [Header("Death & Game Over Sounds")]

    public AudioClip deathSound;

    public AudioClip gameOverSound;

    public float gameOverSoundDelay = 0.8f;

    [UnityEngine.Range(0f, 1f)] public float soundVolume = 1f;

    public float respawnDelay = 4f;



    private float directionSign = 1f;

    private float traveled = 0f;

    private CharacterController playerCC;

    private static bool isGameOver = false;



    void Start()

    {

        isGameOver = false;

        directionSign = startReversed ? -1f : 1f;

        playerCC = FindFirstObjectByType<CharacterController>();



        if (spawnPoint == null)

        {

            GameObject spObj = GameObject.Find("RealGhostSpawnPoint") ?? GameObject.Find("Ghost towr spawn point");

            if (spObj != null) spawnPoint = spObj.transform;

        }

    }



    void Update()

    {

        if (isGameOver) return;



        float step = moveSpeed * Time.deltaTime;

        transform.position += moveDirection.normalized * directionSign * step;

        traveled += step;



        if (traveled >= moveDistance)

        {

            traveled = 0f;

            directionSign *= -1f;

            if (flipFacingOnTurn)

                transform.Rotate(0f, 180f, 0f, Space.World);

        }



        // Never kill the player while they are riding the elevator

        if (Elevator.IsPlayerRiding) return;



        if (playerCC != null)

        {

            Vector3 playerCenter = playerCC.bounds.center;

            float closestDist = Vector3.Distance(transform.position, playerCenter);



            foreach (Renderer r in GetComponentsInChildren<Renderer>())

            {

                Vector3 surfacePoint = r.bounds.ClosestPoint(playerCenter);

                float d = Vector3.Distance(surfacePoint, playerCenter);

                if (closestDist > d) closestDist = d;

            }



            if (killRadius >= closestDist)

                TriggerGhostDeath();

        }

    }



    private void OnTriggerEnter(Collider other)

    {

        if (isGameOver || Elevator.IsPlayerRiding) return;

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

            TriggerGhostDeath();

    }



    void TriggerGhostDeath()

    {

        if (isGameOver) return;

        isGameOver = true;

        Time.timeScale = 0f;



        foreach (AudioSource audio in FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude))

        {

            if (gameOverUI != null && audio.transform.IsChildOf(gameOverUI.transform)) continue;

            if (audio.isPlaying) audio.Pause();

        }



        PlayClipUnscaled(deathSound, "GhostDeathSound");



        if (gameOverSound != null)

            StartCoroutine(PlayDelayedGameOverSound());



        if (gameOverUI != null)

        {

            gameOverUI.SetActive(true);

            StartCoroutine(PlayGameOverAndRespawnAtCheckpoint());

        }

        else

        {

            StartCoroutine(RespawnAfterDelay(respawnDelay));

        }

    }



    void PlayClipUnscaled(AudioClip clip, string objName)

    {

        if (clip == null) return;

        GameObject tempAudio = new GameObject(objName);

        AudioSource src = tempAudio.AddComponent<AudioSource>();

        src.clip = clip;

        src.volume = soundVolume;

        src.spatialBlend = 0f;

        src.Play();

    }



    IEnumerator PlayDelayedGameOverSound()

    {

        yield return new WaitForSecondsRealtime(gameOverSoundDelay);

        PlayClipUnscaled(gameOverSound, "GhostGameOverSound");

    }



    IEnumerator PlayGameOverAndRespawnAtCheckpoint()

    {

        VideoPlayer vp = gameOverUI.GetComponentInChildren<VideoPlayer>(true);

        RawImage rawImg = gameOverUI.GetComponentInChildren<RawImage>(true);



        if (vp != null)

        {

            if (rawImg != null) rawImg.enabled = false;

            vp.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

            vp.isLooping = false;

            vp.Prepare();



            float prepTimeout = 3f;

            while (!vp.isPrepared && prepTimeout > 0f)

            {

                prepTimeout -= Time.unscaledDeltaTime;

                yield return null;

            }



            vp.Play();

            yield return null;

            if (rawImg != null) rawImg.enabled = true;



            float waitLen = vp.length > 0 ? (float)vp.length : respawnDelay;

            yield return new WaitForSecondsRealtime(waitLen);

        }

        else

        {

            yield return new WaitForSecondsRealtime(respawnDelay);

        }



        FinishRespawnAtCheckpoint();

    }



    IEnumerator RespawnAfterDelay(float delay)

    {

        yield return new WaitForSecondsRealtime(delay);

        FinishRespawnAtCheckpoint();

    }



    void FinishRespawnAtCheckpoint()

    {

        if (gameOverUI != null)

            gameOverUI.SetActive(false);



        if (playerCC != null && spawnPoint != null)

        {

            float safeOffset = Mathf.Max(spawnHeightOffset, 30f);

            playerCC.enabled = false;

            playerCC.transform.position = spawnPoint.position + Vector3.up * safeOffset;

            playerCC.transform.rotation = spawnPoint.rotation;

            playerCC.enabled = true;

        }



        foreach (AudioSource audio in FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude))

        {

            if (gameOverUI != null && audio.transform.IsChildOf(gameOverUI.transform)) continue;

            audio.UnPause();

        }



        Time.timeScale = 1f;

        isGameOver = false;

    }

}