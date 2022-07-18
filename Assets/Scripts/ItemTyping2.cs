using System.Collections.Generic;
using UnityEngine;
// using System.Collections.Generic;
using TMPro;
using System;
using Random = UnityEngine.Random;
using System.Threading;
using System.Threading.Tasks;
public enum EffectType
{
    freeze = 0,
    bind = 1,
    dispel = 2,
    automove = 3
}
public class ItemTyping2
{
    private const int EffectN = 1;
    private ItemEffect[] itemEffects = new ItemEffect[EffectN];
    int usingItem = 0;
    private int itemWordIndex = 0;
    private bool isCoolTime = false;
    public ItemTyping2()
    {
        itemEffects[0] = new Freeze();
        // itemEffects[1] = new Bind();
        // itemEffects[2]=new Dispel();
    }
    public void fillItemString(char key)
    {
        if (0 <= itemWordIndex && itemWordIndex < itemEffects[usingItem].itemString.Length)
        {
            if (!isCoolTime && key == itemEffects[usingItem].itemString[itemWordIndex])
            {
                itemWordIndex++;
                if (itemWordIndex == itemEffects[usingItem].itemString.Length)
                {
                    ControllerConnecting.tc.Write(ConstProtcol.Freeze + "," + usingItem);
                    itemEffects[usingItem].ActivateEffect();
                    // Debug.Log(itemEffects[usingItem].itemString+"!!");
                    TMchange.changeText(itemEffects[usingItem].itemString, itemWordIndex--, itemEffects[usingItem].color);
                    itemWordIndex = 0;
                    usingItem++;
                    usingItem %= EffectN;
                    isCoolTime = true;

                    Task.Run(() =>
                    {
                        Thread.Sleep(GameScript.FreezeTime);
                        TMchange.changeText(itemEffects[usingItem].itemString,itemEffects[usingItem].itemString.Length-1 , 	"#FFFF00");
                        Thread.Sleep(GameScript.FreezeCT-GameScript.FreezeTime);
                        TMchange.changeText(itemEffects[usingItem].itemString,0, itemEffects[usingItem].color);
                        isCoolTime = false;
                    });

                }
                else
                {
                    TMchange.changeText(itemEffects[usingItem].itemString, itemWordIndex, itemEffects[usingItem].color);
                    // テキストの文字の色を変える change text color
                }
            }
        }
    }
    public bool getFreezeActivate()
    {
        return itemEffects[(int)EffectType.freeze].isActivated;
    }

    public void ActivateFreeze()
    {
        itemEffects[(int)EffectType.freeze].ActivateEffect();
    }
}

abstract class ItemEffect
{
    public string itemString;
    public string color = "blue";
    public bool isActivated = false;
    abstract public void ActivateEffect();
}


class Freeze : ItemEffect
{
    [SerializeField]
    // [Tooltip("発生させるエフェクト(パーティクル)")]
    private ParticleSystem particle;
    public Freeze() : base()
    {
        color = "#00ffff";
        itemString = "FREEZE";
    }
    override public void ActivateEffect()
    {
        isActivated = true;
        Debug.Log("Freeze");

        Task.Run(() =>
        {
            Thread.Sleep(GameScript.FreezeTime);
            isActivated = false;
        });
    }
}
