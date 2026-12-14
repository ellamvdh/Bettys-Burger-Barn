using UnityEngine;

public class Seat : MonoBehaviour
{
    public Transform sitPoint;
    public Renderer seatRenderer;
    public Color reservedColor = Color.yellow;
    public GameObject dirtyVisual; // dirty plate, crumbs, etc. for this spot

    GameObject occupant;
    Color normalColor;
    bool seated;
    bool isDirty;

    // a dirty seat can't be given out until it's cleaned
    public bool IsTaken
    {
        get { return occupant != null || isDirty; }
    }

    public bool IsDirty
    {
        get { return isDirty; }
    }

    void Awake()
    {
        // no sit point assigned, just use the seat itself
        if (sitPoint == null) sitPoint = transform;

        normalColor = seatRenderer.material.color;
        dirtyVisual.SetActive(false);
    }

    public bool TryReserve(GameObject npc)
    {
        if (IsTaken) return false;

        occupant = npc;
        seatRenderer.material.color = reservedColor;
        return true;
    }

    // the player (server) calls this to seat the waiting NPC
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

    public void MakeDirty()
    {
        isDirty = true;
        dirtyVisual.SetActive(true);
    }

    // the player (server) calls this to clean the spot
    public void Clean()
    {
        if (!isDirty) return;

        isDirty = false;
        dirtyVisual.SetActive(false);
    }

    void OnDrawGizmos()
    {
        Vector3 pos = transform.position;
        if (sitPoint != null) pos = sitPoint.position;

        Gizmos.color = IsTaken ? Color.red : Color.green;
        Gizmos.DrawWireSphere(pos + Vector3.up * 0.5f, 0.25f);
    }
}
