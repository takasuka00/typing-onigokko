using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameScript : MonoBehaviour
{
    [SerializeField]
    private int minute;
    [SerializeField]
    private float seconds;
    //　前のUpdateの時の秒数
    private float oldSeconds;
    //　タイマー表示用テキスト
    public TextMeshProUGUI timerText;

    int i = 0, j = 0;

    string[,] field = new string[19, 19]{
        { "Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block"},
        { "Block","None","None","None","None","None","Block","None","None","None","None","Block","None","None","Block","None","None","None","Block"},
        { "Block","Block","Fugitive","None","None","None","None","None","None","Block","None","None","None","None","None","Block","None","None","Block"},
        { "Block","None","None","None","Block","None","None","None","None","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","None","Block","None","None","None","None","None","None","None","Block","None","None","Block","None","None","None","None","Block"},
        { "Block","None","None","Block","None","None","Block","None","None","None","None","None","None","None","None","Block","None","None","Block"},
        { "Block","None","None","None","Block","None","None","Block","None","None","None","Block","None","None","None","None","None","Block","Block"},
        { "Block","None","Block","None","None","Block","None","None","None","None","None","None","Block","None","None","None","None","None","Block"},
        { "Exit","None","None","None","None","None","None","None","None","Block","None","None","None","Block","None","None","None","Block","Block"},
        { "Block","None","None","None","Block","None","None","Block","Block","None","Ogre","None","None","None","None","Block","None","None","Block"},
        { "Block","Block","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","None","None","Block","None","None","None","Block","None","None","Block","None","None","None","None","None","None","None","Block"},
        { "Block","None","None","None","None","None","None","None","None","None","None","None","None","Block","None","None","None","None","Block"},
        { "Block","None","None","None","None","None","Block","None","None","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","None","Block","None","Block","None","None","None","None","None","None","Block","None","None","None","None","Block","None","Block"},
        { "Block","None","None","None","None","None","None","None","Block","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","None","Block"},
        { "Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Block","Exit","Block","Block","Block","Block","Block","Block","Block"}
    };

    // Use this for initialization
    void Start()
    {

        minute = 0;
        seconds = 0f;
        oldSeconds = 0f;
        timerText = GetComponentInChildren<TextMeshProUGUI>();


        // プレハブをGameObject型で取得
        GameObject obj = (GameObject)Resources.Load("Cube");
        GameObject obj1 = (GameObject)Resources.Load("Plane");
        GameObject obj2 = (GameObject)Resources.Load("Fugitive");


        // プレハブを元に、インスタンスを生成、
        //Instantiate(obj1, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);

        for (i = 0; i < 19; i++)
        {
            for (j = 0; j < 19; j++)
            {
                switch (field[i, j])
                {
                    case "Block":
                        Instantiate(obj, new Vector3(i * 10 - 90, 0.0f, j * 10 - 90), Quaternion.identity);
                        break;
                    case "None":
                        break;
                    case "Fugitive":
                        //Instantiate(obj2, new Vector3(i * 10 - 90, 0.0f, j * 10 - 90), Quaternion.identity);
                        break;
                    case "Orga":
                        //Instantiate(obj3, new Vector3(i * 10 - 90, 0.0f, j * 10 - 90), Quaternion.identity);
                        break;
                    case "Exit":
                        break;
                }
            }
            j = 0;
        }
    }

    void Update()
    {
        seconds += Time.deltaTime;
        if (seconds >= 60f)
        {
            minute++;
            seconds = seconds - 60;
        }
        //　値が変わった時だけテキストUIを更新
        if ((int)seconds != (int)oldSeconds)
        {
            timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
        }
        oldSeconds = seconds;
    }

}

public enum Stage_element
{
    Block,
    None
}