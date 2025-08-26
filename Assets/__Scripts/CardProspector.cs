using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum eCardState
{
    drawpile,
    tableau,
    target,
    discard
}


public class CardProspector : Card
{
    [Header("Set Dynamically:CardProspector")]
    // 枚举CardState的使用方式
    public eCardState state = eCardState.drawpile;
    // hiddenBy列表保存了使用当前纸牌朝下的其他纸牌
    public List<CardProspector> hiddenBy=new List<CardProspector>();
    // layoutID对当前纸牌和layout XML id进行匹配，判断是否为场景纸牌
    public int layoutID;
    // SlotDef存储从layoutXML <slot>导入的信息
    public SlotDef slotDef;

    // 使得纸牌可以相应点击动作
    public override void OnMouseUpAsButton()
    {
        // 调用Prospector 单例的CardClicked方法
        Prospector.instance.CardClicked(this);
        // 同时调用基础类的当前方法
        base.OnMouseUpAsButton();
    }
}
