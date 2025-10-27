using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text summaryText;

    private int shotsFired = 0;
    private int hits = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateUI();
    }

    public void RegisterShot()
    {
        shotsFired++;
        UpdateUI();
    }

    public void RegisterHit()
    {
        hits++;
        UpdateUI();
        ShowSummary();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Hits: {hits} | Shots: {shotsFired}";
        }
    }

    private void ShowSummary()
    {
        if (summaryText != null)
        {
            float accuracy = shotsFired > 0 ? (float)hits / shotsFired * 100 : 0;
            summaryText.text = $"Accuracy: {accuracy:F1}%";

            // Hide after 3 seconds
            Invoke(nameof(HideSummary), 3f);
        }
    }

    private void HideSummary()
    {
        if (summaryText != null)
        {
            summaryText.text = "";
        }
    }
}