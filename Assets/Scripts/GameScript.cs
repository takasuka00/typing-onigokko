using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;
using System;

public class GameScript : MonoBehaviour
{
    public int interval{
        set{}
        get{return 10;}
    }
    static public StgElm tmp = StgElm.Orga;
    public StgElm operationUnit = tmp;
    [SerializeField]
    private int minute;
    [SerializeField]
    private float seconds;
    //?��@?��O?��?��Update?��̎�?��̕b?��?��
    private float oldSeconds;
    //?��@?��^?��C?��}?��[?��\?��?��?��p?��e?��L?��X?��g
    public TextMeshProUGUI timerText;

    public FugitiveScript fugitive;
    public OrgaScript orga;
    public bool isTeleCommunicatorBreakFlag = true;

    public int playerI;
    public int playerJ;
    public int playerRotation;
    private (int, int) firstOrgaPosition=(-1,-1);
    private (int, int) firstFugitivePosition = (-1, -1);


    public StgElm[,] field = new StgElm[19, 19]{
        { StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.Block   ,StgElm.Fugitive,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Exit    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.Block   ,StgElm.None    ,StgElm.Orga    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.None    ,StgElm.Block   },
        { StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Exit    ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   ,StgElm.Block   }
    };

    // Use this for initialization
    [SerializeField]
    TextMeshProUGUI myname;
    [SerializeField]
    TextMeshProUGUI enemyName;
    static int enemyX = 10, enemyY = 10;
    [SerializeField]

    void Start()
    {
        if (TeleCommunicator.name != null && TeleCommunicator.opponent != null)
        {
        //    myname.text = TeleCommunicator.name;
        //    enemyName.text = TeleCommunicator.opponent;
        }

        minute = 0;
        seconds = 0f;
        oldSeconds = 0f;
        //     timerText = GetComponentInChildren<TextMeshProUGUI>();


        // �v���n�u��GameObject�^�Ŏ擾
        GameObject cube = (GameObject)Resources.Load("Cube");

        // ?��v?��?��?��n?��u?��?��?��?��?��ɁA?��C?��?��?��X?��^?��?��?��X?��?���?��A
        //Instantiate(obj1, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        
        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 19; j++)
            {
                switch (field[i, j])
                {
                    case StgElm.Block:
                        Instantiate(cube, new Vector3(i * interval - 90, 5.0f, j * interval - 90), Quaternion.identity);
                        break;
                    case StgElm.None:
                        break;
                    case StgElm.Fugitive:
                        if (operationUnit == StgElm.Fugitive)
                        {
                            playerI = i;
                            playerJ = j;
                        }
                        firstOrgaPosition = (i,j);
                        break;
                    case StgElm.Orga:
                        if (operationUnit == StgElm.Orga)
                        {
                            playerI = i;
                            playerJ = j;
                        }
                        firstFugitivePosition = (i, j);
                        break;
                    case StgElm.Exit:

                        break;
                }
            }

        }

    }
    void Update()
    {
        
        switch (getKey())
        {
            case 'a':
                movePlayer(Vect.LEFT);
                break;
            case 's':
                movePlayer(Vect.DOWN);
                break;
            case 'd':
                movePlayer(Vect.RIGHT);
                break;
            case 'w':
                movePlayer(Vect.UP);
                break;
        }
        try
        {
            seconds += Time.deltaTime;
            if (seconds >= 60f)
            {
                minute++;
                seconds = seconds - 60;
            }
            //?��@?��l?��?��?��ς�?��?��?��?��?��?��?��?��?��?��e?��L?��X?��gUI?��?��?��X?��V
            if ((int)seconds != (int)oldSeconds)
            {
                timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
            }
            oldSeconds = seconds;
            // if (enemyX != 10 && enemyY != 10)
            //     Debug.Log(enemyX + ", " + enemyY);
    
        }
        catch (Exception)
        {

        }
    }
    char getKey()
    {
        if (Input.GetKeyDown(KeyCode.A))
            return 'a';
        if (Input.GetKeyDown(KeyCode.B))
            return 'b';
        if (Input.GetKeyDown(KeyCode.C))
            return 'c';
        if (Input.GetKeyDown(KeyCode.D))
            return 'd';
        if (Input.GetKeyDown(KeyCode.E))
            return 'e';
        if (Input.GetKeyDown(KeyCode.F))
            return 'f';
        if (Input.GetKeyDown(KeyCode.G))
            return 'g';
        if (Input.GetKeyDown(KeyCode.H))
            return 'h';
        if (Input.GetKeyDown(KeyCode.I))
            return 'i';
        if (Input.GetKeyDown(KeyCode.J))
            return 'j';
        if (Input.GetKeyDown(KeyCode.K))
            return 'k';
        if (Input.GetKeyDown(KeyCode.L))
            return 'l';
        if (Input.GetKeyDown(KeyCode.M))
            return 'm';
        if (Input.GetKeyDown(KeyCode.N))
            return 'n';
        if (Input.GetKeyDown(KeyCode.O))
            return 'o';
        if (Input.GetKeyDown(KeyCode.P))
            return 'p';
        if (Input.GetKeyDown(KeyCode.Q))
            return 'q';
        if (Input.GetKeyDown(KeyCode.R))
            return 'r';
        if (Input.GetKeyDown(KeyCode.S))
            return 's';
        if (Input.GetKeyDown(KeyCode.T))
            return 't';
        if (Input.GetKeyDown(KeyCode.U))
            return 'u';
        if (Input.GetKeyDown(KeyCode.V))
            return 'v';
        if (Input.GetKeyDown(KeyCode.W))
            return 'w';
        if (Input.GetKeyDown(KeyCode.X))
            return 'x';
        if (Input.GetKeyDown(KeyCode.Y))
            return 'y';
        if (Input.GetKeyDown(KeyCode.Z))
            return 'z';
        return ' ';
    }
    void movePlayer(Vect vect)
    {
        Dictionary<Vect,(int, int) > dic = new Dictionary<Vect, (int, int)>
        {
            { Vect.LEFT  ,(-1,0) },
            { Vect.DOWN  ,(0,-1) },
            { Vect.RIGHT ,(1,0) },
            { Vect.UP    ,(0,1) },

        };
        switch (vect)
        {
            case Vect.LEFT:
                playerRotation = 3;
                break;
            case Vect.DOWN:
                playerRotation = 2;
                break;
            case Vect.RIGHT:
                playerRotation = 1;
                break;
            case Vect.UP:
                playerRotation = 0;
                break;
                
        }
        playerI += dic[vect].Item1;
        playerJ += dic[vect].Item2;

        if (field[playerI, playerJ] == StgElm.Block)
        {
            playerI -= dic[vect].Item1;
            playerJ -= dic[vect].Item2;
        }
      //  ControllerConnecting.tc.Write(playerI+","+playerJ);//逆かも？
    }
    private void OnDestroy()
    {
        isTeleCommunicatorBreakFlag = false;
    }
}

enum Vect
{
    UP,
    RIGHT,
    DOWN,
    LEFT

}
public enum StgElm
{
    Block,
    None,
    Fugitive,
    Orga,
    Exit
}

