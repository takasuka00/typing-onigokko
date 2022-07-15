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
public class ItemTyping
{
    private const int EffectN = 1;
    private ItemEffect[] itemEffects = new ItemEffect[EffectN];
    int usingItem = 0;
    private int itemWordIndex = 0;
    public ItemTyping()
    {
        itemEffects[0] = new Freeze();
        // itemEffects[1] = new Bind();
        // itemEffects[2]=new Dispel();
    }
    public void fillItemString(char key)
    {
        if (0 <= itemWordIndex && itemWordIndex < itemEffects[usingItem].itemString.Length)
        {
            if (key == itemEffects[usingItem].itemString[itemWordIndex])
            {
                itemWordIndex++;
                ControllerConnecting.tc.Write(ConstProtcol.Freeze + "," + usingItem);
                if (itemWordIndex == itemEffects[usingItem].itemString.Length)
                {
                    itemEffects[usingItem].ActivateEffect();
                    Debug.Log(itemEffects[usingItem].itemString+"!!");
                    itemWordIndex = 0;
                    usingItem++;
                    usingItem %= EffectN;
                    TMchange.changeText(itemEffects[usingItem].itemString, itemWordIndex, itemEffects[usingItem].color);
                }
                else
                {
                    TMchange.changeText(itemEffects[usingItem].itemString, itemWordIndex, itemEffects[usingItem].color);
                    // テキストの文字の色を変える change text color
                }
            }
        }
    }
    public bool getFreezeActivate(){
        return itemEffects[(int)EffectType.freeze].isActivated;
    }
    
    public void ActivateFreeze(){
        itemEffects[(int)EffectType.freeze].ActivateEffect();
    }
}

abstract class ItemEffect
    {
        public string itemString;
        public string color="blue";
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
            color ="#00ffff";
            itemString = "FREEZE";
        }
        override public void ActivateEffect()
        {
            isActivated = true;
            Debug.Log("Freeze");

            Task.Run(() =>
            {
                Thread.Sleep(2000);
                isActivated = false;
            });
        }
    }
  