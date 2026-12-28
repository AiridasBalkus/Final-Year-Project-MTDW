using UnityEngine;

public static class VectorExtensions
{
    // drops the height, for distances and directions along the ground
    public static Vector3 Flat(this Vector3 v)
    {
        v.y = 0f;
        return v;
    }
}
