using UnityEngine;

public class Strength : Effects
{
    private float sizeIncrease = .25f;
    private GameObject instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        ID = DataManager.effects.Strength.ID;

        turnsLeft = 1;
    }

    public override void AddEffect(Combatant combatant)
    {
        instance = combatant.GetInstance();

        instance.transform.localScale = new Vector3(instance.transform.localScale.x + sizeIncrease, instance.transform.localScale.y + sizeIncrease, instance.transform.localScale.z);
    }

    public override void EndEffects()
    {
        instance.transform.localScale = new Vector3(instance.transform.localScale.x - sizeIncrease, instance.transform.localScale.y - sizeIncrease, instance.transform.localScale.z);
    }


}
