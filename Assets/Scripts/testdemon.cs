// using System.Collections;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using UnityEngine;

// public class testdemon : MonoBehaviour
// {
//     // Start is called before the first frame update
//     int enemyX,enemyY;
//     void Start()
//     {
//         Task.Run(() =>
//         {
//             while (true)
//             {
//                 string tmp;
//                 if(TeleCommunicator.isGameDebugInput){
//                     tmp=TeleCommunicator.ReadDebug();
//                 }else
//                     tmp = ControllerConnecting.tc.Read();
//                 var strs = tmp.Split(',');
//                 enemyX = int.Parse(strs[0]);
//                 enemyY = int.Parse(strs[1]);
//                 Debug.Log("in Task " + enemyX + ", " + enemyY);
//             }
//         });
//     }

//     // Update is called once per frame
//      void Update () {
//         // var x = 5 * Mathf.Sin(Time.time);
//         // var z = 5 * Mathf.Cos(Time.time);
//         // transform.position = new Vector3(x, 0.5f, z);
//         transform.position = new Vector3(enemyX, transform.position.y, enemyY);
//     }
// }
