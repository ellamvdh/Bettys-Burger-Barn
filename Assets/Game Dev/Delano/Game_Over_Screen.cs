using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Game_Over_Screen : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text allTimeText;
    [SerializeField] private Button mainMenuButton;

    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void Show(string reason)
    {
        General_Game_Manager gm = General_Game_Manager.Instance;

        titleText.text = $"Day {gm.CurrentDay} failed\n{reason}";

        allTimeText.text =
            $"Total Stats\n" +
            $"Days Completed: {gm.CurrentDay - 1}\n" +
            $"Customers Served: {gm.TotalCustomersAllTime}\n" +
            $"Happy Customers: {gm.HappyCustomersAllTime}\n" +
            $"Angry Customers: {gm.AngryCustomersAllTime}";

        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(mainMenuButton.gameObject);
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("Main Menu button pressed");
        General_Game_Manager.Instance.ReturnToMainMenu(mainMenuSceneName);
    }
}
