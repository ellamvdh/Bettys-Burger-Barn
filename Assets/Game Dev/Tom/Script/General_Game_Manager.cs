using UnityEngine;

public class General_Game_Manager : MonoBehaviour
{
    public static General_Game_Manager Instance;

    public GameObject current_Food_Holder;

    public GameObject Board;
    public int score = 0;
    public int AngryCustomers = 0;

    private void Awake()
    {
        if(Instance == null && Instance != this)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }
    }


    private void Update()
    {

        //if too many angry customers
        if(AngryCustomers == 3)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }

}
