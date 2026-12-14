using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer_Behaviour : MonoBehaviour
{
    private Transform SitPlace;

    private bool customer_Seated;

    private bool ready_To_Give_Order;

    private NPCSeatAssigner npcSeatAssigner;

    [Header("Order System")]

    [SerializeField] private List<Orders> set_Of_Orders;

    [SerializeField] private bool waitingForFood;
    public bool WaitingForFood => waitingForFood;


    private enum chosen_Food_Order
    {
        Burger
    }

    private chosen_Food_Order food;

    [SerializeField] public List<string> chosen_Ingredients;
    [SerializeField] public Orders chosen_Order;

    //When picking a table, the customer should get the component Table_Size from that object to choose its seat
    [SerializeField] private Table_Size table_Size;


    //The Customer sits down at chosen table
    public void Sit_Action()
    {
        //table_Size.Chose_Seat(gameObject);
        Customer_Manager.Instance.Customer_Respawn();
        StartCoroutine(Choose_Order());
    }

    private void Start()
    {
        //table_Size = FindAnyObjectByType<Table_Size>();
        //Sit_Action();
        //Give_Order();

        npcSeatAssigner = gameObject.GetComponent<NPCSeatAssigner>();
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

        //ready_To_Give_Order = true;
        Give_Order();

        yield return null;
    }

    public void Give_Order()
    {
        //int amount_Of_Orders = Enum.GetValues<chosen_Food_Order>().Length;

        int amount_Of_Orders = System.Enum.GetValues(typeof(chosen_Food_Order)).Length;

        int chosen_Order = Random.Range(0, amount_Of_Orders);

        food = (chosen_Food_Order)chosen_Order;

        if(food == chosen_Food_Order.Burger)
        {
            BurgerOrder();
            Customer_Manager.Instance.SetOrderOnWall(Customer_Manager.Instance.UI_Order_Sets[0]);
        }

        waitingForFood = true;

        //int order_Fries = Random.Range(0, 2);

        //if(order_Fries == 0)
        //{
        //    chosen_Ingredients.Add("Fries");
        //}
    }

     public bool Check_Order(Food_Holder_List holder)
    {
        List<string> remaining = new List<string>(chosen_Ingredients);

        if (holder.ingredients.Count != remaining.Count)
            return false;

        foreach (GameObject item in holder.ingredients)
        {
            if (!remaining.Remove(item.tag))
                return false;
        }

        // Everything matched and nothing is left over
        return remaining.Count == 0;
    }

        public void Receive_Food(Food_Holder_List holder)
    {
        if (!waitingForFood) return;
        waitingForFood = false;

        if (Check_Order(holder))
        {
            StartCoroutine(IsEating());
        }
        else
        {
            //Fail function
            Leave();
            Debug.Log("Wrong Order");
        }
    }

    private void BurgerOrder()
    {
        for (int i = 0; i < set_Of_Orders.Count; i++)
        {
            if (set_Of_Orders[i].name == "BurgerIngredients")
            {
                for (int j = 0; j < set_Of_Orders[i].order_Ingredients.Count; j++)
                {
                    chosen_Ingredients.Add(set_Of_Orders[i].order_Ingredients[j]);
                }

                chosen_Order = set_Of_Orders[i];
            }
        }
    }

    private void Leave()
{
    npcSeatAssigner.LeaveSeat();
    Destroy(gameObject);
}

    private IEnumerator IsEating()
    {
        float eating_duration = Random.Range(5, 10);

        while(eating_duration > 0)
        {
            eating_duration -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
            Debug.Log("Eating");
        }

        Leave();
    }
}
