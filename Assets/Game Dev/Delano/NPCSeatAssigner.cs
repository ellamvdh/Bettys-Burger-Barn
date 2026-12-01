using UnityEngine;
using UnityEngine.Events;


public class NPCSeatAssigner : MonoBehaviour
{

    public static NPCSeatAssigner Instance;
    public UnityEvent onSeatAssigned;
    public UnityEvent onNoSeatAvailable;
    public UnityEvent onSeated;

    Seat currentSeat;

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
        {
            transform.SetPositionAndRotation(currentSeat.sitPoint.position, currentSeat.sitPoint.rotation);
        }

        return true;
    }

    public void LeaveSeat()
    {
        if (currentSeat == null) return;

        SeatManager.Instance.ReleaseSeat(currentSeat, gameObject);
        currentSeat = null;
    }

    private void OnDestroy()
    {
        if (currentSeat != null && SeatManager.Instance != null)
        {
            SeatManager.Instance.ReleaseSeat(currentSeat, gameObject);
        }
    }
}
