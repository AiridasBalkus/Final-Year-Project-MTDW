using UnityEngine;

// Starts the boss fight when the player is inside this box (position check, not a trigger).
public class ArenaEntry : MonoBehaviour
{
    public Transform player;
    public BossFight fight;
    public Vector3 size = new Vector3(24f, 4f, 4f); // metres, centred on this transform

    void Update()
    {
        if (!fight.CanStart || !Contains(player.position)) return;
        Debug.Log("[Level] entered the boss arena");
        fight.Begin();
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
