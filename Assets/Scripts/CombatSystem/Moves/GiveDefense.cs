using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GiveDefense", menuName = "Combat/Moves/EffectMove/GiveDefense")]
public class GiveDefense : EffectMove
{
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = CombineNamesOfTargets(targets);
        Defense effct = ScriptableObject.CreateInstance<Defense>();


        for (int i = 0; i < targets.Count; i++)
        {
            yield return PlayMessage($"{user.combatantName} gave {nameOfTargets} with {DataManager.effects.Defense.Name} for {effct.turnsLeft} turns");
            if (targets[i] == user) //if you give yourself an effect you need to up the turn count by 1
            {
                effct.turnsLeft++;
            }
            targets[i].AddEffect(effct);

        }

    }
}
