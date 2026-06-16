using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackingMove", menuName = "Combat/Moves/AttackingMove")]
public class AttackingMove : Move
{
    public int damage;
    public override IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        string nameOfTargets = "";

        for (int i = 0; i < numberOfTargets; i++)
        {
            nameOfTargets += targets[i].combatantName;
            if (i + 1 == numberOfTargets || i + 1 >= targets.Count) break; //break before adding and, also prevent going above number of targets
            nameOfTargets += " and ";
        }

        //Debug.Log($"{user.combatantName} attacked {nameOfTargets}");

        
         yield return PlayMessage($"{user.combatantName} attacked {nameOfTargets} with {displayName}");

        for (int i = 0; i < numberOfTargets; i++)
        {


            yield return targets[i].TakeDamage(damage);
            if (i + 1 >= targets.Count) break;
        }
    }
}
