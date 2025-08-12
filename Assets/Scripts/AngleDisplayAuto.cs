using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AngleDisplayAuto : MonoBehaviour
{
    public GameObject AngleDisplayCanvas;
    public TMPro.TMP_Text MaxAngle;
    public TMPro.TMP_Text MinAngle;
    public TMPro.TMP_Text CurrentAngle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("Control Method") == 5) 
        {
            AngleDisplayCanvas.SetActive(true);
            MaxAngle.text = AppData.selectedMech.CurrentArom[1].ToString();
            MinAngle.text = AppData.selectedMech.CurrentArom[0].ToString();
            CurrentAngle.text = (Mathf.Round((JediSerialPayload.angle_2)*10.0f)*0.1f).ToString();
        }
        else if (PlayerPrefs.GetInt("Control Method") == 6)
        {
            AngleDisplayCanvas.SetActive(true);
            MaxAngle.text = AppData.selectedMech.CurrentArom[1].ToString();
            MinAngle.text = AppData.selectedMech.CurrentArom[0].ToString();
            CurrentAngle.text = (Mathf.Round((JediSerialPayload.angle_4)*10.0f)*0.1f).ToString();
        }
        else if (PlayerPrefs.GetInt("Control Method") == 7)
        {
            AngleDisplayCanvas.SetActive(true);
            MaxAngle.text = AppData.selectedMech.CurrentArom[1].ToString();
            MinAngle.text = AppData.selectedMech.CurrentArom[0].ToString();
            CurrentAngle.text = (Mathf.Round((JediSerialPayload.angle_3)*10.0f)*0.1f).ToString();
        }
    }
}
