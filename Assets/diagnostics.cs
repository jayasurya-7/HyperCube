using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class diagnostics : MonoBehaviour
{

    public Text displayValues;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        dataDisplay();
    }
    private void dataDisplay()
    {
        string dispStr = $" force_1 : {JediSerialPayload.force_1:F3}";
        dispStr += $"\nforce_2 : {JediSerialPayload.force_2:F3}";
        dispStr += $"\ntotal_force : {JediSerialPayload.totalForce:F3}";
        dispStr += $"\nangle_1 : {JediSerialPayload.angle_1:F3}";
        dispStr += $"\nangle_2 : {JediSerialPayload.angle_2:F3}";
        dispStr += $"\nangle_3 : {JediSerialPayload.angle_3:F3}";
        dispStr += $"\nangle_4 : {JediSerialPayload.angle_4:F3}";
        dispStr += $"\ndistance_1 : {JediSerialPayload.distance_1:F3}";
        dispStr += $"\ndistance_1 : {JediSerialPayload.distance_2:F3}";
        dispStr += $"\nbtw_distance : {JediSerialPayload.btwDistance:F3}";
        dispStr += $"\navg_btw_distance : {JediSerialPayload.avgBtwDistance:F3}";
        dispStr += $"\nbutton_1 : {JediSerialPayload.button_1}";
        dispStr += $"\nbutton_2 : {JediSerialPayload.button_2}";
        dispStr += $"\nbutton_3 : {JediSerialPayload.button_3}";
        dispStr += $"\nbutton_4 : {JediSerialPayload.button_4}";
        dispStr += $"\nbutton_5 : {JediSerialPayload.button_5}";
        dispStr += $"\nbutton_6 : {JediSerialPayload.button_6}";
        dispStr += $"\nbutton_7 : {JediSerialPayload.button_7}";


        displayValues.text = dispStr;





    }
    public void loadDiagnostics()
    {
        SceneManager.LoadScene("start");
    }
}
