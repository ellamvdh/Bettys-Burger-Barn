using System.Collections.Generic;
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
    public int MaxAngryCustomers = 3;
    public int AmountOfCutsomers = 10;
    public int HappyCustomers = 0;
    [SerializeField] private TextMeshProUGUI TimerText;

    public float DayTime = 600;
    [SerializeField] private float timer;

    [SerializeField] Transform AngryTransform;
    [SerializeField] GameObject AngryPrefab;
    [SerializeField] List<GameObject> AngryPeople;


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

    private void Start()
    {
        int Xpos = 0;
        for(int i = 0; i < MaxAngryCustomers; i++)
        {
            GameObject Ui =Instantiate(AngryPrefab, AngryTransform);
            AngryPeople.Add(Ui);
            Ui.transform.position = new Vector3((float)Xpos + 50f, +50f, Ui.transform.position.z);

            Xpos += 100;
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
        if (AngryCustomers == MaxAngryCustomers)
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
