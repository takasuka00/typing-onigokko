using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using System.Threading;

public class FugitiveScript : MonoBehaviour
{
    public GameScript gameScript;

    int enemyI, enemyJ, preX, preY;
    // Start is called before the first frame update
    void Start()
    {
        int i, j = 0;
        for (i = 0; i < 19; i++)
        {
            for (j = 0; j < 19; j++)
                if (gameScript.field[i, j] == StgElm.Fugitive)
                    break;

            if (j < 19 && gameScript.field[i, j] == StgElm.Fugitive)
                break;
        }

        enemyI = i;
        enemyJ = j;
        Debug.Log("fugitive:" + i + "," + j);
        transform.position = new Vector3(i * gameScript.interval - 90, 5.0f, j * gameScript.interval - 90);
        if (gameScript.operationUnit == StgElm.Orga)
        {
            Task.Run(() =>
            {
                while (gameScript.isTeleCommunicatorBreakFlag)
                {
                    string tmp;
                    if (TeleCommunicator.isGameDebugInput)
                    {
                        tmp = TeleCommunicator.ReadDebug();
                        var strs = tmp.Split(',');
                        preX = enemyI;
                        preY = enemyJ;
                        enemyI += int.Parse(strs[0]);
                        enemyJ += int.Parse(strs[1]);
                        if (enemyI < 0)
                            enemyI = 1;
                        if (enemyJ < 0)
                            enemyJ = 1;
                        if (enemyI > 18)
                            enemyI = 17;
                        if (enemyJ > 18)
                            enemyJ = 17;
                        if (gameScript.field[enemyI, enemyJ] == StgElm.Block)
                        {
                            enemyI = preX;
                            enemyJ = preY;
                        }
                    }
                    else
                    {
                        tmp = ControllerConnecting.tc.Read();
                        var strs = tmp.Split(',');
                        preX = enemyI;
                        preY = enemyJ;
                        enemyI = int.Parse(strs[0]);
                        enemyJ = int.Parse(strs[1]);
                        //Debug.Log("in Task " + enemyI + ", " + enemyJ);
                    }
                }
            });
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (gameScript.operationUnit == StgElm.Fugitive)
        {
            transform.position = new Vector3(gameScript.playerI * 10 - 90, 0.0f, gameScript.playerJ * 10 - 90);
            transform.rotation = Quaternion.Euler(0.0f, 90.0f * gameScript.playerRotation, 0.0f);
        }
        else if (gameScript.operationUnit == StgElm.Orga)
        {
            transform.position = new Vector3(enemyI * 10 - 90, 0.0f, enemyJ * 10 - 90);
        }
    }
    
    bool judggeAble(Vect vector)
    {
        return true;
    }
}