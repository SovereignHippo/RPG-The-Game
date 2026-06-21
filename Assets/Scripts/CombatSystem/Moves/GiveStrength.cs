using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CreateAssetMenu(fileName = "GiveStrengthMove", menuName = "Combat/Moves/EffectMove/GiveStength")]
public class GiveStrength : EffectMove
{
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = CombineNamesOfTargets(targets);
        Strength effct = ScriptableObject.CreateInstance<Strength>();


        for (int i = 0; i < targets.Count; i++)
        {
            yield return PlayMessage($"{user.combatantName} imbued {nameOfTargets} with {DataManager.effects.Strength.Name} for {effct.turnsLeft} turns");
            if (targets[i] == user) //if you give yourself an effect you need to up the turn count by 1
            {
                effct.turnsLeft++;
            }
            targets[i].AddEffect(effct);

        }

    }
}
