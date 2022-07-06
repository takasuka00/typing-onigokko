using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlphabetScript : MonoBehaviour
{
    private Vector3 def;
    private Vector3 position;
    private float r;
    private float alpha;
    // Start is called before the first frame update
    void Start()
    {
        def = transform.localRotation.eulerAngles;
        position = transform.localPosition;
        r = Mathf.Sqrt(position.x * position.x + position.z * position.z);
        alpha = Mathf.Atan2( position.z,position.x);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 parent = transform.parent.transform.localRotation.eulerAngles;
        transform.localPosition = new Vector3(r * Mathf.Cos(alpha+parent.y*Mathf.PI/180),position.y,r * Mathf.Sin(alpha+parent.y*Mathf.PI/180));
        
        transform.localRotation = Quaternion.Euler(def - parent);
    }
}