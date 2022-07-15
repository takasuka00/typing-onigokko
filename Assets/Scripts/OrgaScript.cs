using System.Threading;
using UnityEngine;

public class OrgaScript : PlayerScript
{

    // Start is called before the first frame update
    void Start()
    {
        textObject = (GameObject)Resources.Load("Alphabet");
        int i, j = 0;
        for (i = 0; i < gameScript.fieldSize; i++)
        {
            for (j = 0; j < gameScript.fieldSize; j++)
                if (gameScript.fieldList[i, j] == StgElm.Orga)
                    break;

            if (j < gameScript.fieldSize && gameScript.fieldList[i, j] == StgElm.Orga)
                break;
        }
        enemyI = i;
        enemyJ = j;
        GameScript.operationUnit=ControllerConnecting.tc.part;
        if (GameScript.operationUnit == StgElm.Fugitive)
        {
            Debug.Log("here");
            Run();
        }
        else
        {
            Debug.Log("here is in orga" + GameScript.operationUnit);
            InitList();
            UpdateText();
        }
        transform.position = new Vector3(i * gameScript.interval - 90, 0.0f, j * gameScript.interval - 90);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameScript.gameStatus != GameStatus.Play)   return;
        if (GameScript.operationUnit == StgElm.Orga)
        {
            if (gameScript.preVect == Vect.None)
                UpdateText();
            if (gameScript.updateFlag)
            {
                gameScript.updateFlag = false;
                UpdateText();
                transform.position = new Vector3(gameScript.playerI * 10 - 90, 0.0f, gameScript.playerJ * 10 - 90);
                transform.rotation = Quaternion.Euler(0.0f, 90.0f * gameScript.playerRotation, 0.0f);
                ControllerConnecting.tc.Write(gameScript.playerI +","+gameScript.playerJ);
            }
        }
        else if (GameScript.operationUnit == StgElm.Fugitive)
        {
            transform.position = new Vector3(enemyI * 10 - 90, 0.0f, enemyJ * 10 - 90);
        }
    }    
}