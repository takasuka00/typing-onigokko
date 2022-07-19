using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;

public class IPtrans : MonoBehaviour
{
    public GameObject obj;
    // Start is called before the first frame update
    void Start()
    {
        Thread.Sleep(1000);
        obj.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
