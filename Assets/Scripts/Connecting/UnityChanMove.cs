using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityChanMove : MonoBehaviour
{
    private enum UnityChanState { WALK, RUN, CONFUSE };

    private Animator animator;
    private UnityChanState state;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        state = UnityChanState.WALK;
    }

    // Update is called once per frame
    bool isPushing = false, isPushingP;
    void Update()
    {

        if (Input.GetKey(KeyCode.O))
        {
            if (!isPushing)
            {
                isPushing = true;
                if (state == UnityChanState.WALK)
                {
                    state = UnityChanState.RUN;
                    animator.SetBool("run", true);
                }
                else if (state == UnityChanState.RUN)
                {
                    state = UnityChanState.WALK;
                    animator.SetBool("run", false);
                }
            }
        }
        else
        {
            isPushing = false;
        }
        if (Input.GetKey(KeyCode.P))
        {
            if (!isPushingP)
            {
                isPushingP = true;
                if (state == UnityChanState.WALK)
                {
                    state = UnityChanState.CONFUSE;
                    animator.SetBool("confuse", true);
                }
                else if (state == UnityChanState.CONFUSE)
                {
                    state = UnityChanState.WALK;
                    animator.SetBool("confuse", false);
                }
            }
        }
        else
        {
            isPushingP = false;
        }


        if (Input.GetKey(KeyCode.I))
        {
            transform.Rotate(0, 10, 0);
        }
        else if (Input.GetKey(KeyCode.U))
        {
            transform.Rotate(0, -10, 0);
        }
    }
}