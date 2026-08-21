using UnityEngine;
using System.Diagnostics;

/// Manages force outputs and animation of the button-press simulation.


public class ButtonControl: MonoBehaviour
{

    public GameObject Pointer;
    public GameObject FixedPoint;
    public GameObject ClickPoint;
    public GameObject FloorPoint;

    public GameObject Haptic1;
    public GameObject Haptic2;

    private float pointerContact;
    private float contactSurface;
    private float MaxSurface;
    private float ClickSurface;
    private float FloorSurface;
    private float PushDistance;

    private float PointerOffset;
    private float csOffset;
    private float RadiusSq;

    private HapticPlugin hp1;
    private HapticPlugin hp2;

    private Vector3 UpDir = new Vector3(0.0f, 1.0f, 0.0f);

    private Vector3 OptimalTarget;

    float ButtonForce = 0.5f;
    //float ButtonForce = 0.16f;
    float MaxV = 0.01f;
    float MaxDownV = 0.002f;

    bool underControl = false;
    bool clicked = false;

    private float distSq;

    private int PlayerNumber = -1;

    private bool resetting = false;

    private bool forcedLowering = false;

    public float delay = 0.8f;

    private Stopwatch stopwatch1 = new Stopwatch();
    float fullDelay = 1;
    bool triggered1 = false;

    void Start()
    {
        csOffset = gameObject.GetComponent<Renderer>().bounds.size.y / 2.0f ;
        RadiusSq = Mathf.Pow(gameObject.GetComponent<Renderer>().bounds.size.x / 2.0f, 2.0f);
        PointerOffset = Pointer.GetComponent<Renderer>().bounds.size.y / 2.0f ;
        MaxSurface = FixedPoint.transform.position.y + csOffset;
        ClickSurface = ClickPoint.transform.position.y + csOffset;
        FloorSurface = FloorPoint.transform.position.y + FloorPoint.GetComponent<Renderer>().bounds.size.y / 2.0f;
        PushDistance = (MaxSurface - ClickSurface) / 6.0f;
        OptimalTarget = ClickPoint.transform.position;
        OptimalTarget.y = ClickSurface + PointerOffset;

        hp1 = Haptic1.GetComponent<HapticPlugin>();
        hp1.ConstForceGDir = UpDir;

        hp2 = Haptic2.GetComponent<HapticPlugin>();
        hp2.ConstForceGDir = UpDir;
    }

    public void Reset(){
        stopwatch1.Stop();
        stopwatch1.Reset();
        clicked = false;
        resetting = true;
        gameObject.transform.SetPositionAndRotation(FixedPoint.transform.position, 
                                                    gameObject.transform.rotation);
    }

    void Update()
    {
        if (GetClicked())
        {
            if (!stopwatch1.IsRunning)
            {
                stopwatch1.Restart();
                triggered1 = false;
            }
            var waiting = WaitAndTrigger(stopwatch1.Elapsed.TotalSeconds, delay, ref triggered1);
            if (!waiting)
            {
                Reset();
            }
        }
    }

    void FixedUpdate()
    {
        pointerContact = Pointer.transform.position.y - PointerOffset;
        contactSurface = gameObject.transform.position.y + csOffset;

        Vector2 pPos = new Vector2(Pointer.transform.position.x, Pointer.transform.position.z);
        Vector2 bPos = new Vector2(gameObject.transform.position.x, gameObject.transform.position.z);

        distSq = (pPos - bPos).SqrMagnitude();

        var contact = pointerContact - contactSurface;

        if (forcedLowering)
        {
            var pos = new Vector3(gameObject.transform.position.x, 
                                  gameObject.transform.position.y, 
                                  gameObject.transform.position.z);
            pos.y = pos.y - MaxDownV;
            gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
            if (clicked)
            {
                forcedLowering = false;
            }
        }

        if ( (forcedLowering || underControl) && contactSurface <= ClickSurface && !clicked && !resetting ) 
        {
            clicked = true;
            DisableForce();
        }

        if (resetting && (distSq > RadiusSq || pointerContact > MaxSurface))
        {
            resetting = false;
        }

        if ( (( !clicked && pointerContact < MaxSurface ) 
                || ( clicked && pointerContact < ClickSurface )) 
             && distSq <= RadiusSq 
           )
        {
            underControl = true;

            if ( pointerContact < contactSurface && !clicked)
            {
                ApplyForce(MaxSurface - pointerContact);
            }
            var pos = new Vector3(gameObject.transform.position.x, 
                                  gameObject.transform.position.y, 
                                  gameObject.transform.position.z);
            if ( pointerContact >= FloorSurface)
            {
                pos.y = pos.y + contact;
            } 
            else 
            {
                ReleaseControl();
                var offset = FloorPoint.GetComponent<Renderer>().bounds.size.y / 2.0f;
                pos.y = FloorPoint.transform.position.y - (csOffset - offset) + 0.0001f;
            }
            gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
        }
        else if (!forcedLowering)
        {
            ReleaseControl();

            var pos = new Vector3(gameObject.transform.position.x, 
                                  gameObject.transform.position.y, 
                                  gameObject.transform.position.z);
            if ( clicked ) 
            {
                pos.y = Mathf.Min(ClickPoint.transform.position.y, pos.y + MaxV);
            } 
            else 
            {
                pos.y = Mathf.Min(FixedPoint.transform.position.y, pos.y + MaxV);
            }
            gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
        }

    }

    void ReleaseControl()
    {
        if (underControl) 
        {
            underControl = false;
            DisableForce();
        }
    }

    void ApplyForce(float displacement)  
    {
        if (forcedLowering)
        {
            return;
        }

        float d = Mathf.Min(1.0f, displacement / PushDistance);
        if (PlayerNumber != 2)
        {
            hp1.ConstForceGMag = ButtonForce * d;
            hp1.EnableConstantForce();
        }

        if (PlayerNumber != 1)
        {
            hp2.ConstForceGMag = ButtonForce * d;
            hp2.EnableConstantForce();
        }

    }

    void DisableForce()
    {
        if (PlayerNumber != 2)
        {
            hp1.DisableContantForce();
        }
        if (PlayerNumber != 1)
        {
            hp2.DisableContantForce();
        }
    }

    public bool GetUnderControl() 
    {
        return underControl;
    }

    public bool GetClicked()
    {
        return clicked;
    }

    public void SetPlayerNumber(int n)
    {
        PlayerNumber = n;
    }

    public bool InsideRadius(){
        return distSq <= RadiusSq;
    }

    public Vector3 GetOptimalTarget()
    {
        return  OptimalTarget;   
    }


    public void SetForcedLowering(bool set)
    {
        forcedLowering = set;
    }

    bool WaitAndTrigger(double waited, float delay, ref bool triggered)
    {
        if (waited >= delay && !triggered)
        {
            triggered = true;
        }
        if (waited >= delay + fullDelay)
        {
            return false;
        }
        else 
        {
            return true;
        }
    }

}
