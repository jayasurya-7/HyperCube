using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;
using UnityEngine.SceneManagement;
using TMPro;
using Newtonsoft.Json;
using System.Linq;
public class PatientRegister : MonoBehaviour
{
    public InputField nameInput;
    public InputField ageInput;
    public InputField hospnoInput;
    public ToggleGroup genderToggleGroup; // Toggle Group for gender selection
    public ToggleGroup handToggleGroup;   // Toggle Group for hand selection
    public Text msg;
    private string startScene = "Start";
    void Start() { }

    public void onclick_register()
    {
        string date = DateTime.Now.ToString("dd-MM-yyyy");
        string p_name = nameInput.text.Trim();
        string p_age = ageInput.text.Trim();
        string p_hospno = hospnoInput.text.Trim();

        // Get selected gender
        Toggle selectedGenderToggle = genderToggleGroup.ActiveToggles().FirstOrDefault();
        string p_gender = selectedGenderToggle != null ? selectedGenderToggle.name : "";

        // Get selected hand 
        Toggle selectedHandToggle = handToggleGroup.ActiveToggles().FirstOrDefault();
        string p_hand = selectedHandToggle != null ? selectedHandToggle.name : "";


        if (string.IsNullOrEmpty(p_name) || string.IsNullOrEmpty(p_age) || string.IsNullOrEmpty(p_hospno) || string.IsNullOrEmpty(p_gender))
        {
            msg.text = "Error: Name, Age, Gender, and Hospno are required!";
            Debug.Log("Error: Name, Age, Gender, and Hospno are required!");
            return;
        }

        // Check if hospno already exists
        string patientDir = Path.Combine(Application.dataPath, "Patient_Data", p_hospno);
        if (Directory.Exists(patientDir))
        {
            msg.text = "Error: Hospno already exists! log in";
            Debug.Log("Error: Hospno already exists! log in");
            SceneManager.LoadScene(startScene);
            //return;
        }

        // Create patient directory
        Directory.CreateDirectory(patientDir);

        string headers = "Date,Name,HospitalNumber,Gender,Hand ,Age";
        string data = $"{date},{p_name},{p_hospno},{p_gender},{p_hand},{p_age}";
        
        string datapath = Path.Combine(patientDir,$"{p_hospno}.csv");
        
        if (File.Exists(datapath))
        {
            Debug.Log("Configuration File Already Exists. you can't update Here");
        }
        else {
            if (!File.Exists(datapath))
            {
                File.WriteAllText(datapath, headers + Environment.NewLine);
                Debug.Log("Data saved to CSV: " + datapath);
            }
            File.AppendAllText(datapath, data + Environment.NewLine);


           // SceneManager.LoadScene("MAIN");

        }

        Debug.Log("Patient registered successfully!");
        Debug.Log(patientDir);
        // Load next scene
        SceneManager.LoadScene(startScene);
    }

    public void onclick_existing()
    {
        SceneManager.LoadScene(startScene);
    }
}
