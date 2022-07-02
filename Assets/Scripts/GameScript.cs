using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;
using System;

public class GameScript : MonoBehaviour
{
    [SerializeField]
    private int minute;
    [SerializeField]
    private float seconds;
    //�@�O��Update�̎��̕b��
    private float oldSeconds;
    //�@�^�C�}�[�\���p�e�L�X�g
    public TextMeshProUGUI timerText;

    public GameObject fugitive;

    int i = 0, j = 0;

    public int fugitiveI;
    public int fugitiveJ;
    public int fugitiveRotation;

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
    GameObject testDemon;
    void Start()
    {
        if (TeleCommunicator.name != null && TeleCommunicator.opponent != null)
        {
            myname.text = TeleCommunicator.name;
            enemyName.text = TeleCommunicator.opponent;
        }
        Task.Run(() =>
        {
            while (true)
            {
                string tmp;
                tmp = ControllerConnecting.tc.Read();
                var strs = tmp.Split(',');
                enemyX = int.Parse(strs[0]);
                enemyY = int.Parse(strs[1]);
                Debug.Log("in Task " + enemyX + ", " + enemyY);
            }
        });
        testDemon.transform.position = new Vector3(enemyX, testDemon.transform.position.y, enemyY);



        minute = 0;
        seconds = 0f;
        oldSeconds = 0f;
        //     timerText = GetComponentInChildren<TextMeshProUGUI>();


        // �v���n�u��GameObject�^�Ŏ擾
        GameObject obj = (GameObject)Resources.Load("Cube");
        GameObject obj1 = (GameObject)Resources.Load("Plane");
        GameObject obj2 = (GameObject)Resources.Load("StgElm.Fugitive");
        testDemon = (GameObject)Resources.Load("TestDemon");
        testDemon.transform.position = new Vector3(30, 0, 50);


        // �v���n�u�����ɁA�C���X�^���X�𐶐��A
        //Instantiate(obj1, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);

        for (i = 0; i < 19; i++)
        {
            for (j = 0; j < 19; j++)
            {
                switch (field[i, j])
                {
                    case StgElm.Block:
                        Instantiate(obj, new Vector3(i * 10 - 90, 5.0f, j * 10 - 90), Quaternion.identity);
                        break;
                    case StgElm.None:
                        break;
                    case StgElm.Fugitive:
                        //Instantiate(obj2, new Vector3(i * 10 - 90, 0.0f, j * 10 - 90), Quaternion.identity);
                        fugitive.transform.position = new Vector3(i * 10 - 90, 0.0f, j * 10 - 90);
                        fugitiveI = i;
                        fugitiveJ = j;

                        break;
                    case StgElm.Orga:
                        //Instantiate(obj3, new Vector3(i * 10 - 90, 0.0f, j * 10 - 90), Quaternion.identity);
                        break;
                    case StgElm.Exit:

                        break;
                }
            }
            j = 0;
        }

    }

    void Update()
    {
        try
        {
            seconds += Time.deltaTime;
            if (seconds >= 60f)
            {
                minute++;
                seconds = seconds - 60;
            }
            //�@�l���ς�����������e�L�X�gUI���X�V
            if ((int)seconds != (int)oldSeconds)
            {
                timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
            }
            oldSeconds = seconds;
            if (enemyX != 10 && enemyY != 10)
                Debug.Log(enemyX + ", " + enemyY);
            testDemon.transform.position = new Vector3(enemyX, testDemon.transform.position.y, enemyY);

            if (Input.GetKey(KeyCode.UpArrow))
            {
                testDemon.transform.position = new Vector3(testDemon.transform.position.x, testDemon.transform.position.y, testDemon.transform.position.z+10);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                testDemon.transform.position = new Vector3(testDemon.transform.position.x, testDemon.transform.position.y , testDemon.transform.position.z-10);
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                testDemon.transform.position = new Vector3(testDemon.transform.position.x - 10, testDemon.transform.position.y, testDemon.transform.position.z);
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                testDemon.transform.position = new Vector3(testDemon.transform.position.x + 10, testDemon.transform.position.y, testDemon.transform.position.z);
            }
        }
        catch (Exception)
        {

        }
    }
}

public enum StgElm
{
    Block,
    None,
    Fugitive,
    Orga,
    Exit
}