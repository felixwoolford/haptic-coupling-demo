using UnityEngine;

/// Moves the anchor for Player B's cursor as a function of Player A's movement

public class ProdMove: MonoBehaviour
{

    public GameObject Collider = null;
    public float Offset;

    void Start()
    {
    }

    void FixedUpdate()
    {
        var pos = new Vector3(Collider.transform.position.x, Collider.transform.position.y, Collider.transform.position.z);
        pos.x = pos.x + Offset;
        gameObject.transform.SetPositionAndRotation(pos, gameObject.transform.rotation);
    }

}
