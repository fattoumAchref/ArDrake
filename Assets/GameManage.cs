using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class GameManage : MonoBehaviour
{
    public static GameManage Instance;

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private TextMeshProUGUI scoreText;

    private PrefabCreator prefabCreator;
    private int score = 0;

    private void Awake()
    {
        Instance = this;
        prefabCreator = FindObjectOfType<PrefabCreator>();
    }

    private void Start()
    {
        ShowMenu();
    }

    public void StartGame()
    {
        score = 0;
        UpdateScore();
        menuPanel.SetActive(false);
        gamePanel.SetActive(true);
    }

    public void RestartGame()
    {
        score = 0;
        UpdateScore();
        // destroy old meal if exists
        GameObject oldMeal = GameObject.FindWithTag("Meal");
        if (oldMeal != null) Destroy(oldMeal);

        prefabCreator.SpawnMeal();
    }

    public void BackToMenu()
    {
        // clean up meal
        GameObject oldMeal = GameObject.FindWithTag("Meal");
        if (oldMeal != null) Destroy(oldMeal);

        score = 0;
        UpdateScore();
        gamePanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void AddScore()
    {
        score++;
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void ShowMenu()
    {
        menuPanel.SetActive(true);
        gamePanel.SetActive(false);
    }
}