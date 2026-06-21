using UnityEngine;

public class Effects : ScriptableObject
{
    public int turnsLeft = 1;
    public int ID;

    public virtual void PerTurnEvent(Combatant combatant)//called at the start of a combatants turn
    {

    }

    public virtual void AddEffect(Combatant combatant)//called when the effect is applied
    {

    }

    public virtual void EndEffects()//clears all visual effects
    {

    }

    public virtual bool IsReadyToBeDeleted()
    {
        turnsLeft--;
        if(turnsLeft < 0) //called every turn, once the turn count is up delete; the 0th turn is the last one
        {
            
            EndEffects();
            return true;
        }

        return false;
    }

}
