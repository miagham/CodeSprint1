using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public CameraFollow cam1;
    public CameraFollow cam2;


    public static GameManager instance;

    public GameObject startPanel;
    public GameObject player1;
    public GameObject player2;
    public GameObject bot;
    public GameObject gameOverPanel;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI resultText;

    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public Transform spawnPointBot;

    public int player1Score = 0;
    public int player2Score = 0;
    public int botScore = 0;
    public int gameMode = 0;
    public float timeLeft = 59f;

    public bool canMove = false;
    bool gameActive = false;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        startPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void StartSinglePlayer()
    {
        gameMode = 1;

        player1.SetActive(true);
        player2.SetActive(false);
        bot.SetActive(true);

        
        player1.transform.position = spawnPoint1.position;
        bot.transform.position = spawnPointBot.position;

        player1.transform.rotation = Quaternion.identity;
        bot.transform.rotation = Quaternion.identity;

        cam1.GetComponent<Camera>().rect = new Rect(0, 0, 1, 1);
        cam2.gameObject.SetActive(false);

        gameActive = true;
        Time.timeScale = 1f;
    }
    public void StartMultiplayer()
    {
        gameMode = 2;
        player1.SetActive(true);
        player2.SetActive(true);
        bot.SetActive(false);

        player1.transform.position = spawnPoint1.position;
        player2.transform.position = spawnPoint2.position;

        cam1.GetComponent<Camera>().rect = new Rect(0, 0, 0.5f, 1);
        cam2.GetComponent<Camera>().rect = new Rect(0.5f, 0, 0.5f, 1);
        cam2.gameObject.SetActive(true);

        gameActive = true;        
        Time.timeScale = 1f;
    }
    void Update()
    {
        if (!gameActive) return;

        timeLeft -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(timeLeft);

        if (timeLeft <= 0)
        {
            EndGame();
        }
    }

    public void AddScore(int amount, int playerID)
    {
        if (playerID == 1)
        {
            player1Score += amount;
        }
        else if (playerID == 2)
        {
            player2Score += amount;
        }

        UpdateScoreUI();
    }
    public void AddBotScore(int amount)
    {
        botScore += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (gameMode == 1) 
        {
            scoreText.text = "P1: " + player1Score + " | BOT: " + botScore;
        }
        else if (gameMode == 2) 
        {
            scoreText.text = "P1: " + player1Score + " | P2: " + player2Score;
        }
    }

    void EndGame()
    {
        gameActive = false;
        Time.timeScale = 0f;

        gameOverPanel.SetActive(true);

        if (gameMode == 1)
        {
            if (player1Score > botScore)
                resultText.text = "YOU WIN!";
            else if (player1Score < botScore)
                resultText.text = "YOU LOSE!";
            else
                resultText.text = "DRAW!";
        }
        else if (gameMode == 2)
        {
            if (player1Score > player2Score)
                resultText.text = "PLAYER 1 WINS!";
            else if (player1Score < player2Score)
                resultText.text = "PLAYER 2 WINS!";
            else
                resultText.text = "DRAW!";
        }
    }

    public void RestartGame()
    { 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}