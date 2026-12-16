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

    [SerializeField] private GameObject customer_UI_Order;

    private enum chosen_Food_Order
    {
        Burger /*,
        Burger_Fries*/
    }

    private chosen_Food_Order food;

    [SerializeField] public List<string> chosen_Ingredients;
    [SerializeField] public Orders chosen_Order;


    [SerializeField] private Table_Size table_Size;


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

        switch (food)
        {
            case chosen_Food_Order.Burger:
                Burger_Order();
                Customer_Manager.Instance.SetOrderOnWall(Customer_Manager.Instance.UI_Order_Sets[0]);
                customer_UI_Order = Customer_Manager.Instance.current_UI_Order;
                break;

            //case chosen_Food_Order.Burger_Fries:
            //    Burger_Fries_Order();
            //    break;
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

        return remaining.Count == 0;
    }

        public void Receive_Food(Food_Holder_List holder)
    {
        if (!waitingForFood) return;
        waitingForFood = false;

        if (Check_Order(holder))
        {
            //General_Game_Manager.Instance.score += 5;
            General_Game_Manager.Instance.HappyCustomers++;
            StartCoroutine(IsEating());
        }
        else
        {
            //Fail function
            //General_Game_Manager.Instance.score -= 3;
            Leave();
            Debug.Log("Wrong Order");
            General_Game_Manager.Instance.AngryCustomers++;
        }
    }

    // Debug: rzight-click the component header in Play mode and pick this to skip the chef
    [ContextMenu("Debug: Give Correct Food")]
    private void Debug_Give_Food()
    {
        if (!waitingForFood)
        {
            Debug.Log("Customer isn't waiting for food yet");
            return;
        }

        waitingForFood = false;
        StartCoroutine(IsEating());
    }

    private void Burger_Order()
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

    private void Burger_Fries_Order()
    {
        for (int i = 0; i < set_Of_Orders.Count; i++)
        {
            if (set_Of_Orders[i].name == "Burger&FriesIngredients")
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

        Destroy(customer_UI_Order);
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

        // done eating, leave the seat dirty for the server to clean
        npcSeatAssigner.FinishAndLeave();

        Destroy(customer_UI_Order);
        Destroy(gameObject);
    }
}
