using UnityEngine;

// Box just inside the boss arena: walking in shows the end-of-demo screen (placeholder until the boss exists).
// A position check rather than a physics trigger, so it fires the same frame the player is inside.
public class ArenaEntry : MonoBehaviour
{
    public Transform player;
    public EndOfDemoScreen endOfDemo;
    public Vector3 size = new Vector3(24f, 4f, 4f); // metres, centred on this transform

    bool triggered;

    void Update()
    {
        if (triggered || !Contains(player.position)) return;
        triggered = true;
        Debug.Log("[Level] entered the boss arena");
        endOfDemo.Show();
    }

    bool Contains(Vector3 point)
    {
        Vector3 local = transform.InverseTransformPoint(point);
        return Mathf.Abs(local.x) <= size.x / 2f && Mathf.Abs(local.y) <= size.y / 2f && Mathf.Abs(local.z) <= size.z / 2f;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.7f, 0.1f, 0.1f, 0.5f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, size);
    }
}
