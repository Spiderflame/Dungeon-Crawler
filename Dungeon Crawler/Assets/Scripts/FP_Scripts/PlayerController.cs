using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool skipMove = false;//Set to true for sprinting
    public float moveSpeed = 10f;
    public float rotationSpeed = 500f;

    Vector3 targetGridPos;//Next Position
    Vector3 currGridPos;//Current position
    Vector3 targetRotation;

    EncounterController EC;

    PlayerInput playerInput;

    public float interactRange = 1.2f;
    BaseObject nearbyHealObject;

    public int step = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currGridPos = Vector3Int.RoundToInt(transform.position);
        targetGridPos = currGridPos;
        step = 0;
        EC = FindFirstObjectByType<EncounterController>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    void Update()
    {
        CheckNearbyObjects();

        if (Input.GetKeyDown(KeyCode.H))
        {
            if (nearbyHealObject != null && playerInput != null)
            {
                nearbyHealObject.HealParty(playerInput.hList);
            }
        }
    }

    void CheckNearbyObjects()
    {
        nearbyHealObject = null;

        Collider[] hits = Physics.OverlapSphere(transform.position, interactRange);

        foreach (Collider hit in hits)
        {
            BaseObject obj = hit.GetComponentInParent<BaseObject>();

            if (obj != null && obj.canHeal)
            {
                nearbyHealObject = obj;
                break;
            }
        }
    }

    void MovePlayer()
    {
        if (!WallInTarget)
        {
            if (currGridPos != targetGridPos)
            {
               step = EC.randomEncounter(step);
               currGridPos = targetGridPos;
            }
            else
            {
                //Standing still
            }
        } else
        {
            targetGridPos = currGridPos;
            step--;
            //TODO: Bounce against wall or make sound
        }

        if((targetRotation.y > 270f) && (targetRotation.y < 361f)) {targetRotation.y = 0f;}
        if(targetRotation.y < 0f) {targetRotation.y = 270f;}

        if (skipMove)
        {
            transform.position = targetGridPos;
            transform.rotation = Quaternion.Euler(targetRotation);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetGridPos, Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(targetRotation), Time.deltaTime * rotationSpeed);
        }
    }

    bool WallInTarget
    {
        //Gets true or false based on if there is an object in front of the player and if that target is a wall
        get
        {
            Collider[] hits = Physics.OverlapSphere(targetGridPos, 0.2f);//finds objects within target position

            foreach (Collider hit in hits)
            {
                BaseObject obj = hit.GetComponentInParent<BaseObject>();

                if (obj != null && obj.wall)
                {
                    return true;
                }
            }
            
            return false;
        }
    }

    #region Player Move Functions
    public void RotateLeft() { if (AtRest) targetRotation -= Vector3.up * 90f; }
    public void RotateRight() { if (AtRest) targetRotation += Vector3.up * 90f; }
    public void MoveForward() { if (AtRest) targetGridPos += transform.forward; step++;}
    public void MoveBack() { if (AtRest) targetGridPos -= transform.forward; step++;}
    public void MoveLeft() { if (AtRest) targetGridPos -= transform.right; step++;}
    public void MoveRight() { if (AtRest) targetGridPos += transform.right; step++;}
    public void Run() {skipMove = true;}
    public void Slow() {skipMove = false;}
    #endregion

    //Checks if still moving or not
    bool AtRest {
        get{
            if((Vector3.Distance(transform.position, targetGridPos) < 0.05f) && (Vector3.Distance(transform.eulerAngles, targetRotation) < 0.05f)){
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    
}
