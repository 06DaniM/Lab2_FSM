using UnityEngine;

public static class ThiefUtils
{
    public static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    public static bool PoliceIsAway(GameObject police, GameObject treasure, float awayDistance)
        => police != null && treasure != null && FlatDistance(police.transform.position, treasure.transform.position) > awayDistance;

    public static bool PoliceIsNear(GameObject police, GameObject treasure, float returnDistance)
        => police != null && treasure != null && FlatDistance(police.transform.position, treasure.transform.position) < returnDistance;
}