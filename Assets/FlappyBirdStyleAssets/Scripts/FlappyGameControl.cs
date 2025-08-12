//using PlutoDataStructures;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Michsky.UI.ModernUIPack;
// using NeuroRehabLibrary;
public class FlappyGameControl : MonoBehaviour
{
    public AudioClip[] winClip;
    public AudioClip[] hitClip;
    public Text ScoreText;
    public ProgressBar timerObject;
    public static FlappyGameControl instance;
    // public FlappyColumnPool flappyColumnPool;
    //public RockVR.Video.VideoCapture vdc;
    public GameObject GameOverText;
    public bool gameOver = false;
    //public float scrollSpeed = -1.5f;
    public float scrollSpeed;
    private int score;
    public GameObject[] pauseObjects;
    public float gameduration = 90;
    //public float gameduration = PlayerPrefs.GetFloat("");
    public GameObject start;
    int win = 0;
    bool endValSet = false;

    public int startGameLevelSpeed=1;
    public int startGameLevelRom = 1;
    public float ypos;

    private float gameMoveTime = 0f;
    private float lastTimestamp = 0f;       // Last recorded time for time scale changes
    public GameObject menuCanvas;
    public GameObject Canvas;

    public BirdControl bc;
    private bool runOnce = false;
    // private GameSession currentGameSession;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Destroy(gameObject);
        }
        //AppData.game = "FLAPPY BIRD";

    }


    // Start is called before the first frame update
    void Start()
    {
        scrollSpeed = -(PlayerPrefs.GetFloat("ScrollSpeed"));
        scrollSpeed = -3f;
        Time.timeScale = 1;
        timerObject.isOn = true;
        timerObject.enableSpecified = true;
        // AppData.timeOnTrail = 0;
        //AppData.reps = 0;
        //vdc.customPath = false;
        //vdc.customPathFolder = "";
        //vdc.filePath = AppData.GameVideoLog(AppData.subjHospNum, AppData.plutoData.mechs[AppData.plutoData.mechIndex], AppData.game, AppData.regime);
        //// Debug.Log(vdc.filePath);
        //vdc.StartCapture();
        // Time.timeScale = 0;
        ShowGameMenu();
       
    }

    // Update is called once per frame
    void Update()
    {
        UpdateGameDurationUI();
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

        //uses the p button to pause and unpause the game
        if ((Input.GetKeyDown(KeyCode.P)))
        {
            if (!gameOver)
            {
                if (Time.timeScale == 1)
                {
                    Time.timeScale = 0;
                    showPaused();
                }
                else if (Time.timeScale == 0)
                {
                    Time.timeScale = 1;
                    hidePaused();
                }
            }
            else if (gameOver)
            {
                hidePaused();
                playAgain();
                //h.Stop_data_log();
            }
        }
        

        if (!gameOver && Time.timeScale == 1)
        {
            //AppData.sessionDuration += Time.deltaTime;
            //AppData.timeOnTrail += Time.deltaTime;
            gameduration -= Time.deltaTime;
        }




    }

  
    void UpdateGameDurationUI()
    {
        timerObject.specifiedValue = Mathf.Clamp(100 * (90 - gameduration) / 90f, 0, 100); ;

    }

    //shows objects with ShowOnPause tag
    public void showPaused()
    {
        gameData.isGameLogging = false;
        foreach (GameObject g in pauseObjects)
        {
            g.SetActive(true);
        }
    }

    //hides objects with ShowOnPause tag
    public void hidePaused()
    {
        gameData.isGameLogging = true;
        foreach (GameObject g in pauseObjects)
        {
            g.SetActive(false);
        }
    }
    public void BirdDied()

    {
        gameData.moveTime = gameMoveTime;

        if (!runOnce) { AppData.StopTrial();
            runOnce = true;
        }
       
        //AppData.plutoData.desTorq = 0;
            //SendToRobot.ControlParam(AppData.plutoData.mechs[AppData.plutoData.mechIndex], ControlType.TORQUE, true, false);
            gameData.isGameLogging = false;
        endValSet = true;
       
        if (win == 1)
        {
            GameOverText.GetComponent<Text>().text = "Great Work! \n You WON! :)";
            //switch (AppData.startGamePerformace)
            //{
               
            //    case 2:
            //        GameOverText.GetComponent<Text>().text = "Great Work! Level Increased! :) \n"
            //            + "Current Level :" + AppData.endGameLevelSpeed;

            //        break;

            //}
        }
        if (win == -1)
            GameOverText.GetComponent<Text>().text = "Try Again";
        GameOverText.SetActive(true);
        gameOver = true;
        //h.Stop_data_log();
        //EndCurrentGameSession();

    }
    public void BirdScored()
    {


        if (gameduration < 0 && !endValSet)
        {
            if (gameduration < 0 && !endValSet)
            {

                gameduration = 0;


                if (!gameOver)
                {
                    win = 1;
                }
                else
                {
                    win = -1;
                }
                gameOver = true;
                Debug.Log(win);


                score = 0;
                BirdDied();
            }
            else
            {
                if (!bc.startBlinking)
                {
                    int index = UnityEngine.Random.Range(0, winClip.Length);
                    GetComponent<AudioSource>().clip = winClip[index];
                    if (score != 0)
                    {
                        GetComponent<AudioSource>().Play();
                    }
                    score += 1;
                    gameData.gameScore++;


                }
                else
                {
                    int index = UnityEngine.Random.Range(0, hitClip.Length);
                    GetComponent<AudioSource>().clip = hitClip[index];
                    GetComponent<AudioSource>().Play();
                }

                ScoreText.text = "Score: " + gameData.gameScore.ToString();/* score.ToString();*/
                FlappyColumnPool.instance.spawnColumn();
                
            }
        }
        else
        {
            if (!bc.startBlinking )
            {
                int index = UnityEngine.Random.Range(0, winClip.Length);
                GetComponent<AudioSource>().clip = winClip[index];
                if (score != 0)
                {
                    GetComponent<AudioSource>().Play();
                }
                score += 1;
                gameData.gameScore++;
                //AppData.gameScore ++;
                //Debug.Log("Score");
                //AppData.reps += 1;
            }
            else
            {
                int index = UnityEngine.Random.Range(0, hitClip.Length);
                GetComponent<AudioSource>().clip = hitClip[index];
                GetComponent<AudioSource>().Play();

            }
            //FB_spawnTargets.instance.reached = true;

            ScoreText.text = "Score: " + score.ToString();
            //RandomAngle();
            FlappyColumnPool.instance.spawnColumn();

        }
    }

    public void RandomAngle()
    {
        ypos = UnityEngine.Random.Range(-3f, 5.5f);
    }

    public void playAgain()
    {
        if (gameOver == true)
        {
            //endValSet = false;
            //gameOver = false;
            //Time.timeScale = 1;
            //hidePaused();
            // gameduration = 20;
            // EndCurrentGameSession();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }
        if (!gameOver)
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                showPaused();
            }
            else if (Time.timeScale == 0)
            {
                Time.timeScale = 1;
                hidePaused();
            }

        }

    }

    public void exitButton()
    {
        // EndCurrentGameSession();
        gameOver = true;
        gameData.isGameLogging = false;
        // AppData.StopTrial();
        gameData.StopLogging();
        SceneManager.LoadScene("Home");
    }
    public void PlayStart()
    {
        endValSet = false;
        start.SetActive(false);
        AppData.StartNewTrial();
        runOnce = false;
        Time.timeScale = 1;
    }

    public void continueButton() {
          if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
            gameData.isGameLogging = true;
            runOnce = false;
        AppData.StartNewTrial();

            hidePaused();

        }
    }

    public void ShowGameMenu()
    {
        gameData.isGameLogging = false;
        menuCanvas.SetActive(true);
        Canvas.SetActive(false);
        Time.timeScale = 0;
    }

    public void StartGame()
    {
        Canvas.SetActive(true);
        menuCanvas.SetActive(false);
        Time.timeScale = 1;
        gameData.isGameLogging = true;
        // StartNewGameSession();
    }

    // void StartNewGameSession()
    // {
    //     currentGameSession = new GameSession
    //     {
    //         GameName = "tuk-tuk", //sessionlocation.filename,
    //         Assessment = 0 // Example assessment value, adjust as needed
    //     };

    //     SessionManager.Instance.StartGameSession(currentGameSession);
    //    // Debug.Log($"Started new game session with session number: {currentGameSession.SessionNumber}");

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
    //     DataManager.getSuccessRate(gameData.totalTargets,gameData.gameScore );
    //      DataManager.writeUD();
        
    //     if (currentGameSession != null)
    //     {
    //         string trialDataFileLocation = AppData.trialDataFileLocationTemp;
    //         SessionManager.Instance.SetTrialDataFileLocation(trialDataFileLocation, currentGameSession);
    //         SessionManager.Instance.moveTime(gameData.moveTime.ToString("F0"), currentGameSession);
    //         SessionManager.Instance.EndGameSession(currentGameSession);
    //     }
    // }

}
