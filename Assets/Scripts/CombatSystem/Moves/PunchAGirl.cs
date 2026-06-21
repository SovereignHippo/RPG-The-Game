using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PunchAGirl", menuName = "Combat/Moves/AttackingMoves/PunchAGirl")]
public class PunchAGirl : AttackingMove
{
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = CombineNamesOfTargets(targets);

        float damage = baseDamage;

        //Debug.Log($"{user.combatantName} attacked {nameOfTargets}");


        yield return PlayMessage($"{user.combatantName} attacked {nameOfTargets} with {displayName}");

        //Check for Strength

        if (user.CheckForEffectByID(DataManager.effects.Strength.ID))//returns true if user has strength
        {
            damage *= 2f; //double damage

        }

        if (user.CheckForEffectByID(DataManager.effects.Weakness.ID))//returns true if user has weakness
        {
            damage *= .5f; //half damage

        }



        for (int i = 0; i < numberOfTargets; i++)
        {

            if (targets[i].CheckForAttribute(DataManager.attributes.IsAGirl))
            {
                yield return PlayMessage($"It's Super Effective");
                damage *= 2;
            }
            yield return targets[i].TakeDamage(damage);
            if (i + 1 >= targets.Count) break;
        }
    }
}
