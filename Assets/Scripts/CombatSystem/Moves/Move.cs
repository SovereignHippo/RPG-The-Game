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
}
