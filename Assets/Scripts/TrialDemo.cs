using UnityEngine;
using System.Diagnostics;

/// Manages start position guides and initializes simulation.

public class TrialDemo : MonoBehaviour
{
    public GameObject P1Collider;
    public GameObject P2Collider;
    public GameObject P1Anchor;
    public GameObject P2Anchor;

    public GameObject StartSphere1;
    public GameObject StartSphere2;

    public GameObject Button1;
    public GameObject Button2;
    ButtonControl BC1;
    ButtonControl BC2;
    public GameObject Floor;

    public HapticPlugin HP1;
    public HapticPlugin HP2;

    private float timer;

    private bool trialActive = false;

    float T_SPRING = 0.012f;

    float StartMagnetD1;
    float StartMagnetD2;

    private Stopwatch stopwatch1 = new Stopwatch();

    private GUIStyle _style;

    double startDelay = 0.5;
    bool tryingToStart = false;


    public KeyCode emergencyAbort = KeyCode.Q;

    void Start()
    {
        StartSphere1.SetActive(true);
        StartSphere2.SetActive(true);
        StartSphere1.GetComponent<MeshRenderer>().enabled = true;
        StartSphere2.GetComponent<MeshRenderer>().enabled = true;

        HP1.SpringGMag = 0.0f;
        HP1.SpringAnchorObj = StartSphere1;
        HP2.SpringGMag = 0.0f;
        HP2.SpringAnchorObj = StartSphere2;

        BC1 = Button1.GetComponentInChildren<ButtonControl>();
        BC2 = Button2.GetComponentInChildren<ButtonControl>();

        BC1.Reset();
        BC2.Reset();
        Button1.SetActive(false);
        Button2.SetActive(false);
        Floor.SetActive(false);
    }

    void Update()
    {

        if (Input.GetKeyDown(emergencyAbort)) StopGame();

        if (!checkStartCondition())
        {
            UpdateSetupSprings();
        }

    }

    void OnGUI()
    {
        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                normal = { textColor = Color.white }
            };
        }

        GUI.Label(new Rect(10, 10, 800, 60), 
                  $"Place both cursors inside the purple spheres to begin. \nQ to quit.", 
                  _style);
    }


    void UpdateSetupSprings()
    {
        var p1 = P1Collider.transform.position;
        var p2 = P2Collider.transform.position;

        var s1p = StartSphere1.transform.position;
        var s1s = StartSphere1.GetComponent<Renderer>().bounds.size / 2;
        var s2p = StartSphere2.transform.position;
        var s2s = StartSphere2.GetComponent<Renderer>().bounds.size / 2;

        var d = (p1 - s1p).magnitude;
        if (StartMagnetD1 == 0.0f)
        {
            StartMagnetD1 = Mathf.Min(d, s1s.x * 4);
        }
        HP1.SpringGMag = Mathf.Min(T_SPRING * 5f,
                                   T_SPRING * 5f * Mathf.Max(0, (StartMagnetD1 - d) / StartMagnetD1));

        d = (p2 - s2p).magnitude;
        if (StartMagnetD2 == 0.0f)
        {
            StartMagnetD2 = Mathf.Min(d, s2s.x * 4);
        }
        HP2.SpringGMag = Mathf.Min(T_SPRING * 5f,
                                   T_SPRING * 5f * Mathf.Max(0, (StartMagnetD2 - d) / StartMagnetD2));
    }

    bool checkStartCondition()
    {
        if (trialActive)
        {
            return true;
        }

        var p1 = P1Collider.transform.position;
        var p2 = P2Collider.transform.position;

        var s1p = StartSphere1.transform.position;
        var s1s = StartSphere1.GetComponent<Renderer>().bounds.size / 2;
        var s2p = StartSphere2.transform.position;
        var s2s = StartSphere2.GetComponent<Renderer>().bounds.size / 2;

        if (
            (s1p.x - s1s.x) <= p1.x && p1.x <= (s1p.x + s1s.x) &&
            (s2p.x - s2s.x) <= p2.x && p2.x <= (s2p.x + s2s.x) &&
            (s1p.y - s1s.y) <= p1.y && p1.y <= (s1p.y + s1s.y) &&
            (s2p.y - s2s.y) <= p2.y && p2.y <= (s2p.y + s2s.y) &&
            (s1p.z - s1s.z) <= p1.z && p1.z <= (s1p.z + s1s.z) &&
            (s2p.z - s2s.z) <= p2.z && p2.z <= (s2p.z + s2s.z) 
            )
        {
            if (tryingToStart && stopwatch1.Elapsed.TotalSeconds >= startDelay)
            {
                BeginTrial();
            }
            else if (!tryingToStart)
            {
                tryingToStart = true;
                stopwatch1.Restart();
            }
        }
        else if (tryingToStart)
        {
            tryingToStart = false;
            stopwatch1.Stop();
            stopwatch1.Reset();
        }
        return trialActive;
    }

    void BeginTrial()
    {
        trialActive = true;
        stopwatch1.Stop();
        stopwatch1.Reset();
        Button1.SetActive(true);
        Button2.SetActive(true);
        Floor.SetActive(true);

        P1Collider.GetComponentInChildren<HapticMarkerMove>().SwitchTarget(true);
        P2Collider.GetComponentInChildren<HapticMarkerMove>().SwitchTarget(true);

        HP1.SpringGMag = T_SPRING;
        HP1.SpringAnchorObj = P1Anchor;
        HP2.SpringGMag = T_SPRING;
        HP2.SpringAnchorObj = P2Anchor;

        StartSphere1.SetActive(false);
        StartSphere2.SetActive(false);

    }

    public void StopGame()
    {
        #if UNITY_EDITOR
        // Stops Play Mode in the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false; 
        #else
        // Closes the built application
        Application.Quit(); 
        #endif
    }

    

}

    
