using System.Collections.Generic;
using UnityEngine;

public class SeatManager : MonoBehaviour
{
    public static SeatManager Instance;

    public List<Seat> seats = new List<Seat>();

    void Awake()
    {
        Instance = this;
        // if the list is empty, grab every seat in the scene
        if (seats.Count == 0)
        {
            seats.AddRange(FindObjectsByType<Seat>(FindObjectsSortMode.None));
        }
    }

    public Seat ReserveRandomSeat(GameObject npc)
    {
        List<Seat> freeSeats = new List<Seat>();

        foreach (Seat seat in seats)
        {
            if (!seat.IsTaken)
            {
                freeSeats.Add(seat);
            }
        }

        if (freeSeats.Count == 0) return null;

        Seat chosen = freeSeats[Random.Range(0, freeSeats.Count)];
        chosen.TryReserve(npc);
        return chosen;
    }

    public void ReleaseSeat(Seat seat, GameObject npc)
    {
        if (seat != null) seat.Release(npc);
    }
}
