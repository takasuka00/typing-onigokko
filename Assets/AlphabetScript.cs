using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlphabetScript : MonoBehaviour
{
    private Vector3 def;
    private Vector3 position;
    private float r;
    private float alpha;
    private TextMeshProUGUI text;

    public GameScript gameScript;

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        position = transform.localPosition;
        def = transform.localRotation.eulerAngles;
        r = Mathf.Sqrt(position.x * position.x + position.z * position.z);
        alpha = Mathf.Atan2(position.z, position.x);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameScript.isPlayerFreezed)
            text.color = Color.cyan;
        else
            text.color = Color.red;

        Vector3 parent = transform.parent.transform.localRotation.eulerAngles;
        transform.localPosition = new Vector3(r * Mathf.Cos(alpha + parent.y * Mathf.PI / 180), position.y,
            r * Mathf.Sin(alpha + parent.y * Mathf.PI / 180));

        transform.localRotation = Quaternion.Euler(def - parent);
    }
}