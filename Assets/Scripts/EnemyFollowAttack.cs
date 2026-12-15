using UnityEngine;



public class EnemyFollowAttack : MonoBehaviour

{

    public Transform player;

    public Transform leftFoot;

    public Transform rightFoot;



    [Header("Movement & Combat")]

    public float moveSpeed = 30f;

    public float chaseRange = 500f;

    public float attackRange = 35f;

    public int damage = 20;

    public float attackCooldown = 1.5f;

    public float facingOffset = 0f;



    [Header("Foot Walk Swing")]

    public float walkSwingSpeed = 10f;

    public float walkSwingDistance = 1.5f;



    [Header("Barrier & Tree Blocking")]

    public float obstacleCheckDistance = 6f;

    public float maxHeightDifference = 30f;



    [Header("Zombie Grunt Audio")]

    public AudioClip zombieGruntClip;

    [Range(0f, 1f)] public float gruntVolume = 0.25f;

    public float gruntStartOffset = 0.6f;

    public float minGruntInterval = 1.5f;

    public float maxGruntInterval = 3.5f;



    private float nextAttackTime = 0f;

    private float nextGruntTime = 0f;

    private static float nextGlobalGruntTime = 0f;

    private static AudioClip sharedGruntClip;

    private bool hasSpottedPlayer = false;

    private AudioSource zombieAudio;

    private PlayerHealth playerHealth;

    private Vector3 bodyOffset;

    private Vector3 leftFootStartLocalPos;

    private Vector3 rightFootStartLocalPos;

    private float spawnY;



    void Start()

    {

        spawnY = transform.position.y;

        playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (playerHealth != null) player = playerHealth.transform;



        if (zombieGruntClip != null) sharedGruntClip = zombieGruntClip;

        else if (sharedGruntClip != null) zombieGruntClip = sharedGruntClip;



        zombieAudio = GetComponent<AudioSource>();

        if (zombieAudio == null) zombieAudio = gameObject.AddComponent<AudioSource>();



        zombieAudio.playOnAwake = false;

        zombieAudio.volume = gruntVolume;

        zombieAudio.spatialBlend = 0f;



        Renderer[] rends = GetComponentsInChildren<Renderer>();

        if (rends.Length != 0)

        {

            Bounds b = rends[0].bounds;

            for (int i = 1; i != rends.Length; i++) b.Encapsulate(rends[i].bounds);

            bodyOffset = b.center - transform.position;

        }



        if (leftFoot != null) leftFootStartLocalPos = leftFoot.localPosition;

        if (rightFoot != null) rightFootStartLocalPos = rightFoot.localPosition;

    }



    void Update()

    {

        // Stop/pause grunting immediately while Game Over or paused

        if (Time.timeScale == 0f || CarCollisionHandler.IsPlayerDead)

        {

            if (zombieAudio != null && zombieAudio.isPlaying) zombieAudio.Stop();

            hasSpottedPlayer = false;

            return;

        }



        if (zombieGruntClip == null && sharedGruntClip != null) zombieGruntClip = sharedGruntClip;

        if (player == null) return;



        if (Mathf.Abs(player.position.y - spawnY) > maxHeightDifference)

        {

            ResetFeet();

            return;

        }



        Vector3 currentBodyPos = transform.position + bodyOffset;

        Vector3 toPlayer = player.position - currentBodyPos;

        toPlayer.y = 0f;



        if (toPlayer.sqrMagnitude > 0.01f)

        {

            float targetYaw = Quaternion.LookRotation(toPlayer).eulerAngles.y + facingOffset;

            float turnStep = Mathf.DeltaAngle(transform.eulerAngles.y, targetYaw);

            transform.RotateAround(currentBodyPos, Vector3.up, turnStep);

            bodyOffset = currentBodyPos - transform.position;

        }



        float distance = toPlayer.magnitude;



        if (chaseRange >= distance)

        {

            if (!hasSpottedPlayer)

            {

                hasSpottedPlayer = true;

                nextGruntTime = 0f;

            }

            TryPlayZombieGrunt(distance, !zombieAudio.isPlaying && nextGruntTime == 0f);

        }

        else

        {

            hasSpottedPlayer = false;

        }



        if (chaseRange >= distance && distance > attackRange)

        {

            Vector3 desiredDir = toPlayer.normalized;

            Vector3 moveDir = GetUnblockedDirection(desiredDir);

            if (moveDir != Vector3.zero) transform.position += moveDir * moveSpeed * Time.deltaTime;



            float stride = Mathf.Sin(Time.time * walkSwingSpeed) * walkSwingDistance;

            if (leftFoot != null) leftFoot.localPosition = leftFootStartLocalPos + new Vector3(0f, 0f, stride);

            if (rightFoot != null) rightFoot.localPosition = rightFootStartLocalPos + new Vector3(0f, 0f, -stride);

        }

        else

        {

            ResetFeet();

            if (attackRange >= distance && Time.time >= nextAttackTime)

            {

                nextAttackTime = Time.time + attackCooldown;

                if (playerHealth != null) playerHealth.TakeDamage(damage);

            }

        }

    }



    void TryPlayZombieGrunt(float distance, bool forceImmediate = false)

    {

        AudioClip clip = zombieGruntClip != null ? zombieGruntClip : sharedGruntClip;

        if (clip == null || zombieAudio == null || Time.timeScale == 0f || CarCollisionHandler.IsPlayerDead || gruntVolume <= 0f) return;



        if (forceImmediate || (Time.time >= nextGruntTime && Time.time >= nextGlobalGruntTime && !zombieAudio.isPlaying))

        {

            float distanceFactor = Mathf.Clamp01(1f - (distance / Mathf.Max(1f, chaseRange)));

            zombieAudio.clip = clip;

            zombieAudio.volume = Mathf.Max(0.4f, distanceFactor) * gruntVolume;

            zombieAudio.pitch = Random.Range(0.92f, 1.1f);

            zombieAudio.time = Mathf.Clamp(gruntStartOffset, 0f, Mathf.Max(0f, clip.length - 0.1f));

            zombieAudio.Play();



            nextGruntTime = Time.time + Random.Range(minGruntInterval, maxGruntInterval);

            nextGlobalGruntTime = Time.time + 0.8f;

        }

    }



    Vector3 GetUnblockedDirection(Vector3 forwardDir)

    {

        if (!HitsTreeOrBarrier(forwardDir)) return forwardDir;

        Vector3 leftDir = Quaternion.Euler(0f, -65f, 0f) * forwardDir;

        if (!HitsTreeOrBarrier(leftDir)) return leftDir.normalized;

        Vector3 rightDir = Quaternion.Euler(0f, 65f, 0f) * forwardDir;

        if (!HitsTreeOrBarrier(rightDir)) return rightDir.normalized;

        return Vector3.zero;

    }



    bool HitsTreeOrBarrier(Vector3 dir)

    {

        Vector3 origin = new Vector3((transform.position + bodyOffset).x, transform.position.y + 3f, (transform.position + bodyOffset).z);

        RaycastHit[] hits = Physics.RaycastAll(origin, dir, obstacleCheckDistance, ~0, QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)

        {

            if (hit.transform.IsChildOf(transform) || hit.transform == transform) continue;

            if (hit.transform.IsChildOf(player) || hit.transform == player) continue;

            if (hit.collider.GetComponentInParent<EnemyFollowAttack>() != null) continue;

            string objName = hit.collider.gameObject.name.ToLower();

            if (objName.Contains("tree") || objName.Contains("wall") || objName.Contains("barrier") || objName.Contains("brick") || objName.Contains("cube") || objName.Contains("building"))

            {

                if (hit.collider.bounds.size.x > 300f && hit.collider.bounds.size.z > 300f) continue;

                return true;

            }

        }

        return false;

    }



    void ResetFeet()

    {

        if (leftFoot != null) leftFoot.localPosition = Vector3.Lerp(leftFoot.localPosition, leftFootStartLocalPos, Time.deltaTime * 10f);

        if (rightFoot != null) rightFoot.localPosition = Vector3.Lerp(rightFoot.localPosition, rightFootStartLocalPos, Time.deltaTime * 10f);

    }

}