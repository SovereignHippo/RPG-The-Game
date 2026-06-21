using UnityEngine;

public class Vulnerable : Effects
{

    GameObject instance;
    void Awake()
    {
        ID = DataManager.effects.Vulnerable.ID;

        turnsLeft = 1;
    }

    public override void AddEffect(Combatant combatant)
    {
        instance = combatant.GetInstance();

        instance.transform.localRotation = new Quaternion(instance.transform.localRotation.x, instance.transform.localRotation.y + 180, instance.transform.localRotation.z,0);
    }

    public override void EndEffects()
    {
        instance.transform.localRotation = new Quaternion(instance.transform.localRotation.x, instance.transform.localRotation.y - 180, instance.transform.localRotation.z, 0);
    }
}
