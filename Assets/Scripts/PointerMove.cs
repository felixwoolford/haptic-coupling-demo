using UnityEngine;

/// Places a shared cursor at the mean point between the individual cursors.

public class PointerMove: MonoBehaviour
{

    public GameObject Collider1 = null;
    public GameObject Collider2 = null;

    void Start()
    {
    }

    void FixedUpdate()
    {
        var pos = (Collider1.transform.position + Collider2.transform.position) / 2.0f;
        gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
    }

}
