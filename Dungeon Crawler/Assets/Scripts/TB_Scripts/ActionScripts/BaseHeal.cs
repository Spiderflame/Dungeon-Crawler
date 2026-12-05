using UnityEngine;
using System.Collections.Generic;

using UnityEngine;
using Unity.Mathematics;

public class BaseHeal : BaseAction
{
    public float potency;
    public bool partyWide;

    public BaseHeal(string actionName, string desc, float potency, float cost, bool partyWide = false)
        : base(actionName, desc)
    {
        this.potency = potency;
        this.cost = cost;
        this.partyWide = partyWide;
    }

    public float calcHeal(BaseChar user)
    {
        float r = UnityEngine.Random.Range(0.7f, 1.3f);
        return Mathf.Ceil(user.mind * potency * r);
    }

    public override void Execute(BaseChar user, BaseChar target)
    {
        base.Execute(user, target);

        float healHP = calcHeal(user);

        target.heal(healHP);

        actionResult = target.charName + " heals " + healHP + " HP!";

        user.spendMP(cost);

        Debug.Log("Target HP Left: " + target.currHP);
    }
}