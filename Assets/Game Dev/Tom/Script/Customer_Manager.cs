using System.Collections;
using UnityEngine;

public class Customer_Manager : MonoBehaviour
{
    [Header("Customer Stats")]
    [SerializeField] private GameObject Customer;

    //The position of where the Customer Spawns in
    [SerializeField] private Transform customer_Spawn_Point;

    //Check if a Customer is in line
    private bool customer_In_Line;

    private void Start()
    {
        //customer_Respawn();
    }

    //Function to use when there is no Customer waiting in line
    public void customer_Respawn()
    {
        customer_In_Line = false;
        StartCoroutine(customer_Spawn_Countdown());
    }

    private IEnumerator customer_Spawn_Countdown()
    {
        if (!customer_In_Line)
        {
            float spawnCooldown = Random.Range(10, 20);

            while (spawnCooldown > 0)
            {
                spawnCooldown -= Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        customer_In_Line = true;

        GameObject new_Customer = Instantiate(Customer, customer_Spawn_Point);
        new_Customer.transform.SetParent(null);

        yield return null;
    }
}
