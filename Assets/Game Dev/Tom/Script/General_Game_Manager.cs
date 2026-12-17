using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class DayStats
{
    public int dayNumber;
    public int totalCustomers;
    public int happyCustomers;
    public int angryCustomers;

    public DayStats(int dayNumber = 0)
    {
        this.dayNumber = dayNumber;
    }

    public void Add(DayStats other)
    {
        totalCustomers += other.totalCustomers;
        happyCustomers += other.happyCustomers;
        angryCustomers += other.angryCustomers;
    }
}

public class General_Game_Manager : MonoBehaviour
{
    public static General_Game_Manager Instance;

    public GameObject current_Food_Holder;

    public GameObject Board;
    public int score = 0;

    [Header("Difficulty - Day 1 values")]
    [SerializeField] private int startCustomersNeeded = 10;
    [SerializeField] private float startDayTime = 600;
    public int MaxAngryCustomers = 3;
    [Header("Difficulty - change per day")]
    [SerializeField] private int extraCustomersPerDay = 2;
    [SerializeField] private float lessTimePerDay = 30;
    [SerializeField] private float minimumDayTime = 300;
    [Header("Current Day (set automatically)")]
    public int AmountOfCutsomers = 10;
    public float DayTime = 600;
    [SerializeField] private float timer;
    [SerializeField] private bool dayOver;

    [Header("Stats")]
    [SerializeField] private int currentDay = 1;
    [SerializeField] private DayStats today = new DayStats(1);
    [SerializeField] private DayStats allTime = new DayStats();

    public int CurrentDay => currentDay;
    public DayStats Today => today;
    public float TimeLeft => Mathf.Max(0, DayTime - timer);
    public bool IsGameOver => dayOver;

    public int TotalCustomersAllTime => allTime.totalCustomers + today.totalCustomers;
    public int HappyCustomersAllTime => allTime.happyCustomers + today.happyCustomers;
    public int AngryCustomersAllTime => allTime.angryCustomers + today.angryCustomers;

    public int HappyCustomers => today.happyCustomers;
    public int AngryCustomers => today.angryCustomers;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        currentDay = Game_Progress.CurrentDay;
        allTime = Game_Progress.AllTime;
        today = new DayStats(currentDay);
        ApplyDifficulty();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (dayOver) return;

        timer += Time.deltaTime;

        if (today.angryCustomers >= MaxAngryCustomers)
        {
            FailDay("Too many angry customers");
        }
        else if (today.happyCustomers >= AmountOfCutsomers)
        {
            CompleteDay();
        }
        else if (timer > DayTime)
        {
            FailDay("Ran out of time");
        }
    }

    public void RegisterCustomerArrived()
    {
        today.totalCustomers++;
    }

    public void RegisterHappyCustomer()
    {
        today.happyCustomers++;
    }

    public void RegisterAngryCustomer()
    {
        today.angryCustomers++;
    }

    private void CompleteDay()
    {
        if (dayOver) return;
        dayOver = true;

        Game_Progress.AllTime.Add(today);
        Game_Progress.CurrentDay = currentDay + 1;
        Game_Progress.JustCompletedDay = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void FailDay(string reason)
    {
        if (dayOver) return;
        dayOver = true;

        Time.timeScale = 0f;

        Game_Over_Screen screen = FindAnyObjectByType<Game_Over_Screen>(FindObjectsInactive.Include);
        if (screen != null)
        {
            screen.Show(reason);
        }
        else
        {
            Debug.LogWarning("No Game_Over_Screen found in the scene");
        }
    }

    private void ApplyDifficulty()
    {
        int daysPassed = currentDay - 1;

        AmountOfCutsomers = startCustomersNeeded + daysPassed * extraCustomersPerDay;
        float floor = Mathf.Min(minimumDayTime, startDayTime);
        DayTime = Mathf.Max(floor, startDayTime - daysPassed * lessTimePerDay);
    }

    public void ReturnToMainMenu(string mainMenuSceneName)
    {
        Time.timeScale = 1f;
        Game_Progress.Reset();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
