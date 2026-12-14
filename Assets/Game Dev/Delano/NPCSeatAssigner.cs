using UnityEngine;
using UnityEngine.Events;

public class NPCSeatAssigner : MonoBehaviour
{
    public UnityEvent onSeatAssigned;
    public UnityEvent onNoSeatAvailable;
    public UnityEvent onSeated;
    public UnityEvent onLeft;

    Seat currentSeat;

    // call this from your player interaction, only reserves the seat
    public bool AssignRandomSeat()
    {
        if (currentSeat != null) return false;

        currentSeat = SeatManager.Instance.ReserveRandomSeat(gameObject);

        if (currentSeat == null)
        {
            onNoSeatAvailable.Invoke();
            return false;
        }

        onSeatAssigned.Invoke();
        return true;
    }

    // the seat calls this once the player has interacted with it
    public void SitDown()
    {
        transform.position = currentSeat.sitPoint.position;
        transform.rotation = currentSeat.sitPoint.rotation;

        onSeated.Invoke();
    }

    // call this when the customer is done eating
    public void FinishAndLeave()
    {
        if (currentSeat == null) return;

        currentSeat.MakeDirty();

        LeaveSeat();
        onLeft.Invoke();
    }

    public void LeaveSeat()
    {
        if (currentSeat == null) return;

        SeatManager.Instance.ReleaseSeat(currentSeat, gameObject);
        currentSeat = null;
    }

    void OnDestroy()
    {
        if (currentSeat != null && SeatManager.Instance != null)
        {
            SeatManager.Instance.ReleaseSeat(currentSeat, gameObject);
        }
    }
}
