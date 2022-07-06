using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class GameScript : MonoBehaviour
{
    public Dictionary<Vect, String> textDictionary
        = new Dictionary<Vect, string>
        {
            { Vect.Down, "constantandnextgeneration" },
            { Vect.Up, "applebanananational" },
            { Vect.Right, "singingtestnight" },
            { Vect.Left, "dictionaryloadtest" },
        };

    public readonly Dictionary<Vect, (int, int)> vectorDictionary = new Dictionary<Vect, (int, int)>
    {
        { Vect.Left, (-1, 0) },
        { Vect.Down, (0, -1) },
        { Vect.Right, (1, 0) },
        { Vect.Up, (0, 1) },
    };

    private Vect preVect;

    public bool updateFlag;


    public readonly int interval = 10;

    static public StgElm tmp = StgElm.Orga;
    public StgElm operationUnit = tmp;
    [SerializeField] private int minute;
    [SerializeField] private float seconds;
    private float _oldSeconds;
    public TextMeshProUGUI timerText;
    public bool isTeleCommunicatorBreakFlag = true;

    public int playerI;
    public int playerJ;
    public int playerRotation;

    public StgElm[,] fieldList = new StgElm[19, 19]
    {
        {
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.Block, StgElm.Fugitive, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.Block, StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block,
            StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.Block, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Exit, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,
            StgElm.None, StgElm.Block, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block,
            StgElm.Block, StgElm.None, StgElm.Orga, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,
            StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.Block, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,
            StgElm.None, StgElm.None, StgElm.Block
        },
        {
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Exit, StgElm.Block, StgElm.Block,
            StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block
        }
    };

    // Use this for initialization
    [SerializeField] TextMeshProUGUI myname;
    [SerializeField] TextMeshProUGUI enemyName;

    private static int _enemyX = 10, _enemyY = 10;
    [SerializeField] public GameObject testDemon;

    void Start()
    {
        updateFlag = false;
        if (TeleCommunicator.name != null && TeleCommunicator.opponent != null)
        {
            //    myname.text = TeleCommunicator.name;
            //    enemyName.text = TeleCommunicator.opponent;
        }

        minute = 0;
        seconds = 0f;
        _oldSeconds = 0f;
        //     timerText = GetComponentInChildren<TextMeshProUGUI>();
        // �v���n�u��GameObject�^�Ŏ擾
        GameObject cube = (GameObject)Resources.Load("Cube");
        GameObject exit = (GameObject)Resources.Load("CubeExit");
        // �v���n�u�����ɁA�C���X�^���X�𐶐��A
        //Instantiate(obj1, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);

        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 19; j++)
            {
                switch (fieldList[i, j])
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

                        break;
                    case StgElm.Orga:
                        if (operationUnit == StgElm.Orga)
                        {
                            playerI = i;
                            playerJ = j;
                        }

                        break;
                    case StgElm.Exit:
                        Instantiate(exit, new Vector3(i * interval - 90, 5.0f, j * interval - 90), Quaternion.identity);
                        break;
                }
            }
        }
    }

    void Update()
    {
        var c = GetKey();
        updateFlag = c != ' ';
        foreach (var vector in vectorDictionary)
        {
            if (textDictionary[vector.Key][0] == c)
            {
                MovePlayer(vector.Key);
                textDictionary[vector.Key]= textDictionary[vector.Key].Remove(0, 1);
                break;
            }
        }
        try
        {
            seconds += Time.deltaTime;
            if (seconds >= 60f)
            {
                minute++;
                seconds = seconds - 60;
            }

            //�@�l���ς�����������e�L�X�gUI���X�V
            if ((int)seconds != (int)_oldSeconds)
            {
                timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
            }

            _oldSeconds = seconds;
            // if (enemyX != 10 && enemyY != 10)
            //     Debug.Log(enemyX + ", " + enemyY);
        }
        catch (Exception) { }
    }

    char GetKey()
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

    void MovePlayer(Vect vect)
    {
        switch (vect)
        {
            case Vect.Left:
                playerRotation = 3;
                break;
            case Vect.Down:
                playerRotation = 2;
                break;
            case Vect.Right:
                playerRotation = 1;
                break;
            case Vect.Up:
                playerRotation = 0;
                break;
        }

        playerI += vectorDictionary[vect].Item1;
        playerJ += vectorDictionary[vect].Item2;

        if (fieldList[playerI, playerJ] == StgElm.Block)
        {
            playerI -= vectorDictionary[vect].Item1;
            playerJ -= vectorDictionary[vect].Item2;
        }
        //  ControllerConnecting.tc.Write(playerI+","+playerJ);//逆かも？
    }

    private void OnDestroy()
    {
        isTeleCommunicatorBreakFlag = false;
    }
}

public enum Vect
{
    Up,
    Right,
    Down,
    Left
}

public enum StgElm
{
    Block,
    None,
    Fugitive,
    Orga,
    Exit
}

