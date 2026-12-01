using System.Collections.Generic;
using UnityEngine;

public class Table_Size : MonoBehaviour
{
    [SerializeField] private List<GameObject> Seats;

    public void Chose_Seat(GameObject Customer)
    {
        //Check the amount of seats the table has
        int Seat = Random.Range(0, Seats.Count);

        //Put the Customer in one of the seats
        Customer.transform.position = new Vector3(Seats[Seat].transform.position.x, Seats[Seat].transform.position.y + 1, Seats[Seat].transform.position.z);
        Customer.transform.rotation = Seats[Seat].transform.rotation;
    }
}
