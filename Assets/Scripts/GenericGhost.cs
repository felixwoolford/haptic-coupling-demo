using UnityEngine;

/// Manages objects that map a collision with the shared cursor to a collision with the individual
/// cursor.

public class GenericGhost: MonoBehaviour
{

    public GameObject Collider = null;
    public GameObject SeenObject = null;
    public GameObject Pointer = null;

    void Start()
    {
    }

    void FixedUpdate()
    {
        if (Collider.GetComponent<GhostEnabler>().ghostsEnabled)
            {
            var offset = SeenObject.transform.position - Pointer.transform.position;
            var pos = Collider.transform.position + offset;
            gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
        }
        else if ( gameObject.GetComponent<MeshCollider>().enabled)
        {
            gameObject.GetComponent<MeshCollider>().enabled = false;
        }
    }

}
