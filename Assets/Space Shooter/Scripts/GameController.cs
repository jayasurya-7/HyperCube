using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
// using NeuroRehabLibrary;
public class GameController : MonoBehaviour
{
	public GameObject[] asteroids;
	public hyper1 hyper;
	public Vector3 spawnValues;
	public int asteroidCount;
	public float startWait;
	public float spawnWait;
	
	public float waveWait;
	public Text scoreText;
	public Text restartText;
	public Text gameOverText;
	public Text highScoreText;

	private int score;
	private bool gameOver;
	private bool restart;
	private bool Paused;
	public GameObject player;
	public GameObject GameOverCanvas;

	public GameObject MenuCanvas;
	public GameObject Canvas;
	public GameObject PauseCanvas;

    // private GameSession currentGameSession;
    private float lastTimestamp = 0f, gameMoveTime = 0f;
	private int highScore = 1000;
	private bool runOnce = false;

    float countDownTimer;
	void Start()
	{
		spawnWait = PlayerPrefs.GetFloat("SpawnWait");
		//ShowGameMenu();
		
		//();
		score = 0;
		UpdateScore();

		gameOver = false;
		gameOverText.text = "";
		Paused = false;
		gameMoveTime = 0f;

		restart = false;
		restartText.text = "";
		if (!PlayerPrefs.HasKey("highScore")) PlayerPrefs.SetInt("highScore", 100);
		if (!AppData.offsetRunOnce)
		{
			//AppData.offset = float.Parse(JediSerialPayload.data[2].ToString());
			AppData.offsetRunOnce = true;
		}
		highScoreText.text = "High Score:" + PlayerPrefs.GetInt("highScore").ToString();
		StartCoroutine(SpawnWaves());
		// StartNewGameSession();
		gameData.isGameLogging = true;
		AppData.StartNewTrial();
		
	}


	public void restartGame()
    {
		score = 0;
		UpdateScore();
        //AppData.offset = float.Parse(JediSerialPayload.data[2].ToString());
        gameOver = false;
		gameOverText.text = "";
		gameMoveTime = 0f;

		restart = false;
		restartText.text = "";
		if (!PlayerPrefs.HasKey("highScore")) PlayerPrefs.SetInt("highScore", 100);
        gameData.isGameLogging = true;
		AppData.StartNewTrial();
        highScoreText.text = "High Score:" + PlayerPrefs.GetInt("highScore").ToString();
		StartCoroutine(SpawnWaves());
	}
	
	void Update()
	{
		PlayerPrefs.SetInt("highScore", 1750);
		gameData.events = Array.IndexOf(gameData.spaceEvents, "moving");
        if (Time.timeScale > 0 && !gameOver)
        {
            float currentTime = Time.unscaledTime;
            gameMoveTime += currentTime - lastTimestamp;
            gameData.moveTime = gameMoveTime;
            lastTimestamp = currentTime;
        }
        else
        {
            lastTimestamp = Time.unscaledTime; // Update timestamp even if paused or finished
        }

        if (gameOver)
		{
			gameData.isGameLogging = false;
            restart = true;
			DataManager.getSuccessRate(highScore, gameData.gameScore);
			if (!runOnce)
			{
			AppData.StopTrial();
				runOnce = true;
			}
			restartText.text = "Press 'R' to Restart";
			//h.Stop_data_log();
			GameOverCanvas.SetActive(true);
		}
		countDownTimer += Time.deltaTime;
		asteroidCount += Mathf.RoundToInt(countDownTimer / 10); 
		if (restart) {
			if (Input.GetKeyDown(KeyCode.R)) {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
				// StartNewGameSession();
                //player.SetActive(true);
                //restartGame();
            }
		}

		if (Input.GetKeyDown(KeyCode.P))
        {
			if (!Paused)
			{
				PauseGame();
			}
            else
            {
				ContinueGame();
                gameData.events = Array.IndexOf(gameData.tukEvents, "moving");
            }
        }
	}

	IEnumerator SpawnWaves()
	{
		yield return new WaitForSeconds(startWait);

		while(!gameOver) {
			for (int i = 0; i < asteroidCount; i++) {
				GameObject asteroid = asteroids[UnityEngine.Random.Range(0, asteroids.Length)];

				Vector3 spawnPosition = new Vector3(UnityEngine.Random.Range(-spawnValues.x, spawnValues.x), spawnValues.y, spawnValues.z);
				Quaternion spawnRotation = Quaternion.identity;

				Instantiate(asteroid, spawnPosition, spawnRotation);

				yield return new WaitForSeconds(spawnWait);
			}

			yield return new WaitForSeconds(waveWait);

			if (gameOver) {
				restart = true;
				restartText.text = "Press 'R' to Restart";
				gameMoveTime = 0f;
				break;
			}
		}
	}

	void UpdateScore()
	{
		scoreText.text = "Score: " + score.ToString();
		gameData.gameScore= score;	
	}

	public void AddScore(int newScoreValue)
	{
		score += newScoreValue;
		UpdateScore();
	}

	public void GameOver()
	{
		if(score> PlayerPrefs.GetInt("highScore"))
        {
			Debug.Log("New High Score");
			PlayerPrefs.SetInt("highScore", score);

		}
		gameOver = true;
		// EndCurrentGameSession();
		Debug.Log(gameOver);
		gameOverText.text = "GAME OVER";
		
		//GameOverCanvas.SetActive(true);
	}

	public void ShowGameMenu()
	{

		MenuCanvas.SetActive(true);
		Canvas.SetActive(false);
		Time.timeScale = 0;
	}
   

    public void StartGame()
	{
		Canvas.SetActive(true);
		MenuCanvas.SetActive(false);
		Time.timeScale = 1;
	}

	public void PauseGame()
    {
		Paused = true;
		PauseCanvas.SetActive(true);
		Time.timeScale = 0;
		gameData.isGameLogging = false;
    }
	public void ContinueGame()
    {
		PauseCanvas.SetActive(false);
		Time.timeScale = 1;
		Paused = false;
		gameData.isGameLogging = true;

    }
	public void ExitSpaceShooter()
    {
		//SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		Time.timeScale = 1;
		gameData.isGameLogging = false;
		if (!runOnce)
		{
			AppData.StopTrial();
			runOnce = true;
		}
		// EndCurrentGameSession();
		gameData.StopLogging();

    }
}
