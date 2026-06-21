using UnityEngine;

public class Weakness : Effects
{
    void Awake()
    {
        ID = DataManager.effects.Weakness.ID;

        turnsLeft = 1;
    }
}
