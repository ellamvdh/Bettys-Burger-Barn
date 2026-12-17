using UnityEngine;

public static class Game_Progress
{
    public static int CurrentDay = 1;
    public static DayStats AllTime = new DayStats();
    public static bool JustCompletedDay;

    public static void Reset()
    {
        CurrentDay = 1;
        AllTime = new DayStats();
        JustCompletedDay = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Reset();
    }
}
