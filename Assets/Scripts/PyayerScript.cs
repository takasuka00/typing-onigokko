using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
// ファイル名変えるとguidも新規生成されるからプロジェクト崩壊します。Pyayerは語字だけどこのままで。
// Do Not Change File Name!!!!!!!!!!!
public class PyayerScript : MonoBehaviour
{
    protected int enemyI, enemyJ, preX, preY;
    protected Dictionary<Vect, List<GameObject>> textObjectList = new Dictionary<Vect, List<GameObject>>();
    public GameScript gameScript;
    protected GameObject textObject;

    protected GameObject Dead(Vect vect, int index)
    {
        var (i, j) = gameScript.vectorDictionary[vect];
        var obj = Instantiate(textObject,
            new Vector3(gameScript.interval * i * (index + 1) + transform.position.x, 11f, gameScript.interval * j * (index + 1) + transform.position.z), Quaternion.identity);
        obj.transform.SetParent(transform);
        obj.transform.Rotate(90, 0.0f, 0f);
        return obj;
    }

    protected void UpdateText()
    {
        foreach (var vector in gameScript.vectorDictionary)
        {
            for (int i = 0; i < 10; i++)
            {
                var text = gameScript.WordList[vector.Key];
                if (text.Length > i)
                    textObjectList[vector.Key][i].GetComponentInChildren<TextMeshProUGUI>().text = text[i].ToString();
                else
                    textObjectList[vector.Key][i].GetComponentInChildren<TextMeshProUGUI>().text = "";
            }
        }
    }

    protected void Run() // telecommunicator スレッドで別クラスの変数扱えないからここに
    {
        Task.Run(() =>
        {
            while (gameScript.isTeleCommunicatorBreakFlag || !TeleCommunicator.allThreadbreak)
            {
                string tmp;
                if (TeleCommunicator.isGameDebugInput)
                {
                    tmp = TeleCommunicator.ReadDebug();
                    var strings = tmp.Split(',');
                    preX = enemyI;
                    preY = enemyJ;
                    enemyI += int.Parse(strings[0]);
                    enemyJ += int.Parse(strings[1]);
                }
                else
                {
                    tmp = ControllerConnecting.tc.Read();
                    var strings = tmp.Split(',');
                    preX = enemyI;
                    preY = enemyJ;
                    enemyI = int.Parse(strings[0]);
                    enemyJ = int.Parse(strings[1]);
                    if(enemyI==(int)ConstProtcol.Freeze){
                        enemyI=preX;
                        enemyJ=preY;
                        gameScript.item.ActivateFreeze();
                    }
                    //Debug.Log("in Task " + enemyI + ", " + enemyJ);
                }
                if (enemyI < 0)
                    enemyI = 1;
                if (enemyJ < 0)
                    enemyJ = 1;
                if (enemyI > 18)
                    enemyI = 17;
                if (enemyJ > 18)
                    enemyJ = 17;
                if (gameScript.fieldList[enemyI, enemyJ] == StgElm.Block || gameScript.item.getFreezeActivate())
                {
                    enemyI = preX;
                    enemyJ = preY;
                }
            }
        });
    }

    protected void InitList()
    {
        foreach (var vector in gameScript.vectorDictionary)
        {
            var list = new List<GameObject>();
            for (int k = 0; k < 10; k++)
            {
                list.Add(Dead(vector.Key, k));
            }

            textObjectList[vector.Key] = list;
        }
    }
    void OnDestroy(){
        TeleCommunicator.allThreadbreak=true;
    }
}
