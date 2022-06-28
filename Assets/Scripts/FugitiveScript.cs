using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FugitiveScript : MonoBehaviour
{
    public GameScript gameScript;
    // Start is called before the first frame update
    void Start()
    {
        


    }

    // Update is called once per frame
    void Update()
    {
        gameScript.fugitive.transform.position = new Vector3(gameScript.fugitiveI * 10 - 90, 0.0f, gameScript.fugitiveJ * 10 - 90);
        if (Input.GetKeyDown(KeyCode.A)){
            gameScript.fugitiveI--;
        }
        if (Input.GetKeyDown(KeyCode.S)){

            gameScript.fugitiveJ--;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {

            gameScript.fugitiveI++;
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            gameScript.fugitiveJ++;
        }
    }
}
