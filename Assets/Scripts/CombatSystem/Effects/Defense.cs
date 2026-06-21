using UnityEngine;

public class Defense : Effects
{
    void Awake()
    {
        ID = DataManager.effects.Defense.ID;

        turnsLeft = 1;
    }
}
