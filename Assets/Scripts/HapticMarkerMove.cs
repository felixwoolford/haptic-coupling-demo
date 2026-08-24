using UnityEngine;

/// Shifts the visualization of the cursor between the individual cursor and the shared cursor.

public class HapticMarkerMove: MonoBehaviour
{

    public GameObject PlayerCollider = null;
    
    public GameObject JointCollider = null;
    
    public GameObject targetCollider;

    public float MaxSpeed;

    private bool transitioning = false;

    Vector3 mtDisplacement;
    Vector3 moveNowTarget;

    void Start()
    {
    }

    void Update()
    {
        
        if (transitioning)
        {
            mtDisplacement = targetCollider.transform.position - gameObject.transform.position;
            moveNowTarget = mtDisplacement.normalized * MaxSpeed;
            gameObject.transform.position += moveNowTarget;

            if (mtDisplacement.magnitude < MaxSpeed)
            {
                transitioning = false;
            }
        }
        else
        {
            gameObject.transform.position = targetCollider.transform.position;
        }
    }

    public void SwitchTarget(bool toJoint)
    {
        targetCollider = (toJoint) ? JointCollider : PlayerCollider;
        transitioning = true;
    }
}
