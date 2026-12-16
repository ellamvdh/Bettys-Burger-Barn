using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer_Manager : MonoBehaviour
{
    public static Customer_Manager Instance;

    [Header("Customer Stats")]
    [SerializeField] private GameObject Customer;

    //The position of where the Customer Spawns in
    [SerializeField] private Transform customer_Spawn_Point;

    [SerializeField] private List<GameObject> total_Amount_Customers;

    [SerializeField] private List<GameObject> total_Amount_Of_Orders;

    [SerializeField] public List<GameObject> UI_Order_Sets;

    //Check if a Customer is in line
    private bool customer_In_Line;

    public GameObject current_UI_Order;

    [SerializeField] private GameObject order_Wall;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        else
        {
            Instance = this;
        }
    }
    private void Start()
    {
        Customer_Respawn();
    }

    //Function to use when there is no Customer waiting in line
    public void Customer_Respawn()
    {
        customer_In_Line = false;

        if(total_Amount_Customers.Count < 10)
        {
            StartCoroutine(Customer_Spawn_Countdown());
        }
    }

    private IEnumerator Customer_Spawn_Countdown()
    {
        //If there is no Customer in line, a cooldown will play for the next Customer to appear
        if (!customer_In_Line)
        {
            float spawnCooldown = Random.Range(1, 5);

            while (spawnCooldown > 0)
            {
                spawnCooldown -= Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        customer_In_Line = true;

        GameObject new_Customer = Instantiate(Customer, customer_Spawn_Point);
        total_Amount_Customers.Add(new_Customer);
        new_Customer.transform.SetParent(null);

        yield return null;
    }

    public void SetOrderOnWall(GameObject ui_Order)
    {
        current_UI_Order = Instantiate(ui_Order, order_Wall.transform);
    }
}
