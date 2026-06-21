using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "GiveWeaknessMove", menuName = "Combat/Moves/EffectMove/GiveWeakness")]
public class GiveWeakness : EffectMove
{
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = CombineNamesOfTargets(targets);
        Weakness effct = ScriptableObject.CreateInstance<Weakness>();


        for (int i = 0; i < targets.Count; i++)
        {
            yield return PlayMessage($"{user.combatantName} gave {nameOfTargets} with {DataManager.effects.Weakness.Name} for {effct.turnsLeft} turns");
            if (targets[i] == user) //if you give yourself an effect you need to up the turn count by 1
            {
                effct.turnsLeft++;
            }
            targets[i].AddEffect(effct);

            

        }

    }
}
