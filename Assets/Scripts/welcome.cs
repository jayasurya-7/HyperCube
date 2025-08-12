using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;
using Newtonsoft.Json;
using System;

using System.Collections;
// using NeuroRehabLibrary;
using System.IO.Ports;
using System.Linq;
using UnityEditor.Rendering;
using static UnityEngine.Networking.UnityWebRequest;
using System.Text;


public class welcome : MonoBehaviour
{
    public InputField hospno;
    public Dropdown ComPortDropdown;
    public InputField Patientname;
    private SerialPort serialPort;
  //  JediSerialCom serReader;
    public static string p_hospno;
    public GameObject connectionPanel, loginPanel;
    public static string p_patientname;
    public static string newDirPath;
    public static string finalpath;
    public static string patientDir;
    public static string gamedata;
    public static string sessionfile;
    public Text messageText;


    //private const string SessionFilePath = "session_count.txt";

    void Start()
    {
        string filePath = @"C:/hypercomport.txt";

        // Optional: Create a default file if it doesn't exist
        if (File.Exists(filePath))
        {
            string com = File.ReadAllText(filePath);
            ConnectToHypercubex(com);
            //AppData.Instance.setComport(com);
        }
        messageText.text = " ";
    }
    public void ConnectToHypercubex(string com)
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }

        string selectedPort = com;

        if (selectedPort != "Null" && !AppData.HyperCubeConnected)
        {
            JediDataFormat.ReadSetJediDataFormat(AppData.jdfFilename);
            ConnectToHypercube.Connect(selectedPort);
        }
    }
    

    void Update()
    {
        if (AppData.HyperCubeConnected) { 
            connectionPanel.SetActive(false);
            loginPanel.SetActive(true);
        }
    }

    public void signup()
    {
        SceneManager.LoadScene("Register");
    }

    public void onCLickQuit()
    {
        Application.Quit();
    }


    private void assessment()
    {
        ROM romDate = new ROM(AppData.selectedMechanism);
        string date = romDate.datetime;
        // Debug.Log($"AppData.oldAROM.datetime: {date}");

        if (!string.IsNullOrEmpty(date))
        {
            DateTime oldDate;
            if (DateTime.TryParseExact(date, "dd-MM-yyyy HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out oldDate))
            {
                DateTime currentDate = DateTime.Now;
                TimeSpan timeDifference = currentDate - oldDate;

               // result.text = $"Current Date: {currentDate}, Old Date: {oldDate}, Days Passed: {timeDifference.TotalDays:F1}";

                if (timeDifference.TotalDays >= 7)
                {
                    SceneManager.LoadScene("ROM Assessment");
                }
                else
                {
                    SceneManager.LoadScene("Home");
                    // Debug.Log($"Only {timeDifference.TotalDays:F1} days have passed. 7 days required.");
                }
            }
            else
            {
                Debug.LogError($"Invalid date format: {date}. Expected format: 'dd-MM-yyyy HH:mm:ss'.");
            }
        }
        else
        {
            Debug.LogError("Date is null or empty.");
        }
    }
    public void loadDiagnostics()
    {
        SceneManager.LoadScene("DIAGNOSTICS");
    }

    public void login()
    {

        p_hospno = hospno.text;
        bool hospno_check = string.IsNullOrEmpty(p_hospno);
        if (hospno_check == true)
        {
            Debug.Log("Empty hospno");
            messageText.text = "Empty Patient ID";
        }
        else
        {
            string path_to_data = Path.Combine(Application.dataPath, "Patient_Data", p_hospno);

            string patientDir = path_to_data;
            AppData.idPath = patientDir;
            if (Directory.Exists(patientDir))
            {
                string sessionFolder = Path.Combine(patientDir, "Sessions");
                DataManager.romPath = Path.Combine(patientDir, "rom");
                if (!Directory.Exists(DataManager.romPath))
                {
                    Directory.CreateDirectory(DataManager.romPath);
                }
                if (!Directory.Exists(sessionFolder))
                {
                    Directory.CreateDirectory(sessionFolder);
                }
                string sessionfile = Path.Combine(sessionFolder, "sessions.csv");
                DataManager.sessionFile = sessionfile;
                if (!File.Exists(sessionfile))
                {
                    using (var wr = new StreamWriter(sessionfile, false, Encoding.UTF8))
                    {
                        wr.WriteLine(String.Join(",", DataManager.SESSIONFILEHEADER));
                    }
                    AppData.loadCurrentSessNo();

                }
                else
                {
                    AppData.loadCurrentSessNo();
                }
                string dateTimeNow = DateTime.Now.ToString("dd-MM-yyyy");
                string usabilityData = Path.Combine(patientDir, "usabilityData");
                AppData.usuablitySDP = usabilityData;
                if (!Directory.Exists(usabilityData))
                {
                    Directory.CreateDirectory(usabilityData);

                    for (int i = 1; i < JediSerialPayload.MECHANISMS.Length; i++)
                    {
                        string mech = JediSerialPayload.MECHANISMS[i];
                        string usabilityCSVPath = Path.Combine(usabilityData, $"{mech}-usabilityData.csv");

                        // 🔧 FIXED: Removed File.Create
                        using (var writer = new StreamWriter(usabilityCSVPath, false, Encoding.UTF8))
                        {
                            // string[] header = new string[] { "Game", "Rom", "SuccessRate", "Score", "AvgSR", "Result" };
                            writer.WriteLine(String.Join(",", DataManager.UDFILEHEADER));
                        }
                        // File.Create(usabilityCSVPath);
                        // using (var writer = new StreamWriter(usabilityCSVPath, false, Encoding.UTF8))
                        // {
                        //     writer.WriteLine(String.Join(",", header));
                        // }
                    }

                    // AppData.usuablitySDP = usabilityCSVPath;    

                }
                string newDirPath = Path.Combine(patientDir,"rawData");
                if (Directory.Exists(newDirPath))
                {
                    AppData.rawData = newDirPath;
                }
                else
                {
                    Directory.CreateDirectory(newDirPath);
                    AppData.rawData = newDirPath;
                    Debug.Log(newDirPath);
                }
                string baseDirectory = patientDir;


                // SessionManager.Initialize(baseDirectory);

                // SessionManager.Instance.Login();


                // ROM romValues = new ROM(AppData.selectedMechanism);
                // Debug.Log($" date : {romValues.datetime}");
                AppData.hospno = p_hospno;
                AppData.startTime = DateTime.Now;

                // if (romValues.datetime == null) SceneManager.LoadScene("ROM Assessment");
                //assessment();
                SceneManager.LoadScene("ROM Assessment");
                // SceneManager.LoadScene("Home");

            }
            else
            {
                Debug.Log("Hospital Number Does not exist");
                messageText.text = " Hosptial Number doesn't exist";
                SceneManager.LoadScene("Register");
            }
        }
    }
}







