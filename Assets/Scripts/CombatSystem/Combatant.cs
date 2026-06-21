using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using System;
//using Image = UnityEngine.UIElements.Image;
using Image = UnityEngine.UI.Image;

//[CreateAssetMenu(fileName = "Combatant", menuName = "Custom/Combatant")]
public class Combatant : ScriptableObject
{
    public string combatantName;
    //public Image profilePic;
    public List<Move> moveList;
    public bool onFriendlyTeam;
    public float health;
    public float maxHealth;
    public bool fixedTurnOrder;
    public Sprite sprite;
    private GameObject instance;
    private bool isDead = false;
    private float attackAnimationDistance = 30, attackAnimationSpeed = 400;
    public List<int> attributeList;

    public List<Effects> currentEffects = new List<Effects>();


    //Currently all enemys must be unique since they all need a data object


    public IEnumerator TakeDamage(float damage)
    {
        if(damage < 0)//negative damage is healing
        {

            string message;

            if(health - damage >= maxHealth)
            {
                health = maxHealth;
                message = $"{combatantName} is at full healh";
            }
            else
            {
                health -= damage;
                message = $"{combatantName} recieved {Math.Abs(damage)} healing";
            }


            yield return PlayTakeDamageAnimation();
            instance.GetComponentInChildren<UnityEngine.UI.Slider>().value = (health / maxHealth);


            //TODO: Decide if I want resurection to be possible
            if (isDead) //if is dead then they are being resurected
            {
                isDead = false;
                yield return PlayMessage($"{combatantName} has been resurrected");
            }
            
            yield return PlayMessage(message);

            yield break;
        }

        //non negative damage is just damage

        if (isDead)
        {
            yield return PlayMessage($"{combatantName} is already dead");
            yield break;
        }

        yield return PlayTakeDamageAnimation();

        if (CheckForEffectByID(DataManager.effects.Defense.ID))//returns true if user has Defense
        {
            damage *= .5f; //take half damage
        }

        if (CheckForEffectByID(DataManager.effects.Vulnerable.ID))//returns true if user has Vulnerable
        {
            damage *= 2f; //take double damage
        }

        health -= damage;

        if(instance == null) Debug.LogError($"TakeDamage function for {combatantName} called before instance was defined");
        instance.GetComponentInChildren<UnityEngine.UI.Slider>().value = (health/maxHealth);

        //Debug.Log($"{combatantName} recieved {damage} dmg");
        yield return PlayMessage($"{combatantName} recieved {damage} dmg");

        if (health <= 0)
        {
            health = 0;
            yield return onDeath();
        }
    }

    public void ResetHealth()
    {
        health = maxHealth;
        isDead = false;
    }

    public void SetInstance(GameObject instance)
    {
        this.instance = instance;

        
    }

    public GameObject GetInstance()
    {
        return instance;
    }

    public float GetHealth()
    {
        if(health > 0)
        {
            return health;
        }
        return 0;
    }

    public virtual IEnumerator Attack(List<Combatant> players, List<Combatant> enemys)
    {
        
        
        for (int i = 0; i < currentEffects.Count; i++)
        {
            
            if (currentEffects[i].IsReadyToBeDeleted())//check which effects need removing, also lowers their turn counter
            {
               
                currentEffects.RemoveAt(i);
                i--;
            }
            currentEffects[i].PerTurnEvent(this);
        }

        

        yield return null;
    }

    public bool GetIsDeadStatus()
    {
        return isDead;
    }
    
    private IEnumerator onDeath()
    {
        isDead = true;

        //Debug.Log($"{combatantName} has died");
        yield return PlayMessage($"{combatantName} has died");
    }

    private IEnumerator PlayMessage(string line)
    {
        yield return CombatManager.Instance.TypeMessage(line);
    }

    public IEnumerator PlayAttackAnimation()
    {
        Vector3 targetPosition;
        Vector3 startingPosition;
        bool hasHitTheFirstTarget = false;

        if(instance.transform.localPosition.x < 0)
        {
            targetPosition = instance.transform.localPosition + new Vector3(attackAnimationDistance,0,0);
        }else
        {
            targetPosition = instance.transform.localPosition - new Vector3(attackAnimationDistance, 0, 0);
        }

        startingPosition = instance.transform.localPosition;

        do
        {
            if (instance.transform.localPosition == targetPosition)
            {
                hasHitTheFirstTarget = true;
            }
            if (hasHitTheFirstTarget)
            {
                targetPosition = startingPosition;
            }

            instance.transform.localPosition = Vector3.MoveTowards(instance.transform.localPosition, targetPosition, attackAnimationSpeed * Time.deltaTime);


            yield return null;
        }while(instance.transform.localPosition != startingPosition || !hasHitTheFirstTarget);
    }

    public IEnumerator PlayTakeDamageAnimation()
    {
        int framCount = 0;

        Image img = instance.GetComponent<Image>();

        Color orginColor = img.color;

        do
        {
            if(framCount%5 == 0)
            {
                img.color = orginColor;
            }
            if(framCount % 10 == 0)
            {
                img.color = Color.clear;
            }

            framCount++;

            yield return null;
        } while (framCount < 30);

        img.color = orginColor;
    }

    public void AddEffect(Effects effect)
    {

        for (int i = 0; i < currentEffects.Count; i++)
        {
            if (currentEffects[i].ID == effect.ID)
            {
                currentEffects[i].turnsLeft = effect.turnsLeft; //if the effect is already applied reset its turn time
                return;
            }
            
        }
        currentEffects.Add(effect);
        currentEffects[currentEffects.Count - 1].AddEffect(this);
        
    }

    public bool CheckForEffectByID(int id)
    {
        for(int i = 0; i < currentEffects.Count; i++)
        {
            if (currentEffects[i].ID == id)
            {
                return true;
            }
        }

        return false;
    }

    public void ClearAllEffects()
    {
        for(int i = 0; i < currentEffects.Count; ++i)
        {
            currentEffects[i].EndEffects();
        }

        currentEffects.Clear();
    }

    public bool CheckForAttribute(int attributeNumber)
    {
        if (attributeList.Contains(attributeNumber))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
