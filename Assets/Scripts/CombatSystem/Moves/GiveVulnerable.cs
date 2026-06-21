using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GiveVulnerable", menuName = "Combat/Moves/EffectMove/GiveVulnerable")]
public class GiveVulnerable : EffectMove
{
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = CombineNamesOfTargets(targets);
        Vulnerable effct = ScriptableObject.CreateInstance<Vulnerable>();


        for (int i = 0; i < targets.Count; i++)
        {
            yield return PlayMessage($"{user.combatantName} insulted {nameOfTargets} making them {DataManager.effects.Vulnerable.Name} for {effct.turnsLeft} turns");
            if (targets[i] == user) //if you give yourself an effect you need to up the turn count by 1
            {
                effct.turnsLeft++;
            }
            targets[i].AddEffect(effct);

        }

    }
}
