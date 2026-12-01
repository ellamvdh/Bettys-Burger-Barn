using UnityEngine;

public class Seat : MonoBehaviour
{
    public Transform sitPoint;
    GameObject occupant;

    public bool IsTaken
    {
        get { return occupant != null; }
    }

    void Awake()
    {
        if (sitPoint == null) sitPoint = transform;
    }

    public bool TryReserve(GameObject npc)
    {
        if (occupant != null) return false;

        occupant = npc;
        return true;
    }

    public void Release(GameObject npc)
    {
        if (occupant == npc) occupant = null;
    }
}
