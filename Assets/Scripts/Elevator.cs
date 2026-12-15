using UnityEngine;



public class Elevator : MonoBehaviour

{

    public static bool IsPlayerRiding = false;



    [Header("Elevator Settings")]

    public float liftHeight = 950f;

    public float liftSpeed = 120f;



    private Vector3 startPos;

    private Vector3 topPos;

    private bool goingUp = false;

    private bool reachedTop = false;



    private CharacterController rider;

    private Vector3 lastPosition;

    private BoxCollider boxCol;



    void Start()

    {

        IsPlayerRiding = false;

        startPos = transform.position;

        topPos = startPos + Vector3.up * liftHeight;

        lastPosition = transform.position;

        boxCol = GetComponent<BoxCollider>();

    }



    void FixedUpdate()

    {

        if (reachedTop)

        {

            IsPlayerRiding = false;

            return;

        }



        if (boxCol != null)

        {

            Vector3 center = boxCol.bounds.center + Vector3.up * (boxCol.bounds.extents.y + 4f);

            Vector3 halfExtents = new Vector3(boxCol.bounds.extents.x, 6f, boxCol.bounds.extents.z);

            Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation);



            CharacterController foundPlayer = null;

            foreach (Collider hit in hits)

            {

                CharacterController cc = hit.GetComponent<CharacterController>();

                if (cc != null) { foundPlayer = cc; break; }

            }



            if (foundPlayer != null)

            {

                rider = foundPlayer;

                if (!goingUp) goingUp = true;

            }

            else if (rider != null)

            {

                float dx = Mathf.Abs(rider.transform.position.x - boxCol.bounds.center.x);

                float dz = Mathf.Abs(rider.transform.position.z - boxCol.bounds.center.z);

                float dy = rider.transform.position.y - boxCol.bounds.max.y;

                if (dx > boxCol.bounds.extents.x + 2f || dz > boxCol.bounds.extents.z + 2f || dy > 25f || dy < -15f)

                    rider = null;

            }

        }



        IsPlayerRiding = (rider != null);



        if (goingUp)

        {

            transform.position = Vector3.MoveTowards(transform.position, topPos, liftSpeed * Time.fixedDeltaTime);

            if (Vector3.Distance(transform.position, topPos) < 0.05f)

            {

                transform.position = topPos;

                goingUp = false;

                reachedTop = true;

                IsPlayerRiding = false;

            }

        }



        Vector3 deltaMove = transform.position - lastPosition;

        if (rider != null && deltaMove != Vector3.zero)

            rider.Move(deltaMove);



        lastPosition = transform.position;

    }



    public void ResetElevator()

    {

        reachedTop = false;

        goingUp = false;

        rider = null;

        IsPlayerRiding = false;

        transform.position = startPos;

        lastPosition = startPos;

    }

}