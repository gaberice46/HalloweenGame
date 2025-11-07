using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{

    public TextMeshProUGUI scoreText;
    public GameObject titleScreen;
    public GameObject gameOverScreen;
    public GameObject obstaclePrefab;

    private Vector3 spawnPos = new Vector3(10, 0, 0.3f);
    public bool gameActive;
    public float score;
    private float spawnRate = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    public void StartGame(int difficulty)
    {
        gameActive = true;
        titleScreen.gameObject.SetActive(false);
        StartCoroutine(SpawnObstacle());
        score = 0;
        UpdateScore(0);
        spawnRate /= difficulty;
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateScore(int scoreAdd)
    {
        score += scoreAdd;
        scoreText.text = "Score: " + score;
    }


    IEnumerator SpawnObstacle()
    {
        while (gameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        }
    }
    public void GameOver()
    {
        gameActive = false;
        gameOverScreen.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
