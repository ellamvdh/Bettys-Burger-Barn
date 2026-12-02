using UnityEngine;

public class Seat : MonoBehaviour
{
    public Transform sitPoint;
    public Renderer seatRenderer;
    public Color reservedColor = Color.yellow;

    GameObject occupant;
    Color normalColor;
    bool seated;

    public bool IsTaken
    {
        get { return occupant != null; }
    }

    void Awake()
    {
        // no sit point assigned, just use the seat itself
        if (sitPoint == null) sitPoint = transform;

        normalColor = seatRenderer.material.color;
    }

    public bool TryReserve(GameObject npc)
    {
        if (occupant != null) return false;

        occupant = npc;
        seatRenderer.material.color = reservedColor;
        return true;
    }

    // the player (server) calls this when they interact with the seat
    public void ConfirmSeat()
    {
        if (occupant == null || seated) return;

        seated = true;
        seatRenderer.material.color = normalColor;
        occupant.GetComponent<NPCSeatAssigner>().SitDown();
    }

    public void Release(GameObject npc)
    {
        if (occupant != npc) return;

        occupant = null;
        seated = false;
        seatRenderer.material.color = normalColor;
    }

    void OnDrawGizmos()
    {
        Vector3 pos = transform.position;
        if (sitPoint != null) pos = sitPoint.position;

        Gizmos.color = IsTaken ? Color.red : Color.green;
        Gizmos.DrawWireSphere(pos + Vector3.up * 0.5f, 0.25f);
    }
}
