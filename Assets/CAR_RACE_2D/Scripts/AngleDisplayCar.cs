using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AngleDisplayCar : MonoBehaviour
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
           // CurrentAngle.text = hyper1.instance.ang2.ToString();
            CurrentAngle.text = JediSerialPayload.angle_2.ToString();
        }
        else if (PlayerPrefs.GetInt("Control Method") == 6)
        {
            AngleDisplayCanvas.SetActive(true);
            MaxAngle.text = AppData.selectedMech.CurrentArom[1].ToString();
            MinAngle.text = AppData.selectedMech.CurrentArom[0].ToString();
            //CurrentAngle.text = hyper1.instance.ang4.ToString();
            CurrentAngle.text = JediSerialPayload.angle_4.ToString();

        }
        else if (PlayerPrefs.GetInt("Control Method") == 7)
        {
            AngleDisplayCanvas.SetActive(true);
            MaxAngle.text = AppData.selectedMech.CurrentArom[1].ToString();
            MinAngle.text = AppData.selectedMech.CurrentArom[0].ToString();
            //  CurrentAngle.text = hyper1.instance.ang3.ToString();
            CurrentAngle.text = JediSerialPayload.angle_3.ToString();

        }

    }
}
