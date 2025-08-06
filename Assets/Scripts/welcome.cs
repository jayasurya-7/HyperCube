using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;
using Newtonsoft.Json;
using System;

using System.Collections;
using NeuroRehabLibrary;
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
        messageText.text = " ";
        PopulateComPorts();
    }
    public void ConnectToHypercubex()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
        }

        string selectedPort = ComPortDropdown.options[ComPortDropdown.value].text;

        if (selectedPort != "No Ports Found")
        {
            JediDataFormat.ReadSetJediDataFormat(AppData.jdfFilename);
            ConnectToHypercube.Connect(selectedPort);
        }
    }
    void PopulateComPorts()
    {
        string[] ports = SerialPort.GetPortNames();
        ComPortDropdown.ClearOptions();

        if (ports.Length > 0)
        {
            ComPortDropdown.AddOptions(ports.ToList());
            ComPortDropdown.value = 0;
            ComPortDropdown.RefreshShownValue();
        }
        else
        {
            ComPortDropdown.AddOptions(new System.Collections.Generic.List<string> { "No Ports Found" });
            Debug.Log("No ports found");
        }
        Debug.Log("No ports found 2");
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
        ROM romDate = new ROM();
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
            string path_to_data = Path.Combine(Application.dataPath, "Patient_Data",p_hospno);
         
                string patientDir = path_to_data;
                AppData.idPath= patientDir;
                circleclass.circlePath = patientDir;
                if (Directory.Exists(patientDir))
                {
                    string dateTimeNow = DateTime.Now.ToString("dd-MM-yyyy");
                    string usabilityData = Path.Combine(patientDir, "usabilityData");
                AppData.usuablitySDP = usabilityData;
                    if (!Directory.Exists(usabilityData))
                {
                    Directory.CreateDirectory(usabilityData);
                    string[] header = new string[] { "Game", "Rom", "SuccessRate", "Score", "AvgSR", "Result" };


                    for (int i = 1; i < JediSerialPayload.MECHANISMS.Length; i++)
                    {
                        string mech = JediSerialPayload.MECHANISMS[i];
                        string usabilityCSVPath = Path.Combine(usabilityData, $"{mech}-usabilityData.csv");

                        // 🔧 FIXED: Removed File.Create
                        using (var writer = new StreamWriter(usabilityCSVPath, false, Encoding.UTF8))
                        {
                            // string[] header = new string[] { "Game", "Rom", "SuccessRate", "Score", "AvgSR", "Result" };
                            writer.WriteLine(String.Join(",", header));
                        }
                        // File.Create(usabilityCSVPath);
                        // using (var writer = new StreamWriter(usabilityCSVPath, false, Encoding.UTF8))
                        // {
                        //     writer.WriteLine(String.Join(",", header));
                        // }
                    }

                    // AppData.usuablitySDP = usabilityCSVPath;    

                }
                    string newDirPath = Path.Combine(patientDir, dateTimeNow);
                    if (Directory.Exists(newDirPath))
                    {
                        staticclass.FolderPath = newDirPath;
                        AppData.rawDataPath = newDirPath;
                    }
                    else
                    {
                        Directory.CreateDirectory(newDirPath);
                        staticclass.FolderPath = newDirPath;
                        AppData.rawDataPath = newDirPath;
                        Debug.Log(newDirPath);
                    }
                    string baseDirectory = patientDir;


                    SessionManager.Initialize(baseDirectory);

                    SessionManager.Instance.Login();


                    ROM romValues = new ROM();
                    Debug.Log($" date : {romValues.datetime}");
                    AppData.hospno = p_hospno;

                    if (romValues.datetime == null) SceneManager.LoadScene("ROM Assessment");
                    assessment();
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









public static class circleclass
{
    public static string circlePath;
    public static string sessionpath;

    // public static string CrossSceneInformation;
}


public static class staticclass
{
    public static string FolderPath;

}
