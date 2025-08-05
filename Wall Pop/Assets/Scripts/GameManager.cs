using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public List<GameObject> targets;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI highScoreText;
    public bool isGameActive;
    public GameObject titleScreen;


    private float spawnRate = 1.0f;
    private int score = 0;
    void Start()
    {
        if (SaveManager.Instance != null)
        {
            highScoreText.text = "High Score: " + SaveManager.Instance.HighScore;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targets.Count);
            Instantiate(targets[index]);
        }
    }

    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        isGameActive = false;
        gameOverText.gameObject.SetActive(true);

        if (score > SaveManager.Instance.HighScore)
        {
            SaveManager.Instance.HighScore = score;
            SaveManager.Instance.SaveScore();
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    } 
    public void StartGame(int difficulty)
    {
        isGameActive = true;
        spawnRate /= difficulty;

        StartCoroutine(SpawnTarget());
        score = 0;
        scoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + SaveManager.Instance.HighScore;

        titleScreen.SetActive(false);
    }

}
