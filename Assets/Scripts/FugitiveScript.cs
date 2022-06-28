using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FugitiveScript : MonoBehaviour
{
    public GameScript gameScript;

    private Dictionary<Vect, TupleInt> vectList = new Dictionary<Vect, TupleInt>()
    {
        //エラーはいたので以下コメントアウトした。
        //{Vect.UP,TupleInt(0,0)},
    };
       


    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        gameScript.fugitive.transform.position = new Vector3(gameScript.fugitiveI * 10 - 90, 0.0f, gameScript.fugitiveJ * 10 - 90);
        gameScript.fugitive.transform.rotation = Quaternion.Euler(0.0f, 90.0f*gameScript.fugitiveRotation, 0.0f);

        if (Input.GetKeyDown(KeyCode.A)){
            gameScript.fugitiveI--;
            gameScript.fugitiveRotation = 3;
        }
        if (Input.GetKeyDown(KeyCode.S)){
            gameScript.fugitiveJ--;
            gameScript.fugitiveRotation = 2;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            gameScript.fugitiveI++;
            gameScript.fugitiveRotation = 1;
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            gameScript.fugitiveJ++;
            gameScript.fugitiveRotation = 0;
        }
    }
    void judggeAble(Vect vector)
    {
        
    }
    enum Vect
    {
        UP,
        RIGHT,
        DOWN,
        LEFT
        
    }
    public class TupleInt
    {
        public int first { get; private set; }
        public int second { get; private set; }

        public TupleInt(int item1, int item2)
        {
            first = item1;
            second = item2;
        }
    }

}
