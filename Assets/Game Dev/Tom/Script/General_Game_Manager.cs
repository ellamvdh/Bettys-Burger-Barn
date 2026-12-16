using System.Threading;
using TMPro;
using UnityEngine;

public class General_Game_Manager : MonoBehaviour
{
    public static General_Game_Manager Instance;

    public GameObject current_Food_Holder;

    public GameObject Board;
    public int score = 0;
    public int AngryCustomers = 0;
    public int AmountOfCutsomers = 10;
    public int HappyCustomers = 0;
    [SerializeField] private TextMeshProUGUI TimerText;

    public float DayTime = 600;
    [SerializeField] private float timer;
    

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
        timer += Time.deltaTime;

       
        int resterend = Mathf.Max(0, Mathf.CeilToInt(DayTime - timer));

        int time1 = resterend / 60; // minuten
        int time2 = resterend % 60; // seconden

        TimerText.text = time1 + " : " + time2.ToString("00");
        //if too many angry customers
        if (AngryCustomers == 3)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
        //if all happy customers served
        if(HappyCustomers == AmountOfCutsomers)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
        //if the daytime is over
        if(timer > DayTime)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }

}
