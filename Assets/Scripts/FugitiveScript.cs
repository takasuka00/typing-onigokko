using System.Threading;
using UnityEngine;

public class FugitiveScript : PyayerScript
{
    // Start is called before the first frame update
    void Start()
    {
        textObject = (GameObject)Resources.Load("Alphabet");
        int i, j = 0;
        for (i = 0; i < gameScript.fieldSize; i++)
        {
            for (j = 0; j < gameScript.fieldSize; j++)
                if (gameScript.fieldList[i, j] == StgElm.Fugitive)
                    break;

            if (j < gameScript.fieldSize && gameScript.fieldList[i, j] == StgElm.Fugitive)
                break;
        }

        enemyI = i;
        enemyJ = j;
        if (gameScript.operationUnit == StgElm.Orga)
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
            if (gameScript.operationUnit == StgElm.Fugitive)
        {
            if (gameScript.preVect == Vect.None)
                UpdateText();
            
            if (gameScript.updateFlag)
            {
                gameScript.updateFlag = false;
                UpdateText();
                transform.position = new Vector3(gameScript.playerI * 10 - 90, 0.0f, gameScript.playerJ * 10 - 90);
                transform.rotation = Quaternion.Euler(0.0f, 90.0f * gameScript.playerRotation, 0.0f);
            TeleCommunicator.WriteDebug((gameScript.playerI * 10 - 90),(gameScript.playerJ * 10 - 90));
            }
        }
        else if (gameScript.operationUnit == StgElm.Orga)
        {
            transform.position = new Vector3(enemyI * 10 - 90, 0.0f, enemyJ * 10 - 90);
            TeleCommunicator.WriteDebug((gameScript.playerI * 10 - 90),(gameScript.playerJ * 10 - 90));

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "SD_unitychan_generic")
        {
            Debug.Log("追跡者の勝利");
            gameScript.gameStatus = GameStatus.OrgaWin;
        }
        else if (other.name == "CubeExit(Clone)")
        {
            gameScript.gameStatus = GameStatus.FugitiveWin;
            Debug.Log("逃走者の勝利");
        }
    }
}