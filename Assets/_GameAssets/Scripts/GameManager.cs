using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    void Awake()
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
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
    public void GameOver()
    {
        Debug.Log("Oyun Bitti!");
        Time.timeScale = 0;
        gameOverPanel.SetActive(true);
    }
    public void RestartLevel()
    {
        Debug.Log("Seviye Yeniden Başlatılıyor!");
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void LevelComplete()
    {
        Debug.Log("Seviye Tamamlandı!");
        Time.timeScale = 0;
        levelCompletePanel.SetActive(true);
    }
}
