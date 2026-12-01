using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer_Behaviour : MonoBehaviour
{
    private Transform SitPlace;

    private bool customer_Seated;

    private bool ready_To_Give_Order;

    private enum chosen_Food_Order
    {
        Burger
    }

    private chosen_Food_Order food;

    private List<string> chosen_Ingredients;

    [SerializeField] private List<string> burger_Ingredients;

    //When picking a table, the customer should get the component Table_Size from that object to choose its seat
    [SerializeField] private Table_Size table_Size;


    //The Customer sits down at chosen table
    public void Sit_Action()
    {
        table_Size.Chose_Seat(gameObject);
        StartCoroutine(Choose_Order());
    }

    private void Start()
    {
        //table_Size = FindAnyObjectByType<Table_Size>();
        //Sit_Action();
    }

    private IEnumerator Choose_Order()
    {
        float pick_Order_Duration = Random.Range(5, 10);

        //Wait for Customer to choose its order
        while(pick_Order_Duration > 0)
        {
            pick_Order_Duration -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        ready_To_Give_Order = true;

        yield return null;
    }

    public void Give_Order()
    {
        food = chosen_Food_Order.Burger;
        Debug.Log("Test");
    }
}
