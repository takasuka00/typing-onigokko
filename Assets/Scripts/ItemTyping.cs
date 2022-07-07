using System.Collections.Generic;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;
using Random = UnityEngine.Random;

public class ItemTyping
{
    public enum ItemEffects
    {
        Normal, Freez, BindDirect
    }
    private const int EffectN = 3;
    public Dictionary<ItemEffects, string> EffectString = new Dictionary<ItemEffects, string>(){
        {ItemEffects.Normal, "ITEM"},
        {ItemEffects.Freez,"FREEZ"},
        {ItemEffects.BindDirect,"BIND"},
    };
    ItemEffects UsingItem = ItemEffects.Normal;
    private int itemWordIndex = 0;
    void ActivateEffect(ItemEffects k)
    {
        switch (k)
        {
            case ItemEffects.Normal:
                break;
            case ItemEffects.Freez:
                break;
            case ItemEffects.BindDirect:
                break;
            default:
                break;
        }
    }
    void fillItemString(string keyString)
    {
        if (0 > itemWordIndex || itemWordIndex >= EffectString[UsingItem].Length || keyString.Length == 0)
        {

        }
        else if (keyString[0] == EffectString[UsingItem][itemWordIndex])
        {
            itemWordIndex++;
            if (itemWordIndex == EffectString[ItemEffects.Freez].Length)
            {
                // 効果の発動 Activate the effect
                itemWordIndex = 0;
                ActivateEffect(UsingItem);
                UsingItem++;
                UsingItem=(ItemEffects)((int)UsingItem%EffectN);
                Debug.Log("Effect!!");
            }else{
                // テキストの文字の色を変える
            }
        }
    }
}