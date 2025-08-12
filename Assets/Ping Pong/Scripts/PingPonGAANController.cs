//using PlutoDataStructures;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class PingPonGAANController : MonoBehaviour
{

    public static PingPonGAANController instance;


    //AAN aan = new AAN();

    // static int trailNumber;
    //public Text trailNUmber;

    // details of AAN;
    int val;
    static int steps = 10;
    static float stepSize;
    public static float[] assistanceAngle = new float[steps];
    public static float[] assistanceTorque = new float[steps];
    public static float[] assistancePerformace = new float[steps];
    public  bool setZero;
    //runnnin game 
    public float trailDuration = 3.5f;
    public float stopClock;
    public bool reached;
    public bool onceReached;
    public float reduceOppositeTimer = 0;
    public float playSize = 0;
    private string mech;
    private string hospitalnum;
    public static float[] aRom = { 0, 0 };
    public static float[] pRom = { 0, 0 };
    float prevAng;
    bool angChange;
    public  float targetAngle;
    //GameObject target;
    float toqAmp;
    public int count = 0;
    GameObject target;
    GameObject player;


    public float blockduration = 10;
    public static bool stopAssistance = true;
    public float initialDirection;
    public float initialTorque;
    public float prevTorq;
    public int win;
    int index;
    float[] rom;
    private float ballTrajetoryPrediction;

    bool wasNonZero;
    BaallTrajectoryPlotter btp;

    public Toggle isFlaccidToggle;

    public bool isFlaccidControlOn;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
            Destroy(gameObject);

        Application.targetFrameRate = 300;
        QualitySettings.vSyncCount = 0;
       
    }

    // Start is called before the first frame update
    void Start()
    {

        //AppData.regime = "MINIMAL ASSIST";
        playSize = Camera.main.orthographicSize;
        Application.targetFrameRate = 300;
        //hospitalnum = AppData.subjHospNum;
        targetAngle = -999;
        //AppData.plutoData.mechIndex = 0;
        //Debug.Log(AppData.plutoData.mechs[AppData.plutoData.mechIndex]);

      
        //ActiveRangeOfMotion activeRange = new ActiveRangeOfMotion(AppData.subjHospNum,
        //           mech);
        //PassiveRangeOfMotion passiveRange = new PassiveRangeOfMotion(AppData.subjHospNum,
        //           mech);


        stopClock = trailDuration;
        stepSize = (pRom[1] - pRom[0]) / steps;
        for (int i = 0; i < assistanceAngle.Length; i++)
        {
            assistanceAngle[i] = pRom[0] + stepSize * i;
            //Debug.Log(assistanceAngle[i]);
        }



        //for (int i = 0; i < assistanceTorque.Length; i++)
        //{
        //    assistanceTorque[i] = 0.2F;
        //}
        //SendToRobot.ControlParam(mech, ControlType.TORQUE, false, false);
        //// Set control parameters
        //SendToRobot.ControlParam(mech, ControlType.TORQUE, false, true);
        //AppData.plutoData.desTorq = 0;
        //SendToRobot.ControlParam(mech, ControlType.TORQUE, true, false);


        //foreach (var val in assistanceTorque){
        //    val =val +0.1f

        //}

        /// read previous game performace
        
        //PlutoDataStructures.AAN aanprofile = new PlutoDataStructures.AAN(AppData.subjHospNum, AppData.plutoData.mechs[AppData.plutoData.mechIndex]);


        setPrameters();
        //AppData.ReadGamePerformance();

        wasNonZero = true;

        setZero = false;
    }



    // Update is called once per frame
    void Update()
    {
        

        stopClock -= Time.deltaTime;
        
        if (GameObject.FindGameObjectsWithTag("Target").Length > 0)
        {
            btp = GameObject.FindGameObjectWithTag("Target").GetComponent<BaallTrajectoryPlotter>();
            //AppData.isflalccidControl = isFlaccidControlOn ? 1 : 0;
            ballTrajetoryPrediction = btp.targetPosition;
            //Debug.Log(btp.ballDistance);
            //Debug.Log(btp.ballVelocity.magnitude);

            //AppData.trailNumber++;
            //AppData.isAssisted = 1;

            if ( (Mathf.Abs(btp.ballDistance) / Mathf.Abs(btp.ballVelocity.magnitude)) < 4 && btp.ballVelocity.x > 0 && (Mathf.Abs(btp.ballDistance) / Mathf.Abs(btp.ballVelocity.magnitude))>1)
            {
                if (btp.transform.position.x < 5.5)
                {
                   // targetAngle = ScreentoAngle(ballTrajetoryPrediction);


                }
                //if (wasNonZero == false)
                //{
                //    targetAngle = ScreentoAngle(ballTrajetoryPrediction);

                //    //Debug.Log("falsefunc" + Mathf.Abs(btp.ballDistance) / Mathf.Abs(btp.ballVelocity.magnitude)) ;
                //    trailDuration = Mathf.Abs(btp.ballDistance) / Mathf.Abs(btp.ballVelocity.magnitude);
                //    stopClock = trailDuration;
                //    onceReached = false;
                //    //initialTorque = AppData.plutoData.desTorq;
                //    wasNonZero = true;
                //    initialDirection = getDirection();



                //}



                //AppData.plutoData.desTorq = TorqueProfile(getTorque(targetAngle)) ;
             //   Debug.Log(" assisting with: " + AppData.plutoData.desTorq + "," + btp.ishittingplayer);
              
            }

            if (btp.ballVelocity.x < 0 || Time.time == 0 )
            {
                if (wasNonZero)
                {
                    Debug.Log("invert");
                    trailDuration = 1.5f;
                    stopClock = trailDuration;
                    //initialTorque = AppData.plutoData.desTorq;
                    onceReached = false;
                    wasNonZero = false;

                }
                //AppData.plutoData.desTorq = TorqueProfile(0);
                //AppData.isAssisted = 0;
            }
          //  Debug.Log(" assissting: " + AppData.plutoData.desTorq);


        }
        //else
        //{
        //    AppData.plutoData.desTorq = 0;
        //}
        //Debug.Log(" assissting: " + AppData.plutoData.desTorq);

        //SendToRobot.ControlParam(mech, ControlType.TORQUE, true, false);



        //Debug.Log(String.Join(",", initialDirection == getDirection()));


    }
    //public float  ScreentoAngle(float y_pos)
    //{
      

    //    //Debug.Log("actuaal Pos:" + ballTrajetoryPrediction +
    //    //            "Calculated Pos" + Angle2Screen(-((AppData.pROM()[0]) + (y_pos + 5) * (AppData.pROM()[1] - AppData.pROM()[0]) / (2 * 5))));

    //    //return b1 + (s - a1) * (b2 - b1) / (a2 - a1);
        
    //    return Mathf.Clamp(((AppData.pROM()[0]) + (y_pos + playSize) * (AppData.pROM()[1] - AppData.pROM()[0])/ (2*playSize)), AppData.pROM()[0],AppData.pROM()[1]);

     


    //}
    //float getDirection()
    //{
    //    return Mathf.Sign(targetAngle - AppData.plutoData.angle);
    //}

    
    public void setPrameters()
    {

        //mech = AppData.plutoData.mechs[AppData.plutoData.mechIndex];
        //aRom = AppData.aROM();
        //pRom = AppData.pROM();

        isFlaccidControlOn = false;

        //checkIfFlaccid();
        //isFlaccidToggle.isOn = isFlaccidControlOn;

        //PlutoDataStructures.AAN aanprofile = new PlutoDataStructures.AAN(AppData.subjHospNum, AppData.plutoData.mechs[AppData.plutoData.mechIndex]);
        //isFlaccidControlOn = aanprofile.isFlaccid== 1? true:false;
        //assistanceTorque = aanprofile.profile;
        Debug.Log(String.Join(",", assistanceTorque));
       // initialTorque = prevTorq;
        stopClock = trailDuration;
        onceReached = false;
      
        Debug.Log(targetAngle + "," + index);
        stepSize = (pRom[1] - pRom[0]) / (steps - 1);

        //for (int i = 0; i < assistanceAngle.Length; i++)
        //{
        //    assistanceAngle[i] = pRom[0] + stepSize * i;
        //    if (i == assistanceAngle.Length)
        //    {
        //        assistanceAngle[i] = pRom[1];
        //    }

        //}



    }

}
