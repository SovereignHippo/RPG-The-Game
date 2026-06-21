using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : ScriptableObject
{
    public string displayName;
    public int numberOfTargets;
    
    public bool isForFriends;

    public virtual IEnumerator Attack(List<Combatant> targets, Combatant user)
    {
        yield return null;
    }

    public IEnumerator PlayMessage(string line)
    {
        yield return CombatManager.Instance.TypeMessage(line);
    }

    public string CombineNamesOfTargets(List<Combatant> targets)
    {
        string nameOfTargets = "";

        for (int i = 0; i < numberOfTargets; i++)
        {
            nameOfTargets += targets[i].combatantName;
            if (i + 1 == numberOfTargets || i + 1 >= targets.Count) break; //break before adding and, also prevent going above number of targets
            nameOfTargets += " and ";
        }

        return nameOfTargets;
    }
}
