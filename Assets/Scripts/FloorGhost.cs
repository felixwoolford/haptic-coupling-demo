using UnityEngine;

public class FloorGhost: MonoBehaviour
{

    public GameObject Collider = null;
    public GameObject Floor = null;
    public GameObject Pointer = null;

    void Start()
    {
    }

    void FixedUpdate()
    {
        if (Collider.GetComponent<GhostEnabler>().ghostsEnabled)
        {
            var offset = Floor.transform.position.y - Pointer.transform.position.y;
            var pos = Collider.transform.position;
            pos.y = pos.y + offset;
            gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);

            if ( Pointer.transform.position.y < Floor.transform.position.y  
                                                + Floor.GetComponent<Renderer>().bounds.size.y / 2.0f
                                                + Pointer.GetComponent<Renderer>().bounds.size.y / 4.0f) 
            {
                gameObject.GetComponent<Collider>().enabled = false;
            }
            else if ( !gameObject.GetComponent<Collider>().enabled) 
            {
                gameObject.GetComponent<Collider>().enabled = true;
            }
        }
        else if ( gameObject.GetComponent<Collider>().enabled)
        {
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }

}
