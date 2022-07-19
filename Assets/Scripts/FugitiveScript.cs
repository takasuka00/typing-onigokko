using System.Threading;
using UnityEngine;

public class FugitiveScript : PlayerScript
{
    public GameObject orga;

    public GameObject exit;
    // Start is called before the first frame update
    void Start()
    {
        textObject = (GameObject)Resources.Load("Alphabet");
        int i, j = 0;
        for (i = 0; i < gameScript.fieldSize; i++)
        {
            for (j = 0; j < gameScript.fieldSize; j++)
                if (gameScript.fieldList[GameScript.fieldNum,i, j] == StgElm.Fugitive)
                    break;

            if (j < gameScript.fieldSize && gameScript.fieldList[GameScript.fieldNum,i, j] == StgElm.Fugitive)
                break;
        }

        enemyI = i;
        enemyJ = j;
        if (GameScript.operationUnit == StgElm.Orga)
        {
            Run();
        }
        else
        {
            InitList();
            UpdateText();
        }
        transform.position = new Vector3(i * gameScript.interval - 90, 0.0f, j * gameScript.interval - 90);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameScript.gameStatus != GameStatus.Play)   return;
            if (GameScript.operationUnit == StgElm.Fugitive)
        {
            if (gameScript.preVect == Vect.None)
                UpdateText();
            
            if (gameScript.updateFlag)
            {
                gameScript.updateFlag = false;
                UpdateText();
                transform.position = new Vector3(gameScript.playerI * 10 - 90, 0.0f, gameScript.playerJ * 10 - 90);
                transform.rotation = Quaternion.Euler(0.0f, 90.0f * gameScript.playerRotation, 0.0f);
                // ControllerConnecting.tc.Write(gameScript.playerI+","+gameScript.playerJ);
            }
        }
        else if (GameScript.operationUnit == StgElm.Orga)
        {
            transform.position = new Vector3(enemyI * 10 - 90, 0.0f, enemyJ * 10 - 90);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name + "," + other.tag);
        if (other.name == orga.name)
        {
            Debug.Log("追跡者の勝利");
            gameScript.gameStatus = GameStatus.OrgaWin;
        }
        else if (other.CompareTag(exit.tag))
        {
            gameScript.gameStatus = GameStatus.FugitiveWin;
            Debug.Log("逃走者の勝利");
        }
    }
}