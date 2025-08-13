using System;
using UnityEngine;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
// using NeuroRehabLibrary;

public class GameGUINavigation : MonoBehaviour {

	//------------------------------------------------------------------

	public hyper1 hyper;
	// Variable declarations
	
	private bool _paused;
    private bool quit;
    private bool runOnce = false;

    private string _errorMsg;
	//public bool initialWaitOver = false;

	public float initialDelay;

	// canvas
	public Canvas PauseCanvas;
	public Canvas QuitCanvas;
	public Canvas ReadyCanvas;
	public Canvas ScoreCanvas;
    public Canvas ErrorCanvas;
    public Canvas GameOverCanvas;
	
	// buttons
	public Button MenuButton;


	// private GameSession currentGameSession;

	//------------------------------------------------------------------
	// Function Definitions

	// Use this for initialization
	void Start()
	{
		StartCoroutine("ShowReadyScreen", initialDelay);
		// StartNewGameSession();
		gameData.isGameLogging = true;
		AppData.StartNewTrial();
		runOnce = false;
		//hyper.start_data_log();
	}
	
	// Update is called once per frame
	void Update () 
	{
		//if(Input.GetKeyDown(KeyCode.Escape))
		if (Input.GetKeyDown(KeyCode.P))
		{
			// if scores are show, go back to main menu
			if(GameManager.gameState == GameManager.GameState.Scores)
            
				Menu();




			// if in game, toggle pause or quit dialogue
			else
			{
				if(quit == true)
					ToggleQuit();
				else
					TogglePause();
			}
		}
		Debug.Log($"Time :{Time.timeScale}");
	}

	// public handle to show ready screen coroutine call
	public void H_ShowReadyScreen()
	{
		StartCoroutine("ShowReadyScreen", initialDelay);
	}

	public void H_ShowGameOverScreen()
	{
		
		StartCoroutine("ShowGameOverScreen");
		gameData.isGameLogging = false;
		if (!runOnce)
		{
		AppData.StopTrial();
			runOnce = true;
		}
    }

	IEnumerator ShowReadyScreen(float seconds)
	{
		//initialWaitOver = false;
		GameManager.gameState = GameManager.GameState.Init;
		ReadyCanvas.enabled = true;
		yield return new WaitForSeconds(seconds);
		ReadyCanvas.enabled = false;
		GameManager.gameState = GameManager.GameState.Game;
		//initialWaitOver = true;
	}

    IEnumerator ShowGameOverScreen()
    {
        Debug.Log("Showing GAME OVER Screen");
        GameOverCanvas.enabled = true;
        yield return new WaitForSeconds(2);
        Menu();
		//hyper.Stop_data_log();

	}

	public void getScoresMenu()
	{
		Time.timeScale = 0f;		// stop the animations
		GameManager.gameState = GameManager.GameState.Scores;
		MenuButton.enabled = false;
		ScoreCanvas.enabled = true;
	}

    //------------------------------------------------------------------
    // Button functions
    // void StartNewGameSession()
    // {
    //     currentGameSession = new GameSession
    //     {
    //         GameName = "PacMan",
    //         Assessment = 0 // Example assessment value, adjust as needed
    //     };

    //     SessionManager.Instance.StartGameSession(currentGameSession);
    //     Debug.Log($"Started new game session with session number: {currentGameSession.SessionNumber}");

    //     SetSessionDetails();
    // }


    // private void SetSessionDetails()
    // {

    //     string device = "HYPERCUBE"; // Set the device name
    //     string assistMode = "Null"; // Set the assist mode
    //     string assistModeParameters = "Null"; // Set the assist mode parameters
    //     string deviceSetupLocation = "Null"; // Set the device setup location
    //     string gameParameter = "Null";
    //     string mech = AppData.selectedMechanism;
    //     SessionManager.Instance.SetDevice(device, currentGameSession);
    //     SessionManager.Instance.SetAssistMode(assistMode, assistModeParameters, currentGameSession);
    //     SessionManager.Instance.SetDeviceSetupLocation(deviceSetupLocation, currentGameSession);
    //     SessionManager.Instance.SetGameParameter(gameParameter, currentGameSession);
    //     SessionManager.Instance.mechanism(mech, currentGameSession);


    // }

    // void EndCurrentGameSession()
    // {
    //     if (currentGameSession != null)
    //     {
    //         string trialDataFileLocation = AppData.trialDataFileLocationTemp;
    //         SessionManager.Instance.SetTrialDataFileLocation(trialDataFileLocation, currentGameSession);
	// 		SessionManager.Instance.moveTime(gameData.moveTime.ToString("F0"), currentGameSession);
    //         SessionManager.Instance.EndGameSession(currentGameSession);
    //     }
    // }
    public void TogglePause()
	{
		// if paused before key stroke, unpause the game
		if(_paused)
		{
			Time.timeScale = 1;
			PauseCanvas.enabled = false;
			_paused = false;
			MenuButton.enabled = true;
			gameData.isGameLogging = true;
		}
		
		// if not paused before key stroke, pause the game
		else
		{
			PauseCanvas.enabled = true;
			Time.timeScale = 0.0f;
			_paused = true;
			gameData.isGameLogging = false ;
			//MenuButton.enabled = false;
		}


        Debug.Log("PauseCanvas enabled: " + PauseCanvas.enabled);
	}
	
	public void ToggleQuit()
	{
		if(quit)
        {
            PauseCanvas.enabled = true;
            QuitCanvas.enabled = false;
			quit = false;
		}
		
		else
        {
            QuitCanvas.enabled = true;
			PauseCanvas.enabled = false;
			quit = true;
			// EndCurrentGameSession();
		}
	}

	public void Menu()
	{
		SceneManager.LoadScene("menu");
		Time.timeScale = 1.0f;
		// if (!runOnce)
		// {
		// 	AppData.StopTrial();
		// 	runOnce = false;
		// }
		// hyper.Stop_data_log();
		// take care of game manager
		GameManager.DestroySelf();
	}

//    IEnumerator AddScore(string name, int score)
//    {
//        string privateKey = "pKey";
//        string AddScoreURL = "http://ilbeyli.byethost18.com/addscore.php?";
//        string hash = Md5Sum(name + score + privateKey);
////
//      //  Debug.Log("Name: " + name + " Escape: " + WWW.EscapeURL(name));

//        WWW ScorePost = new WWW(AddScoreURL + "name=" + WWW.EscapeURL(name) + "&score=" + score + "&hash=" + hash );
//        yield return ScorePost;

//        if (ScorePost.error == null)
//        {
//            Debug.Log("SCORE POSTED!");

//            // take care of game manager
//            Destroy(GameObject.Find("Game Manager"));
//            GameManager.score = 0;
//            GameManager.Level = 0;

//            SceneManager.LoadScene("scores");
//            Time.timeScale = 1.0f;
//        }
//        else
//        {
//            Debug.Log("Error posting results: " + ScorePost.error);
//        }

//        yield return new WaitForSeconds(2);
//    }

    //public string Md5Sum(string strToEncrypt)
    //{
    //    System.Text.UTF8Encoding ue = new System.Text.UTF8Encoding();
    //    byte[] bytes = ue.GetBytes(strToEncrypt);

    //    // encrypt bytes
    //    System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
    //    byte[] hashBytes = md5.ComputeHash(bytes);

    //    // Convert the encrypted bytes back to a string (base 16)
    //    string hashString = "";

    //    for (int i = 0; i < hashBytes.Length; i++)
    //    {
    //        hashString += System.Convert.ToString(hashBytes[i], 16).PadLeft(2, '0');
    //    }

    //    return hashString.PadLeft(32, '0');
    //}

	public void SubmitScores()
	{
		// Check username, post to database if its good to go
	    int highscore = GameManager.score;
        string username = ScoreCanvas.GetComponentInChildren<InputField>().GetComponentsInChildren<Text>()[1].text;
        Regex regex = new Regex("^[a-zA-Z0-9]*$");

		if (username == "") ToggleErrorMsg("Username cannot be empty");
		else if (!regex.IsMatch(username)) ToggleErrorMsg("Username can only consist alpha-numberic characters");
		else if (username.Length > 10) ToggleErrorMsg("Username cannot be longer than 10 characters");
		else Debug.Log(highscore);// StartCoroutine(AddScore(username, highscore));
	    
	}

    public void LoadLevel()
    {
        GameManager.Level++;
        SceneManager.LoadScene("game");
    }

    public void ToggleErrorMsg(string errorMsg)
    {
        if (ErrorCanvas.enabled)
        {
            ScoreCanvas.enabled = true;
            ErrorCanvas.enabled = false;

        }
        else
        {
            ScoreCanvas.enabled = false;
            ErrorCanvas.enabled = true;
            ErrorCanvas.GetComponentsInChildren<Text>()[1].text = errorMsg;

        }
    }


	public void exitButton()
	{
		if (!runOnce)
		{
			AppData.StopTrial();
			runOnce = false;
		}
		gameData.isGameLogging = false;
		SceneManager.LoadScene("Home");
		
    }
}
