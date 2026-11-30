using UnityEngine;

public class Customer_Behaviour : MonoBehaviour
{
    private Transform SitPlace;

    private bool customer_Seated;

    //When picking a table, the customer should get the component Table_Size from that object to choose its seat
    [SerializeField] private Table_Size table_Size;

    //The Customer sits down at chosen table
    public void Sit_Action()
    {
        table_Size.ChoseSeat(gameObject);
    }

    private void Start()
    {
        //table_Size = FindAnyObjectByType<Table_Size>();
        //Sit_Action();
    }
}
